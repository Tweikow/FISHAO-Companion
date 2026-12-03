. "$PSScriptRoot/env.ps1"
& $script:dotnet test "$projectRoot/tests/FishaoCompanion.Tests" -c Release -m:1 --logger 'trx;LogFileName=tests.trx' --results-directory "$projectRoot/TestResults"
if ($LASTEXITCODE -ne 0) { throw 'Tests échoués.' }
