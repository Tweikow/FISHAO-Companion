#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifdef TestBuild
  #define InstallerId "{{6E64410E-1F52-4E35-A54C-7EE4FBA36D81}"
  #define InstallerName "FishaoCompanion-Setup-Test"
#else
  #define InstallerId "{{F75EC15E-CA12-4B58-93AE-43212D0C6BC9}"
  #define InstallerName "FishaoCompanion-Setup-Windows-x64"
#endif
#ifndef ReleaseDir
  #define ReleaseDir "..\dist"
#endif
#ifndef OutputDir
  #define OutputDir "..\dist"
#endif

[Setup]
AppId={#InstallerId}
AppName=FISHAO Companion
AppVersion={#AppVersion}
AppPublisher=FISHAO Companion
DefaultDirName={localappdata}\Programs\FishaoCompanion
DefaultGroupName=FISHAO Companion
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19041
OutputDir={#OutputDir}
OutputBaseFilename={#InstallerName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\FishaoCompanion.exe
CloseApplications=yes
RestartApplications=no
SetupLogging=yes
VersionInfoVersion={#AppVersion}

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "Créer un raccourci sur le Bureau"; GroupDescription: "Raccourcis :"

[Files]
Source: "{#ReleaseDir}\FishaoCompanion.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#ReleaseDir}\assets\*"; DestDir: "{app}\assets"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#ReleaseDir}\licenses\*"; DestDir: "{app}\licenses"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "LISEZ-MOI.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\USER_GUIDE.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\DATA_SAFETY.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\CAPTURE_QTE.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\QTE_RELIABILITY.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\CAPTURE_PERFORMANCE.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\INVENTORY_MARKET.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\MARKET_ERGONOMICS.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\FISHDEX.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\OVERLAY_GUIDE.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\KNOWN_LIMITATIONS.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\DATA_SOURCES.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\THIRD_PARTY_LICENSES.md"; DestDir: "{app}\docs"; Flags: ignoreversion
Source: "..\docs\import-example.json"; DestDir: "{app}\docs"; Flags: ignoreversion

[Icons]
Name: "{group}\FISHAO Companion"; Filename: "{app}\FishaoCompanion.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\FISHAO Companion"; Filename: "{app}\FishaoCompanion.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\FishaoCompanion.exe"; Description: "Lancer FISHAO Companion"; Flags: nowait postinstall skipifsilent

; Les données utilisateur dans LocalAppData\FishaoCompanion ne sont jamais
; incluses dans le paquet ni supprimées par la désinstallation.
