; OyunDeneme - Inno Setup Kurulum Betigi
; GitHub ve son kullanici dagitimi icin tek tikla kurulum (SQLite gomulu)

[Setup]
AppId={{2F2969AC-68C8-4BBC-9599-5CF66B7FEA99}
AppName=OyunDeneme
AppVersion=1.0
AppPublisher=İsmail Alperen Türköz
DefaultDirName={autopf}\OyunDeneme
DefaultGroupName=OyunDeneme
AllowNoIcons=yes
OutputDir=.
OutputBaseFilename=setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\OyunDeneme\bin\Release\OyunDeneme.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\OyunDeneme\bin\Release\OyunDeneme.exe.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\OyunDeneme\bin\Release\System.Data.SQLite.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\OyunDeneme\bin\Release\x86\SQLite.Interop.dll"; DestDir: "{app}\x86"; Flags: ignoreversion
Source: "..\OyunDeneme\bin\Release\x64\SQLite.Interop.dll"; DestDir: "{app}\x64"; Flags: ignoreversion

[Icons]
Name: "{group}\OyunDeneme"; Filename: "{app}\OyunDeneme.exe"
Name: "{group}\{cm:UninstallProgram,OyunDeneme}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\OyunDeneme"; Filename: "{app}\OyunDeneme.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\OyunDeneme.exe"; Description: "{cm:LaunchProgram,OyunDeneme}"; Flags: nowait postinstall skipifsilent
