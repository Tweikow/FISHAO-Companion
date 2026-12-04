param([string]$Filter="",[string]$LogFileName="tests.trx")
. "$PSScriptRoot/env.ps1"
$testArguments=@('test',"$projectRoot/tests/FishaoCompanion.Tests",'-c','Release','-m:1','--logger',"trx;LogFileName=$LogFileName",'--results-directory',"$projectRoot/TestResults")
if($Filter){$testArguments+=@('--filter',$Filter)}
& $script:dotnet @testArguments
if ($LASTEXITCODE -ne 0) { throw 'Tests échoués.' }
