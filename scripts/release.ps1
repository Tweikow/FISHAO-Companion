#requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidatePattern('^\d+\.\d+\.\d+$')]
    [string]$Version,
    [string]$CompilerPath
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dist = Join-Path $root 'dist'
$props = Join-Path $root 'Directory.Build.props'
$stage = Join-Path $root ('.tools/release-' + $Version + '-' + [Guid]::NewGuid().ToString('N'))
$payload = Join-Path $stage 'payload'
$setupOutput = Join-Path $stage 'installer'
$pwsh = Join-Path $PSHOME 'pwsh.exe'
$setupName = "FishaoCompanion-Setup-$Version-Windows-x64.exe"
$zipName = "FishaoCompanion-$Version-Windows-x64.zip"
$names = @($setupName, $zipName, "$setupName.sha256", "$zipName.sha256")
$created = [System.Collections.Generic.List[string]]::new()
$success = $false
$original = [System.IO.File]::ReadAllBytes($props)

function Invoke-ProjectScript([string]$Name, [string[]]$Arguments = @()) {
    & $pwsh -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot $Name) @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Name a échoué (code $LASTEXITCODE)." }
}

New-Item -ItemType Directory -Force $dist | Out-Null
foreach ($name in $names) {
    if (Test-Path -LiteralPath (Join-Path $dist $name)) { throw "Version déjà présente : $name. Choisissez un autre numéro." }
}
if (Get-Process -Name FishaoCompanion -ErrorAction SilentlyContinue) { throw 'Fermez normalement FISHAO Companion avant la publication.' }
if (-not $CompilerPath) {
    $local = Join-Path $root '.tools/installer/compiler/ISCC.exe'
    if (Test-Path -LiteralPath $local) { $CompilerPath = $local }
    else {
        $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($cmd) { $CompilerPath = $cmd.Source }
    }
}
if (-not $CompilerPath -or -not (Test-Path -LiteralPath $CompilerPath -PathType Leaf)) { throw 'Inno Setup introuvable. Utilisez -CompilerPath avec le chemin de ISCC.exe.' }
$CompilerPath = (Resolve-Path -LiteralPath $CompilerPath).Path

Push-Location $root
try {
    New-Item -ItemType Directory -Force $payload, $setupOutput | Out-Null
    $text = [System.IO.File]::ReadAllText($props)
    $pattern = '<Version>\s*\d+\.\d+\.\d+(?:\.\d+)?\s*</Version>'
    if ([regex]::Matches($text, $pattern).Count -ne 1) { throw 'Impossible de localiser une version unique dans Directory.Build.props.' }
    [System.IO.File]::WriteAllText($props, [regex]::Replace($text, $pattern, "<Version>$Version</Version>"))
    Invoke-ProjectScript 'build.ps1'
    Invoke-ProjectScript 'test.ps1'
    Invoke-ProjectScript 'publish.ps1' @('-OutputDirectory', $payload)

    $exe = Join-Path $payload 'FishaoCompanion.exe'
    $actual = (Get-Item -LiteralPath $exe).VersionInfo.FileVersion
    if ($actual -notin @($Version, "$Version.0")) { throw "Version de l'exécutable inattendue : $actual" }

    # Explicit public runtime resources; never copy the personal profile or all of dist.
    $assetNames = @('seed.json','farm-odds.json','farm-plans.json','fish-images.json')
    $assetDir = Join-Path $payload 'assets'
    New-Item -ItemType Directory -Force $assetDir | Out-Null
    foreach ($name in $assetNames) {
        $source = Join-Path $root "assets/$name"
        $destination = Join-Path $assetDir $name
        Copy-Item -LiteralPath $source -Destination $destination -Force
        if ((Get-FileHash -LiteralPath $source).Hash -ne (Get-FileHash -LiteralPath $destination).Hash) { throw "Ressource invalide : $name" }
    }
    foreach ($folder in @('docs','licenses')) {
        if (-not (Test-Path -LiteralPath (Join-Path $payload $folder) -PathType Container)) { throw "Dossier manquant : $folder" }
    }
    $packagedFolders = @('assets','docs','licenses') | ForEach-Object { Join-Path $payload $_ }
    # Root-level debug symbols are build artifacts, not distributable resources.
    Get-ChildItem -LiteralPath $payload -File -Force -Filter '*.pdb' |
        Remove-Item -Force

    # NuGet copies SQLite package manifests into licenses. Only allow the
    # expected manifest naming scheme there; keep the private-file filter.
    $licenseDir = Join-Path $payload 'licenses'
    $unexpected = @(Get-ChildItem -LiteralPath $packagedFolders -Recurse -File -Force | Where-Object {
        $isSqliteManifest = $_.DirectoryName -eq $licenseDir -and
            $_.Name -match '(?i)^Microsoft\.Data\.Sqlite(?:\.Core)?-\d+\.\d+\.\d+(?:\.\d+)?-microsoft\.data\.sqlite(?:\.core)?\.nuspec$'
        -not $isSqliteManifest -and
            $_.Name -match '(?i)\.(db|sqlite|sqlite3)(-|\.|$)|\.pdb$|\.previous-'
    })
    if ($unexpected.Count) {
        $details = ($unexpected | ForEach-Object { $_.FullName }) -join [Environment]::NewLine
        throw "Fichiers inattendus dans la publication :$([Environment]::NewLine)$details"
    }

    # Rebuild the portable archive after verifying the external assets.
    $zip = Join-Path $stage $zipName
    $files = @('FishaoCompanion.exe','assets','docs','licenses') | ForEach-Object { Join-Path $payload $_ }
    Compress-Archive -LiteralPath $files -DestinationPath $zip
    $archive = [System.IO.Compression.ZipFile]::OpenRead($zip)
    try {
        $entries = @($archive.Entries | ForEach-Object { $_.FullName.Replace('\','/') })
        foreach ($name in $assetNames) { if ("assets/$name" -notin $entries) { throw "Ressource absente du ZIP : $name" } }
        if ('FishaoCompanion.exe' -notin $entries) { throw 'Exécutable absent du ZIP.' }
    } finally { $archive.Dispose() }

    Invoke-ProjectScript 'build-installer.ps1' @('-CompilerPath', $CompilerPath, '-ReleaseDirectory', $payload, '-OutputDirectory', $setupOutput)
    $installer = Join-Path $setupOutput 'FishaoCompanion-Setup-Windows-x64.exe'
    Copy-Item -LiteralPath $installer -Destination (Join-Path $stage $setupName)
    foreach ($name in @($setupName, $zipName)) {
        $hash = (Get-FileHash -LiteralPath (Join-Path $stage $name) -Algorithm SHA256).Hash.ToLowerInvariant()
        Set-Content -LiteralPath (Join-Path $stage "$name.sha256") -Value "$hash  $name" -Encoding ascii
    }
    foreach ($name in $names) {
        $target = Join-Path $dist $name
        [System.IO.File]::Copy((Join-Path $stage $name), $target, $false)
        $created.Add($target)
    }
    $success = $true
    Write-Host "Version $Version créée dans $dist" -ForegroundColor Green
    Get-Item -LiteralPath $created.ToArray() | Select-Object Name, Length, FullName
} finally {
    Pop-Location
    if (-not $success) {
        [System.IO.File]::WriteAllBytes($props, $original)
        foreach ($file in $created) { Remove-Item -LiteralPath $file -Force }
        Write-Warning "Publication interrompue. Version source restaurée. Diagnostic : $stage"
    } else {
        Write-Host "Dossier de préparation conservé : $stage"
    }
}
