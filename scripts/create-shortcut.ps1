. "$PSScriptRoot/env.ps1"
$targetPath = Join-Path $projectRoot 'dist/FishaoCompanion.exe'
if (-not (Test-Path -LiteralPath $targetPath)) { throw 'Publier le programme avant de creer le raccourci.' }
$desktopDirectory = [Environment]::GetFolderPath('DesktopDirectory')
$shortcutPath = Join-Path $desktopDirectory 'FISHAO Companion.lnk'
$shellObject = New-Object -ComObject WScript.Shell
$shortcut = $shellObject.CreateShortcut($shortcutPath)
if ((Test-Path -LiteralPath $shortcutPath) -and $shortcut.TargetPath -ne $targetPath) { throw 'Un raccourci homonyme vers une autre application existe déjà : il est conservé.' }
$shortcut.TargetPath = $targetPath
$shortcut.WorkingDirectory = Split-Path $targetPath
$shortcut.Description = 'FISHAO Companion — Overlay automatique'
$shortcut.IconLocation = "$targetPath,0"
$shortcut.Save()
if (-not (Test-Path -LiteralPath $shortcutPath)) { throw 'Creation du raccourci echouee.' }
Write-Output $shortcutPath
