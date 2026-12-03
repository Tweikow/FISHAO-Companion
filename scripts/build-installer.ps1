param(
    [string]$CompilerPath,
    [string]$ReleaseDirectory,
    [switch]$TestBuild,
    [switch]$Publish
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
if ($Publish) { & "$PSScriptRoot/publish.ps1" }
if (-not $CompilerPath) {
    $localCompiler = Join-Path $projectRoot '.tools/installer/compiler/ISCC.exe'
    if (Test-Path -LiteralPath $localCompiler) { $CompilerPath = $localCompiler }
    else {
        $command = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($command) { $CompilerPath = $command.Source }
    }
}
if (-not $CompilerPath -or -not (Test-Path -LiteralPath $CompilerPath)) {
    throw 'Compilateur Inno Setup introuvable. Fournir -CompilerPath vers ISCC.exe (Inno Setup 6.7.4 ou compatible).'
}
$releaseDir = if ($ReleaseDirectory) { (Resolve-Path -LiteralPath $ReleaseDirectory).Path } else { Join-Path $projectRoot 'dist' }
$outputDir = Join-Path $projectRoot 'dist'
foreach ($required in @('FishaoCompanion.exe', 'assets/seed.json', 'assets/farm-odds.json', 'assets/farm-plans.json', 'licenses')) {
    if (-not (Test-Path -LiteralPath (Join-Path $releaseDir $required))) {
        throw "Publication incomplète : $required. Lancer scripts/publish.ps1 ou utiliser -Publish."
    }
}
# Une liste explicite dans le .iss exclut bases, caches, anciens EXE et archives.
$version = (Get-Item -LiteralPath (Join-Path $releaseDir 'FishaoCompanion.exe')).VersionInfo.FileVersion
if ($version -notmatch '^\d+\.\d+\.\d+(\.\d+)?$') { throw "Version de fichier invalide : $version" }
$compilerArguments = @("/DAppVersion=$version", "/DReleaseDir=$releaseDir", "/DOutputDir=$outputDir")
if ($TestBuild) { $compilerArguments += '/DTestBuild=1' }
& $CompilerPath @compilerArguments (Join-Path $projectRoot 'installer/FishaoCompanion.iss')
if ($LASTEXITCODE -ne 0) { throw "Création de l'installateur échouée." }
$installer = Join-Path $outputDir $(if ($TestBuild) { 'FishaoCompanion-Setup-Test.exe' } else { 'FishaoCompanion-Setup-Windows-x64.exe' })
Get-Item -LiteralPath $installer | Select-Object FullName, Length
Get-FileHash -LiteralPath $installer -Algorithm SHA256
