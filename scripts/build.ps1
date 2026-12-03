. "$PSScriptRoot/env.ps1"
& $script:dotnet build "$projectRoot/FishaoCompanion.sln" -c Release -m:1
if ($LASTEXITCODE -ne 0) { throw 'Compilation échouée.' }
