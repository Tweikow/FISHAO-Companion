param([Parameter(Mandatory)][string]$WorkDirectory)
. "$PSScriptRoot/env.ps1"
$tool = Join-Path $projectRoot '.tools/obfuscar/.store/obfuscar.globaltool/2.2.50/obfuscar.globaltool/2.2.50/tools/net10.0/any/GlobalTools.dll'
if (-not (Test-Path -LiteralPath $tool)) {
    throw 'Obfuscar 2.2.50 absent : dotnet tool install Obfuscar.GlobalTool --version 2.2.50 --tool-path .tools/obfuscar'
}
$assemblies = @(Get-Content -LiteralPath (Join-Path $WorkDirectory 'assemblies.txt') | Where-Object { $_ -match '\.dll$' })
if ($assemblies.Count -ne 3) { throw 'Les trois assemblages du produit sont requis.' }
$inputDir = Join-Path $WorkDirectory 'input'
$outputDir = Join-Path $WorkDirectory 'output'
New-Item -ItemType Directory -Force $inputDir, $outputDir | Out-Null
foreach ($file in $assemblies) { Copy-Item -LiteralPath $file -Destination $inputDir -Force }
$document = [System.Xml.XmlDocument]::new()
$root = $document.CreateElement('Obfuscator')
[void]$document.AppendChild($root)
function Add-Setting([string]$name, [string]$value) {
    $item = $document.CreateElement('Var'); $item.SetAttribute('name', $name); $item.SetAttribute('value', $value); [void]$root.AppendChild($item)
}
Add-Setting 'InPath' $inputDir
Add-Setting 'OutPath' $outputDir
Add-Setting 'KeepPublicApi' 'true'
Add-Setting 'HidePrivateApi' 'true'
Add-Setting 'RenameProperties' 'false'
Add-Setting 'RenameEvents' 'false'
Add-Setting 'AnalyzeXaml' 'true'
Add-Setting 'HideStrings' 'true'
Add-Setting 'UseUnicodeNames' 'false'
Add-Setting 'RegenerateDebugInfo' 'false'
Add-Setting 'LogFile' (Join-Path $WorkDirectory 'Mapping.xml')
$directories = Get-Content -LiteralPath (Join-Path $WorkDirectory 'dependencies.txt') |
    Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } |
    ForEach-Object { Split-Path $_ -Parent } | Sort-Object -Unique
foreach ($directory in $directories) {
    $search = $document.CreateElement('AssemblySearchPath'); $search.SetAttribute('path', $directory); [void]$root.AppendChild($search)
}
foreach ($file in $assemblies) {
    $module = $document.CreateElement('Module'); $module.SetAttribute('file', (Join-Path $inputDir (Split-Path $file -Leaf)))
    # Preserve names referenced by BAML and all reflected property/JSON contracts.
    # String hiding still applies outside explicitly excluded members.
    if ((Split-Path $file -Leaf) -eq 'FishaoCompanion.dll') {
        foreach ($type in @('FishaoCompanion.App.App', 'FishaoCompanion.App.OverlayWindow')) {
            $skip = $document.CreateElement('SkipType'); $skip.SetAttribute('name', $type)
            foreach ($flag in @('skipMethods', 'skipFields', 'skipProperties', 'skipEvents')) { $skip.SetAttribute($flag, 'true') }
            [void]$module.AppendChild($skip)
        }
    }
    [void]$root.AppendChild($module)
}
$config = Join-Path $WorkDirectory 'obfuscar.xml'
$document.Save($config)
& $script:dotnet $tool $config
if ($LASTEXITCODE -ne 0) { throw 'Protection des assemblages échouée.' }
foreach ($file in $assemblies) {
    $output = Join-Path $outputDir (Split-Path $file -Leaf)
    if (-not (Test-Path -LiteralPath $output)) { throw "Assemblage protégé absent : $output" }
    if ((Get-FileHash -LiteralPath $file).Hash -eq (Get-FileHash -LiteralPath $output).Hash) { throw "Assemblage inchangé : $output" }
}
