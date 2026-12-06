; HookCut kurulum betiği (Inno Setup 6).
; Derleme: önce tek dosya yayın, sonra ISCC:
;   dotnet publish src/Kesitci.App -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish
;   "%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe" installer\HookCut.iss
; Çıktı: installer\Output\HookCut-Setup-<sürüm>.exe
;
; Yönetici yetkisi istemez: kullanıcının kendi Programs klasörüne kurar (uygulama da her şeyi kullanıcı klasörlerine yazar).
; Kaldırırken yalnızca uygulamanın kendisi silinir; indirilen araçlar, model ve ayarlar (%LOCALAPPDATA%\HookCut,
; %APPDATA%\HookCut) ve kullanıcının videoları korunur.

#define AppName "HookCut"
#define AppVersion "1.0.0"
#define AppPublisher "HookCut"
#define AppUrl "https://github.com/ErkamUcan/hookCut"
#define AppExe "HookCut.exe"

[Setup]
AppId={{6D3B1F2A-8C4E-4E7B-9A51-2F0C7D9E4B11}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}
AppUpdatesURL={#AppUrl}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
SetupIconFile=..\src\Kesitci.App\Assets\hookcut.ico
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}
OutputDir=Output
OutputBaseFilename=HookCut-Setup-{#AppVersion}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\publish\{#AppExe}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent
