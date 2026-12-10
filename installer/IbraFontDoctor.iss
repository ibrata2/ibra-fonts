; IBRA FONT DOCTOR — Windows installer (for the current user, no administrator rights), Arabic first.
; برمجة وتطوير ابراهيم الخزرجي
; Built by the GitHub workflow or BUILD-ON-WINDOWS.ps1, which pass /DAppVersion=1.0.N /DSource=<published folder>

#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef Source
  #define Source "..\build\publish"
#endif

[Setup]
AppId={{D1CF7931-ECCB-4251-8682-0248EC8F3FDE}
AppName=IBRA FONT DOCTOR
AppVersion={#AppVersion}
AppVerName=IBRA FONT DOCTOR {#AppVersion}
AppPublisher=إبراهيم الخزرجي — IBRAPROGRAM
AppPublisherURL=https://github.com/ibrata2/ibra-fonts
AppSupportURL=https://t.me/ibraprogram
AppUpdatesURL=https://github.com/ibrata2/ibra-fonts/releases/latest
AppCopyright=برمجة وتطوير ابراهيم الخزرجي
VersionInfoVersion={#AppVersion}
VersionInfoDescription=IBRA FONT DOCTOR — طبيب الخطوط
DefaultDirName={autopf}\IBRA FONT DOCTOR
DefaultGroupName=IBRA FONT DOCTOR
DisableProgramGroupPage=yes
DisableDirPage=auto
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
SetupIconFile=..\assets\ibrafont.ico
WizardImageFile=wizard-side-100.bmp,wizard-side-150.bmp,wizard-side-200.bmp
WizardSmallImageFile=wizard-corner-100.bmp,wizard-corner-150.bmp,wizard-corner-200.bmp
UninstallDisplayIcon={app}\IbraFontDoctor.exe
UninstallDisplayName=IBRA FONT DOCTOR
OutputDir=..\build\installer
OutputBaseFilename=IBRA-Font-Doctor-Setup
Compression=lzma2/ultra64
SolidCompression=yes
LZMAUseSeparateProcess=yes
WizardStyle=modern
ShowLanguageDialog=auto
MinVersion=10.0.17763
CloseApplications=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "ar"; MessagesFile: "compiler:Languages\Arabic.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
ar.DesktopIcon=إنشاء اختصار على سطح المكتب
en.DesktopIcon=Create a desktop shortcut
ar.Extras=خيارات:
en.Extras=Options:
ar.Launch=تشغيل IBRA FONT DOCTOR
en.Launch=Start IBRA FONT DOCTOR

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"; GroupDescription: "{cm:Extras}"

[Files]
Source: "{#Source}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\IBRA FONT DOCTOR"; Filename: "{app}\IbraFontDoctor.exe"
Name: "{autodesktop}\IBRA FONT DOCTOR"; Filename: "{app}\IbraFontDoctor.exe"; Tasks: desktopicon

[Run]
; The app starts in the language of the installer the first time.
Filename: "{app}\IbraFontDoctor.exe"; Parameters: "--lang {language}"; Description: "{cm:Launch}"; Flags: nowait postinstall skipifsilent
; After an update from inside the app (silent install), start it again.
Filename: "{app}\IbraFontDoctor.exe"; Flags: nowait; Check: WizardSilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[Code]
{ Closes a running copy so every file can be replaced. History, backups and settings (in %LOCALAPPDATA%) are kept. }
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Code: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im IbraFontDoctor.exe', '', SW_HIDE, ewWaitUntilTerminated, Code);
  Sleep(400);
  Result := '';
end;
