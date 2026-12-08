param([Parameter(Mandatory)][string]$PreviousInstaller,[Parameter(Mandatory)][string]$FinalInstaller,[Parameter(Mandatory)][string]$ReleaseDirectory,[Parameter(Mandatory)][Guid]$TestIdentity)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
$root=Join-Path $projectRoot ('.tools/phase6-install-'+[Guid]::NewGuid().ToString('N'))
$installDir=Join-Path $root 'application avec espaces'
$reports=Join-Path $projectRoot 'TestResults/phase6/installer'
New-Item -ItemType Directory -Force $root,$reports | Out-Null
$registration='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{'+$TestIdentity.ToString('D').ToUpperInvariant()+'}_is1'
if(Test-Path -LiteralPath $registration){throw 'Identité déjà enregistrée : aucune désinstallation automatique.'}
$personalExe='C:\Users\remyd\AppData\Local\Programs\FishaoCompanion\FishaoCompanion.exe'
$personalHash=(Get-FileHash -LiteralPath $personalExe).Hash
$personalProcess=@(Get-Process FishaoCompanion -ErrorAction SilentlyContinue | Where-Object Path -EQ $personalExe | Select-Object -ExpandProperty Id)
$checks=[ordered]@{Success=$false;Root=$root;TestIdentity=$TestIdentity.ToString();PersonalBeforeSha256=$personalHash}
function Install([string]$installer,[string]$name){
 $p=Start-Process -FilePath $installer -WindowStyle Hidden -Wait -PassThru -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/NOCLOSEAPPLICATIONS','/NOICONS','/TASKS=""',('/DIR="'+$installDir+'"'),('/LOG="'+(Join-Path $reports ($name+'.log'))+'"'))
 if($p.ExitCode -ne 0){throw "Installateur $name : code $($p.ExitCode)"}
}
function AppCheck([string]$name,[string[]]$arguments){
 $report=Join-Path $reports ($name+'.json')
 $p=Start-Process -FilePath (Join-Path $installDir 'FishaoCompanion.exe') -WindowStyle Hidden -PassThru -ArgumentList ($arguments+@('--report',('"'+$report+'"')))
 if(-not $p.WaitForExit(60000)){throw "Processus de test en attente : $($p.Id)"}
 if($p.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $report)){throw "Démarrage $name échoué"}
 $r=Get-Content -LiteralPath $report -Raw | ConvertFrom-Json
 if(-not $r.Success){throw "Contrôle $name échoué"};return $r
}
try{
 Install $PreviousInstaller 'previous-install'
 $previous=AppCheck 'previous-start' @('--smoke-test')
 $checks.PreviousVersion=(Get-Item (Join-Path $installDir 'FishaoCompanion.exe')).VersionInfo.FileVersion
 $profile=Join-Path $root 'user-profile-v1';New-Item -ItemType Directory $profile | Out-Null
 Copy-Item -LiteralPath (Join-Path $previous.Root 'companion.db') -Destination (Join-Path $profile 'companion.db')
 & python -c "import sqlite3,sys; c=sqlite3.connect(sys.argv[1]); c.execute('INSERT OR REPLACE INTO Settings(Key,Json) VALUES(?,?)',('phase6-persist','42')); c.commit(); c.close()" (Join-Path $profile 'companion.db')
 if($LASTEXITCODE -ne 0){throw 'Sentinelle de réglage isolé non créée'}
 $unmanaged=Join-Path $installDir 'fichier-non-gere.txt';Set-Content -LiteralPath $unmanaged -Value 'Conserver ce fichier.'
 Install $FinalInstaller 'upgrade'
 $checks.Upgrade=AppCheck 'upgrade-profile-v1' @('--phase6-profile-check','--test-profile',('"'+$profile+'"'))
 Install $FinalInstaller 'reinstall'
 $checks.Reinstall=AppCheck 'reinstall-profile-v1' @('--phase6-profile-check','--test-profile',('"'+$profile+'"'))
 $checks.Files=@(Get-ChildItem -LiteralPath $ReleaseDirectory -Recurse -File | Where-Object Extension -NotIn @('.zip','.pdb') | ForEach-Object {
   $relative=[IO.Path]::GetRelativePath($ReleaseDirectory,$_.FullName);$target=Join-Path $installDir $relative
   # Installer has an explicit, narrower documentation list; application/assets/licenses must match.
   if($relative -eq 'FishaoCompanion.exe' -or $relative.StartsWith('assets') -or $relative.StartsWith('licenses')){
     if(-not(Test-Path -LiteralPath $target) -or (Get-FileHash $_.FullName).Hash -ne (Get-FileHash $target).Hash){throw "Charge utile différente : $relative"};$relative
   }
 })
 $migration=Join-Path $reports 'migration.json';$v2=Join-Path $root 'user-profile-v2'
 $p=Start-Process -FilePath (Join-Path $installDir 'FishaoCompanion.exe') -WindowStyle Hidden -PassThru -Wait -ArgumentList @('--phase1-migrate-copy','--snapshot',('"'+(Join-Path $profile 'companion.db')+'"'),'--target-profile',('"'+$v2+'"'),'--report',('"'+$migration+'"'))
 if($p.ExitCode -ne 0 -or -not(Get-Content $migration -Raw | ConvertFrom-Json).Success){throw 'Migration isolée depuis profil précédent échouée'}
 $checks.ActivationV2=AppCheck 'activation-v2' @('--phase6-profile-check','--test-profile',('"'+$v2+'"'))
 $checks.OriginalV1Retained=Test-Path -LiteralPath (Join-Path $profile 'companion.db')
 $checks.NoShortcuts=@(Get-ChildItem $reports -Filter '*.log' | Select-String 'Saving shortcut to file').Count -eq 0
}finally{
 $uninstaller=Join-Path $installDir 'unins000.exe'
 if(Test-Path -LiteralPath $uninstaller){$p=Start-Process -FilePath $uninstaller -WindowStyle Hidden -Wait -PassThru -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART',('/LOG="'+(Join-Path $reports 'uninstall.log')+'"'));$checks.Uninstall=$p.ExitCode -eq 0 -and -not(Test-Path -LiteralPath (Join-Path $installDir 'FishaoCompanion.exe')) -and -not(Test-Path -LiteralPath $registration)}
 $checks.UnmanagedPreserved=Test-Path -LiteralPath (Join-Path $installDir 'fichier-non-gere.txt')
 $checks.UserProfilesPreserved=(Test-Path -LiteralPath (Join-Path $root 'user-profile-v1/companion.db')) -and (Test-Path -LiteralPath (Join-Path $root 'user-profile-v2/companion.db'))
 $checks.PersonalExeUnchanged=(Get-FileHash -LiteralPath $personalExe).Hash -eq $personalHash
 $checks.PersonalProcessPreserved=@($personalProcess | Where-Object {-not(Get-Process -Id $_ -ErrorAction SilentlyContinue)}).Count -eq 0
 $checks.TestProcessesRemaining=@(Get-Process FishaoCompanion -ErrorAction SilentlyContinue | Where-Object {$_.Path -like "$root*"}).Count
 $checks.Success=$checks.Contains('ActivationV2') -and $checks.Uninstall -and $checks.UnmanagedPreserved -and $checks.UserProfilesPreserved -and $checks.PersonalExeUnchanged -and $checks.PersonalProcessPreserved -and $checks.NoShortcuts -and $checks.TestProcessesRemaining -eq 0
 $checks | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath (Join-Path $reports 'results.json') -Encoding utf8
}
if(-not $checks.Success){throw 'Cycle incomplet : consulter results.json'}
$checks.Success=$false
# A fresh installation of the final version is a separate cycle with the same now-unregistered test identity.
Install $FinalInstaller 'fresh-final'
try{$checks.FreshFinal=AppCheck 'fresh-final-start' @('--smoke-test')}finally{$p=Start-Process -FilePath (Join-Path $installDir 'unins000.exe') -WindowStyle Hidden -Wait -PassThru -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART');if($p.ExitCode -ne 0 -or (Test-Path -LiteralPath $registration)){throw 'Désinstallation finale échouée'}}
$checks.Success=$checks.FreshFinal.Success -and (Test-Path -LiteralPath (Join-Path $installDir 'fichier-non-gere.txt'))
$checks | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath (Join-Path $reports 'results.json') -Encoding utf8
$checks | ConvertTo-Json -Depth 3
