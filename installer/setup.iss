; Inno Setup 6 – installer for ADPassword-Reminder
; Prerequisite: run build.ps1 first (it creates dist\app and passes the version).

#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#define AppName "ADPassword-Reminder"
#define ServiceName "ADPasswordReminder"
#define GuiExe "ADPassword-Reminder.exe"
#define ServiceExe "ADPasswordReminder.Service.exe"

[Setup]
AppId={{3F6C1A52-8D47-4B9E-A1C3-5E2B9D70F814}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=MrLordChris
AppPublisherURL=https://github.com/MrLordChris/ADPassword-Reminder
AppSupportURL=https://github.com/MrLordChris/ADPassword-Reminder
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
OutputDir=..\dist
OutputBaseFilename=ADPassword-Reminder-Setup-{#AppVersion}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
MinVersion=10.0.14393
Compression=lzma2
SolidCompression=yes
LicenseFile=..\LICENSE.txt
UninstallDisplayIcon={app}\{#GuiExe}
DisableProgramGroupPage=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"

[Files]
Source: "..\dist\app\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Dirs]
Name: "{commonappdata}\ADPasswordReminder"

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#GuiExe}"
Name: "{group}\Uninstall {#AppName}"; Filename: "{uninstallexe}"

[Run]
; Restrict the data folder to SYSTEM and Administrators
Filename: "{sys}\icacls.exe"; Parameters: """{commonappdata}\ADPasswordReminder"" /inheritance:r /grant:r *S-1-5-18:(OI)(CI)F *S-1-5-32-544:(OI)(CI)F"; Flags: runhidden
; Create the service (LocalSystem, delayed automatic start, restart on failure)
Filename: "{sys}\sc.exe"; Parameters: "create {#ServiceName} binPath= ""{app}\{#ServiceExe}"" start= delayed-auto DisplayName= ""{#AppName}"""; Flags: runhidden
Filename: "{sys}\sc.exe"; Parameters: "description {#ServiceName} ""Notifies users by email before their password expires."""; Flags: runhidden
Filename: "{sys}\sc.exe"; Parameters: "failure {#ServiceName} reset= 86400 actions= restart/60000/restart/60000/restart/60000"; Flags: runhidden
Filename: "{app}\{#GuiExe}"; Description: "Open configuration now"; Flags: postinstall nowait skipifsilent

[UninstallRun]
Filename: "{sys}\sc.exe"; Parameters: "stop {#ServiceName}"; Flags: runhidden; RunOnceId: "StopService"
Filename: "{sys}\sc.exe"; Parameters: "delete {#ServiceName}"; Flags: runhidden; RunOnceId: "DeleteService"

[Code]
// On an update: stop the running service so that the files can be replaced.
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\sc.exe'), 'stop {#ServiceName}', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Sleep(3000);
  Result := '';
end;
