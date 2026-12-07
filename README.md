# ADPassword-Reminder

Free Windows service that emails Active Directory users before their password expires.
Built for small domains without Exchange or Microsoft 365 (any SMTP server works).
Everything is configured in a GUI; the SMTP password is stored encrypted.

- Repository: https://github.com/MrLordChris/ADPassword-Reminder
- License: MIT – free for everyone, including commercial use
- Version: 1.0.0
- Languages: English (default) and German, selectable in the program

## Requirements

- Windows Server 2022 or 2025 (x64), member of the AD domain (or a domain controller)
- Administrator rights for setup and the configuration GUI
- An SMTP server reachable from the server (STARTTLS, SSL/TLS or unencrypted; with or without login)
- Users need the `mail` attribute filled in AD
- No separate .NET installation required (self-contained build)

These requirements are also listed in the program under **About / Requirements**.

## Project layout

| Folder | Contents |
|---|---|
| `src/Core` | AD queries, run logic, mail sending (MailKit), templates, encryption, logging, localization |
| `src/Service` | Windows service (worker service) |
| `src/Gui` | Configuration GUI (WinForms, starts with administrator rights) |
| `installer` | Inno Setup script |

## Build (on a Windows PC or server)

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
2. Optional: install [Inno Setup 6](https://jrsoftware.org/isinfo.php) (for the installer)
3. In PowerShell in the project folder: `.\build.ps1`

If PowerShell blocks the script: `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass`

Result: `dist\ADPassword-Reminder-Setup-1.0.0.exe` (without Inno Setup, the files are in `dist\app`).

The version number is defined once in `Directory.Build.props`.

## First steps

1. Run the installer (it creates the service "ADPasswordReminder" but does not start it yet).
2. Configure AD, SMTP, schedule and mail template in the GUI and click **Save**.
3. Tab **Test mail**: send a test mail to yourself.
4. Tab **Overview**: **Dry run (local)** shows who would get which mail, without sending anything.
5. Tab **Service**: start the service. Scheduled runs only happen while it is running.

Tip: keep dry-run mode enabled at first (tab "Schedule / Report") and check the log.

## Behavior

- One run per day at the configured time. If a run was missed (server was off), it catches up at the next start.
- The expiry date comes from `msDS-UserPasswordExpiryTimeComputed`, so Fine-Grained Password Policies are respected.
- Enabled accounts whose password can expire are checked. Accounts without an email address and already expired passwords appear in the administrator summary.
- Each stage is sent at most once per password expiry. If the user changes the password, the cycle starts over.
- Mail template: HTML with placeholders; in the GUI, buttons insert the placeholders at the cursor position (display name, first/last name, username, email, expiry date/time, days left, time left, password policy values, sender address, reply-to address, organization, logo).
- Changing the language in the GUI also switches the default mail template (a customized template is kept as is).

## Files and logs

- Configuration: `C:\ProgramData\ADPasswordReminder\config.json`
- State: `state.json`, last run: `status.json`
- Logs: `C:\ProgramData\ADPasswordReminder\Logs\` (rotated after the configured number of days); warnings, errors and run summaries also go to the Windows Event Log (Application, source "ADPasswordReminder")
- The service runs as LocalSystem by default and reads AD with the computer account. To use a gMSA instead: `sc config ADPasswordReminder obj= DOMAIN\gmsa$` and grant it full access to the data folder and the "Log on as a service" right.

## Third-party components

MailKit/MimeKit and .NET (all MIT License). See `THIRD-PARTY-NOTICES.txt`.

## Note

The code was written without a Windows/AD test environment. Please report build or runtime problems as issues in the repository.
