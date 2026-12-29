; Staj ve İş Başvuru Takip Sistemi - Inno Setup kurulum betiği
; Kullanım: önce "dotnet publish" ile publish klasörünü oluşturun, sonra bu dosyayı Inno Setup ile derleyin.

#define UygulamaAdi "Staj ve İş Başvuru Takip Sistemi"
#define UygulamaSurumu "1.0.0"
#define UygulamaExe "StajTakip.UI.exe"

[Setup]
AppId={{6B1E2A54-3C1D-4E0B-9C7A-5A2F1D9E7B31}
AppName={#UygulamaAdi}
AppVersion={#UygulamaSurumu}
AppPublisher=Aylin Akagündüz - Fırat Üniversitesi
DefaultDirName={autopf}\StajTakip
DefaultGroupName=StajTakip
DisableProgramGroupPage=yes
OutputDir=cikti
OutputBaseFilename=StajTakip_Kurulum
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#UygulamaExe}

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; API anahtarı içeren ayar dosyası ve hata ayıklama dosyaları kuruluma eklenmez
Source: "..\publish\*"; DestDir: "{app}"; Excludes: "appsettings.local.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#UygulamaExe}"
Name: "{group}\{cm:UninstallProgram,{#UygulamaAdi}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#UygulamaExe}"; Tasks: masaustu

[Run]
Filename: "{app}\{#UygulamaExe}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; Flags: nowait postinstall skipifsilent
