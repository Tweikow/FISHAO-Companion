param([switch]$All)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$cache=Join-Path $root '.tools/farm-public'
New-Item -ItemType Directory -Force $cache | Out-Null
$seed=Get-Content (Join-Path $root 'assets/seed.json') -Raw | ConvertFrom-Json
foreach($fish in $seed.Fish){
    $target=Join-Path $cache ($fish.Id+'.html')
    if(Test-Path -LiteralPath $target){continue}
    Start-Sleep -Milliseconds 1500
    $url='https://www.fishao.net/wiki/fish/'+$fish.Id
    $page=Invoke-WebRequest $url -TimeoutSec 30
    if($page.StatusCode -ne 200 -or $page.Content -notmatch 'odds:\['){throw ('Source invalide : '+$url)}
    [IO.File]::WriteAllText($target,$page.Content)
    Write-Output ('Fiche '+$fish.Id+' sauvegardée')
}
