. "$PSScriptRoot/env.ps1"
& $script:dotnet publish "$projectRoot/src/FishaoCompanion.App" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false -m:1 -o "$projectRoot/dist"
if ($LASTEXITCODE -ne 0) { throw 'Publication échouée.' }
$documentation = Join-Path $projectRoot 'dist/docs'
New-Item -ItemType Directory -Force $documentation | Out-Null
Get-ChildItem -LiteralPath $projectRoot -Filter '*.md' -File | Copy-Item -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/SPECIFICATION.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/CAPTURE_QTE.md", "$projectRoot/docs/QTE_RELIABILITY.md", "$projectRoot/docs/CAPTURE_PERFORMANCE.md", "$projectRoot/docs/CAPTURE_READINESS.md" -Destination $documentation -Force
Copy-Item -LiteralPath "$projectRoot/docs/INVENTORY_MARKET.md" -Destination $documentation -Force
$licenseDirectory = Join-Path $projectRoot 'dist/licenses'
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
$files = @('FishaoCompanion.exe','assets','docs','licenses') | ForEach-Object { Join-Path "$projectRoot/dist" $_ }
Compress-Archive -Path $files -DestinationPath "$projectRoot/dist/FishaoCompanion-Windows-x64.zip" -Force
