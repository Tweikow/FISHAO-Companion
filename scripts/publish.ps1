param([string]$OutputDirectory="")
. "$PSScriptRoot/env.ps1"
$publishDirectory = if ($OutputDirectory) { [System.IO.Path]::GetFullPath($OutputDirectory) } else { Join-Path $projectRoot 'dist' }
& $script:dotnet publish "$projectRoot/src/FishaoCompanion.App" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false "-p:PathMap=$projectRoot=/_/src" -m:1 -o $publishDirectory
if ($LASTEXITCODE -ne 0) { throw 'Publication échouée.' }
$documentation = Join-Path $publishDirectory 'docs'
New-Item -ItemType Directory -Force $documentation | Out-Null
foreach ($name in @('README.md','USER_GUIDE.md','CHANGELOG.md')) { Copy-Item -LiteralPath (Join-Path $projectRoot $name) -Destination $documentation -Force }
Copy-Item -LiteralPath "$projectRoot/docs/SPECIFICATION.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/DATA_SAFETY.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/CAPTURE_QTE.md", "$projectRoot/docs/QTE_RELIABILITY.md", "$projectRoot/docs/CAPTURE_PERFORMANCE.md", "$projectRoot/docs/CAPTURE_READINESS.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/INVENTORY_MARKET.md", "$projectRoot/docs/MARKET_ERGONOMICS.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/MARKET_INVENTORY_FARM.md", "$projectRoot/docs/STOCK_HISTORY.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/FISHDEX.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/FARM_LEVEL.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/SALES_QTE_STABILITY.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/PHASE4.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/PHASE5.md", "$projectRoot/docs/GUIDE_SOURCES.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/PHASE6.md", "$projectRoot/docs/COMPATIBILITY_V1_V2.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/ESCAPED_RECOGNITION.md", "$projectRoot/docs/ESCAPED_CONSOLIDATION.md" -Destination $documentation -Force
$licenseDirectory = Join-Path $publishDirectory 'licenses'
New-Item -ItemType Directory -Force $licenseDirectory | Out-Null
if (Test-Path -LiteralPath "$projectRoot/assets/licenses") { Get-ChildItem -LiteralPath "$projectRoot/assets/licenses" -File | Copy-Item -Destination $licenseDirectory -Force }
$assetsPath = Join-Path $projectRoot 'src/FishaoCompanion.App/obj/project.assets.json'
$dependencyGraph = Get-Content -LiteralPath $assetsPath -Raw | ConvertFrom-Json -AsHashtable
foreach ($entry in $dependencyGraph.libraries.GetEnumerator()) {
    if ($entry.Value.type -ne 'package') { continue }
    $packageDirectory = Join-Path $env:NUGET_PACKAGES $entry.Value.path
    if (-not (Test-Path -LiteralPath $packageDirectory)) { continue }
    $prefix = $entry.Key.Replace('/','-')
    Get-ChildItem -LiteralPath $packageDirectory -File | Where-Object { $_.Name -match 'license|notice|\.nuspec$' } | ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $licenseDirectory ($prefix + '-' + $_.Name)) -Force
    }
}
$runtimeNotices = Join-Path $projectRoot '.tools/dotnet/ThirdPartyNotices.txt'
if (Test-Path -LiteralPath $runtimeNotices) { Copy-Item -LiteralPath $runtimeNotices -Destination "$licenseDirectory/dotnet-ThirdPartyNotices.txt" -Force }
$files = @('FishaoCompanion.exe','assets','docs','licenses') | ForEach-Object { Join-Path $publishDirectory $_ }
Compress-Archive -Path $files -DestinationPath (Join-Path $publishDirectory 'FishaoCompanion-Windows-x64.zip') -Force
