param([string]$ReleaseDirectory,[switch]$TestBuild)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$releaseDir = if ($ReleaseDirectory) { (Resolve-Path -LiteralPath $ReleaseDirectory).Path } else { Join-Path $projectRoot 'dist' }
$installer = Join-Path $projectRoot 'dist/FishaoCompanion-Setup-Windows-x64.exe'
$registration = 'HKCU:/Software/Microsoft/Windows/CurrentVersion/Uninstall/{F75EC15E-CA12-4B58-93AE-43212D0C6BC9}_is1'
if ($TestBuild) {
    $installer = Join-Path $projectRoot 'dist/FishaoCompanion-Setup-Test.exe'
    $registration = 'HKCU:/Software/Microsoft/Windows/CurrentVersion/Uninstall/{6E64410E-1F52-4E35-A54C-7EE4FBA36D81}_is1'
}
if (Test-Path -LiteralPath $registration) {
    throw 'Une installation utilisateur existe déjà : test annulé pour la préserver.'
}
$testRoot = Join-Path $projectRoot ('.tools/installer-test-' + [Guid]::NewGuid().ToString('N'))
$installDir = Join-Path $testRoot 'installation avec espaces'
$results = Join-Path $projectRoot 'TestResults'
New-Item -ItemType Directory -Force $testRoot, $results | Out-Null
$report = [ordered]@{ Success = $false; Install = $false; Upgrade = $false; PayloadVerified = $false; NoPersonalDatabase = $false; Smoke = $false; Uninstall = $false; UntrackedFilePreserved = $false; NoIconsCreated = $false; Root = $testRoot }
function Install-TestPackage([string]$logName) {
    $args = @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', '/NOCLOSEAPPLICATIONS', '/NOICONS', '/TASKS=""', ('/DIR="' + $installDir + '"'), ('/LOG="' + (Join-Path $results $logName) + '"'))
    $process = Start-Process -FilePath $installer -ArgumentList $args -WindowStyle Hidden -PassThru -Wait
    if ($process.ExitCode -ne 0) { throw "Installation de test échouée : $($process.ExitCode)" }
}
try {
    Install-TestPackage 'installer-install.log'
    $report.Install = Test-Path -LiteralPath (Join-Path $installDir 'unins000.exe')
    foreach ($relative in @('FishaoCompanion.exe', 'assets/seed.json', 'assets/farm-odds.json', 'assets/farm-plans.json', 'docs/QTE_RELIABILITY.md', 'docs/CAPTURE_PERFORMANCE.md')) {
        $expected = (Get-FileHash -LiteralPath (Join-Path $releaseDir $relative)).Hash
        $actual = (Get-FileHash -LiteralPath (Join-Path $installDir $relative)).Hash
        if ($expected -ne $actual) { throw "Fichier installé différent : $relative" }
    }
    $report.PayloadVerified = $true
    $privateFiles = @(Get-ChildItem -LiteralPath $installDir -Recurse -File | Where-Object { $_.Name -match '\.db($|-)|\.previous-|\.pdb$|\.zip$' })
    if ($privateFiles.Count -gt 0) { throw 'Fichier inattendu dans le paquet installé.' }
    $report.NoPersonalDatabase = $true
    $log = Get-Content -LiteralPath (Join-Path $results 'installer-install.log') -Raw
    $report.NoIconsCreated = $log -notmatch 'Saving shortcut to file'
    $marker = Join-Path $installDir 'fichier-utilisateur-a-conserver.txt'
    Set-Content -LiteralPath $marker -Value 'Conserver pendant mise à jour et désinstallation.'
    Install-TestPackage 'installer-upgrade.log'
    $report.Upgrade = (Test-Path -LiteralPath $marker) -and (Test-Path -LiteralPath (Join-Path $installDir 'FishaoCompanion.exe'))
    $smokeReport = Join-Path $results 'installer-app-smoke.json'
    $smoke = Start-Process -FilePath (Join-Path $installDir 'FishaoCompanion.exe') -ArgumentList @('--smoke-test', '--report', ('"' + $smokeReport + '"')) -WindowStyle Hidden -PassThru -Wait
    if ($smoke.ExitCode -ne 0) { throw "Démarrage de test échoué : $($smoke.ExitCode)" }
    $report.Smoke = (Get-Content -LiteralPath $smokeReport -Raw | ConvertFrom-Json).Success
}
finally {
    $uninstaller = Join-Path $installDir 'unins000.exe'
    if (Test-Path -LiteralPath $uninstaller) {
        $process = Start-Process -FilePath $uninstaller -ArgumentList @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', ('/LOG="' + (Join-Path $results 'installer-uninstall.log') + '"')) -WindowStyle Hidden -PassThru -Wait
        $report.Uninstall = $process.ExitCode -eq 0 -and -not (Test-Path -LiteralPath (Join-Path $installDir 'FishaoCompanion.exe')) -and -not (Test-Path -LiteralPath $registration)
    }
    $report.UntrackedFilePreserved = Test-Path -LiteralPath (Join-Path $installDir 'fichier-utilisateur-a-conserver.txt')
    $report.Success = $report.Install -and $report.Upgrade -and $report.PayloadVerified -and $report.NoPersonalDatabase -and $report.Smoke -and $report.Uninstall -and $report.UntrackedFilePreserved -and $report.NoIconsCreated
    $report | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $results 'installer-validation.json') -Encoding utf8
}
if (-not $report.Success) { throw 'Validation incomplète : consulter TestResults/installer-validation.json.' }
$report | ConvertTo-Json
