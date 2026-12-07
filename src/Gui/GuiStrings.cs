using ADPasswordReminder.Core;

namespace ADPasswordReminder.Gui;

/// <summary>All GUI texts: English (default) and German.</summary>
public static class GuiStrings
{
    public static void Register()
    {
        Localizer.Register(new Dictionary<string, (string, string)>
        {
            // general
            ["btn.save"] = ("Save", "Speichern"),
            ["btn.close"] = ("Close", "Schließen"),
            ["btn.cancel"] = ("Cancel", "Abbrechen"),
            ["btn.apply"] = ("Apply", "Übernehmen"),
            ["lbl.language"] = ("Language", "Sprache"),
            ["lbl.version"] = ("Version {0}", "Version {0}"),
            ["lbl.days"] = ("days", "Tage"),

            // tabs
            ["tab.ad"] = ("Active Directory", "Active Directory"),
            ["tab.smtp"] = ("SMTP", "SMTP"),
            ["tab.schedule"] = ("Schedule / Report", "Zeitplan / Bericht"),
            ["tab.template"] = ("Mail template", "Mailvorlage"),
            ["tab.test"] = ("Test mail", "Testmail"),
            ["tab.overview"] = ("Overview", "Übersicht"),
            ["tab.service"] = ("Service", "Dienst"),
            ["tab.about"] = ("About / Requirements", "Info / Voraussetzungen"),

            // Active Directory
            ["ad.org"] = ("Organization (for the mail template)", "Organisation (für die Mailvorlage)"),
            ["ad.bases"] = ("OUs to check (empty = entire domain):", "Zu prüfende OUs (leer = gesamte Domäne):"),
            ["btn.pickOus"] = ("Pick from AD…", "Aus AD wählen…"),
            ["btn.removeSel"] = ("Remove selected", "Auswahl entfernen"),
            ["btn.addDn"] = ("Add DN", "DN hinzufügen"),
            ["ad.include"] = ("Only members of this group (DN)", "Nur Mitglieder dieser Gruppe (DN)"),
            ["ad.exclude"] = ("Exclude members of this group (DN)", "Mitglieder dieser Gruppe ausschließen (DN)"),
            ["ad.groupHint"] = (
                "Groups are optional. Nested memberships are taken into account. Only enabled accounts whose password can expire are checked.",
                "Gruppen sind optional. Verschachtelte Mitgliedschaften werden berücksichtigt. Es werden nur aktive Konten geprüft, deren Kennwort ablaufen kann."),
            ["ad.ccManager"] = ("CC the manager (AD attribute \"manager\")", "Vorgesetzten in CC setzen (AD-Attribut „manager“)"),
            ["ad.ccFrom"] = ("only when this many days are left or fewer:", "nur bei einer Restlaufzeit von höchstens:"),

            // SMTP
            ["smtp.server"] = ("SMTP server", "SMTP-Server"),
            ["smtp.security"] = ("Encryption", "Verschlüsselung"),
            ["smtp.secNone"] = ("None (unencrypted)", "Keine (unverschlüsselt)"),
            ["smtp.secStartTls"] = ("STARTTLS (usually port 587)", "STARTTLS (meist Port 587)"),
            ["smtp.secSsl"] = ("SSL/TLS direct (usually port 465)", "SSL/TLS direkt (meist Port 465)"),
            ["smtp.port"] = ("Port", "Port"),
            ["smtp.acceptCert"] = ("Accept invalid / self-signed certificates", "Ungültige/selbstsignierte Zertifikate akzeptieren"),
            ["smtp.useAuth"] = ("Sign in with user name and password", "Mit Benutzername und Kennwort anmelden"),
            ["smtp.user"] = ("User name", "Benutzername"),
            ["smtp.password"] = ("Password", "Kennwort"),
            ["smtp.passStored"] = ("(saved – leave empty to keep)", "(gespeichert – leer lassen zum Beibehalten)"),
            ["smtp.from"] = ("Sender address", "Absenderadresse"),
            ["smtp.fromName"] = ("Sender name (optional)", "Absendername (optional)"),
            ["smtp.replyTo"] = ("Reply-to (optional)", "Antwort an (optional)"),
            ["smtp.bcc"] = ("BCC (optional, separate with comma)", "BCC (optional, mehrere mit Komma)"),

            // schedule
            ["sch.runAt"] = ("Run daily at", "Tägliche Ausführung um"),
            ["sch.days"] = ("Notification days (comma separated)", "Benachrichtigungstage (mit Komma)"),
            ["sch.daysHint"] = (
                "Example: 21,14,7,5,4,3,2,1. Each stage is sent at most once per password expiry. Missed stages (e.g. server was off) are caught up.",
                "Beispiel: 21,14,7,5,4,3,2,1. Pro Kennwort-Ablauf wird jede Stufe höchstens einmal versendet. Verpasste Stufen (z. B. Server war aus) werden nachgeholt."),
            ["sch.dryRun"] = ("Dry-run mode (no mails are sent)", "Trockenlauf-Modus (es werden keine Mails gesendet)"),
            ["sch.logDays"] = ("Keep log files (days)", "Logdateien aufbewahren (Tage)"),
            ["sch.summary"] = ("Send a daily summary to administrators", "Tägliche Zusammenfassung an Administratoren senden"),
            ["sch.summaryTo"] = ("Summary recipients", "Empfänger der Zusammenfassung"),
            ["sch.onlyActivity"] = ("Only send when something happened", "Nur senden, wenn etwas passiert ist"),
            ["sch.summaryHint"] = (
                "The summary lists sent mails, errors, users without an email address and passwords that have already expired.",
                "Die Zusammenfassung listet versendete Mails, Fehler, Benutzer ohne Mailadresse und bereits abgelaufene Kennwörter."),

            // template
            ["tpl.subject"] = ("Subject (placeholders allowed)", "Betreff (Platzhalter erlaubt)"),
            ["tpl.overrides"] = (
                "Different subject per stage, one per line, e.g.  1=Your password expires tomorrow",
                "Abweichender Betreff je Stufe, eine Zeile je Eintrag, z. B.  1=Ihr Kennwort läuft morgen ab"),
            ["tpl.logo"] = ("Logo (optional, PNG/JPG)", "Logo (optional, PNG/JPG)"),
            ["tpl.insert"] = (
                "Insert placeholder at the cursor position (hover for details):",
                "Platzhalter an der Cursorposition einfügen (Maus darüber für Details):"),
            ["tpl.body"] = ("HTML text of the mail", "HTML-Text der Mail"),
            ["tpl.subjectPrefix"] = ("Subject:", "Betreff:"),
            ["btn.preview"] = ("Update preview", "Vorschau aktualisieren"),
            ["btn.defaultTpl"] = ("Load default template", "Standardvorlage laden"),
            ["dlg.imageFilter"] = ("Images|*.png;*.jpg;*.jpeg;*.gif|All files|*.*", "Bilder|*.png;*.jpg;*.jpeg;*.gif|Alle Dateien|*.*"),
            ["msg.resetTpl"] = ("Replace subject and text with the default template?", "Betreff und Text durch die Standardvorlage ersetzen?"),
            ["title.defaultTpl"] = ("Default template", "Standardvorlage"),

            // placeholder buttons (label) and descriptions (tooltip)
            ["ph.DisplayName"] = ("Display name", "Anzeigename"),
            ["phd.DisplayName"] = ("Display name of the user", "Anzeigename des Benutzers"),
            ["ph.FirstName"] = ("First name", "Vorname"),
            ["phd.FirstName"] = ("First name", "Vorname"),
            ["ph.LastName"] = ("Last name", "Nachname"),
            ["phd.LastName"] = ("Last name", "Nachname"),
            ["ph.Username"] = ("Username", "Benutzername"),
            ["phd.Username"] = ("Logon name (sAMAccountName)", "Anmeldename (sAMAccountName)"),
            ["ph.Email"] = ("Email address", "Mailadresse"),
            ["phd.Email"] = ("Email address of the user", "Mailadresse des Benutzers"),
            ["ph.ExpiryDate"] = ("Expiry date", "Ablaufdatum"),
            ["phd.ExpiryDate"] = ("Date the password expires, e.g. 31.12.2026", "Ablaufdatum, z. B. 31.12.2026"),
            ["ph.ExpiryTime"] = ("Expiry time", "Ablaufzeit"),
            ["phd.ExpiryTime"] = ("Time of day the password expires, e.g. 14:35", "Uhrzeit des Ablaufs, z. B. 14:35"),
            ["ph.DaysLeft"] = ("Days left", "Resttage"),
            ["phd.DaysLeft"] = ("Remaining days as a number", "Verbleibende Tage als Zahl"),
            ["ph.TimeLeft"] = ("Time left (text)", "Restzeit (Text)"),
            ["phd.TimeLeft"] = ("today / tomorrow / in 5 days", "heute / morgen / in 5 Tagen"),
            ["ph.MinLength"] = ("Min. length", "Mindestlänge"),
            ["phd.MinLength"] = ("Minimum password length (Default Domain Policy)", "Mindestlänge (Default Domain Policy)"),
            ["ph.MaxAgeDays"] = ("Max. age (days)", "Max. Alter (Tage)"),
            ["phd.MaxAgeDays"] = ("Maximum password age in days (Default Domain Policy)", "Maximales Kennwortalter in Tagen (Default Domain Policy)"),
            ["ph.HistoryCount"] = ("Password history", "Kennwort-Historie"),
            ["phd.HistoryCount"] = ("Number of remembered passwords (Default Domain Policy)", "Anzahl gemerkter Kennwörter (Default Domain Policy)"),
            ["ph.SenderAddress"] = ("Sender address", "Absenderadresse"),
            ["phd.SenderAddress"] = ("Sender address from the SMTP settings", "Absenderadresse aus den SMTP-Einstellungen"),
            ["ph.ReplyToAddress"] = ("Reply-to", "Antwort an"),
            ["phd.ReplyToAddress"] = ("Reply-to address (sender address if none is set)", "Antwortadresse (Absenderadresse, falls keine gesetzt ist)"),
            ["ph.Organization"] = ("Organization", "Organisation"),
            ["phd.Organization"] = ("Organization name from the settings", "Name der Organisation aus den Einstellungen"),
            ["ph.Logo"] = ("Logo", "Logo"),
            ["phd.Logo"] = ("Embedded logo (if one is set)", "Eingebettetes Logo (falls eingestellt)"),

            // test mail
            ["test.to"] = ("Test recipient (email)", "Testempfänger (E-Mail)"),
            ["test.user"] = ("Use data of this AD user (optional)", "Daten dieses AD-Benutzers verwenden (optional)"),
            ["test.days"] = ("Simulated days left", "Verbleibende Tage simulieren"),
            ["test.hint"] = (
                "The test mail uses the current settings from this window (even unsaved ones), goes only to the test recipient (no BCC/CC) and has \"[TEST]\" in the subject. Without a user name, sample data is used.",
                "Die Testmail nutzt die aktuellen Einstellungen aus diesem Fenster (auch ungespeichert), geht nur an den Testempfänger (kein BCC/CC) und trägt „[TEST]“ im Betreff. Ohne Benutzername werden Beispieldaten verwendet."),
            ["btn.sendTest"] = ("Send test mail", "Testmail senden"),
            ["test.sending"] = ("Sending …", "Sende …"),
            ["test.sent"] = ("Test mail sent to {0} ({1}).", "Testmail an {0} gesendet ({1})."),
            ["test.error"] = ("ERROR:", "FEHLER:"),

            // overview
            ["ov.colName"] = ("Name", "Name"),
            ["ov.colUser"] = ("User", "Benutzer"),
            ["ov.colMail"] = ("Email", "E-Mail"),
            ["ov.colExpiry"] = ("Expires", "Läuft ab"),
            ["ov.colDays"] = ("Days left", "Resttage"),
            ["ov.colLast"] = ("Last sent", "Zuletzt gesendet"),
            ["ov.within"] = ("Passwords expiring within", "Kennwörter, die innerhalb von"),
            ["ov.daysExpire"] = ("days:", "Tagen ablaufen:"),
            ["btn.load"] = ("Load", "Laden"),
            ["btn.dryRunLocal"] = ("Dry run (local)", "Trockenlauf (lokal)"),
            ["ov.log"] = ("Log (current log file):", "Protokoll (aktuelle Logdatei):"),
            ["btn.refreshLog"] = ("Refresh", "Aktualisieren"),
            ["ov.lastSent"] = ("Stage {0} on {1}", "Stufe {0} am {1}"),
            ["ov.noMail"] = ("(no email address)", "(keine Mailadresse)"),
            ["title.dryResult"] = ("Dry run – result", "Trockenlauf – Ergebnis"),
            ["res.mode"] = ("Mode:", "Modus:"),
            ["res.modeDry"] = ("Dry run (nothing was sent or saved)", "Trockenlauf (es wurde nichts gesendet oder gespeichert)"),
            ["res.modeLive"] = ("Live", "Live"),
            ["res.mails"] = ("Mails ({0}):", "Mails ({0}):"),
            ["res.entry"] = (
                "{0,-10} {1} <{2}> – expires {3}, {4} days left, stage {5}",
                "{0,-10} {1} <{2}> – Ablauf {3}, Rest {4} Tage, Stufe {5}"),
            ["res.noMail"] = ("Without email address ({0}):", "Ohne Mailadresse ({0}):"),
            ["res.expired"] = ("Already expired ({0}):", "Bereits abgelaufen ({0}):"),

            // service
            ["btn.start"] = ("Start", "Starten"),
            ["btn.stop"] = ("Stop", "Beenden"),
            ["btn.restart"] = ("Restart", "Neu starten"),
            ["btn.runNow"] = ("Run now (live)", "Jetzt ausführen (live)"),
            ["svc.hint"] = (
                "\"Run now\" asks the service to start a real run immediately (mails are sent unless dry-run mode is on). There is no need to restart the service after saving settings – it re-reads the configuration itself.",
                "„Jetzt ausführen“ beauftragt den Dienst, sofort einen echten Lauf zu starten (Mails werden versendet, sofern der Trockenlauf-Modus aus ist). Den Dienst nach dem Speichern der Einstellungen nicht neu starten – er liest die Konfiguration selbst neu ein."),
            ["svc.status"] = ("Service status:", "Dienststatus:"),
            ["svc.running"] = ("running", "läuft"),
            ["svc.stopped"] = ("stopped", "gestoppt"),
            ["svc.starting"] = ("starting …", "startet …"),
            ["svc.stopping"] = ("stopping …", "wird beendet …"),
            ["svc.notInstalled"] = ("service not installed", "Dienst nicht installiert"),
            ["svc.lastNone"] = ("Last run: none yet", "Letzter Lauf: noch keiner"),
            ["svc.last"] = (
                "Last run: {0} – {1} sent, {2} failed, {3} without email address",
                "Letzter Lauf: {0} – {1} gesendet, {2} Fehler, {3} ohne Mailadresse"),
            ["svc.lastDry"] = ("(dry run)", "(Trockenlauf)"),
            ["title.service"] = ("Service", "Dienst"),
            ["msg.svcNotRunning"] = ("The service is not running. Please start it first.", "Der Dienst läuft nicht. Bitte zuerst starten."),
            ["msg.runRequested"] = (
                "The service has been asked to run (it starts within a few seconds). The result appears here under \"Last run\" and in the log.",
                "Der Dienst wurde beauftragt (Start innerhalb weniger Sekunden). Das Ergebnis erscheint hier unter „Letzter Lauf“ und im Protokoll."),

            // about
            ["about.repo"] = ("Repository:", "Repository:"),
            ["about.text"] = (
@"REQUIREMENTS

Operating system
  Windows Server 2022 or Windows Server 2025 (x64). No separate .NET installation is needed, it is included.

Domain
  The server must be a member of the Active Directory domain (or a domain controller) and be able to reach a domain controller.

Permissions
  Setup and this configuration window need administrator rights.
  By default the service runs as LocalSystem and reads Active Directory with the computer account of the server.
  Alternatively use a gMSA or domain service account with read access to the user objects and the right ""Log on as a service"".

Active Directory
  Users are only notified if the ""mail"" attribute is filled in. Only enabled accounts whose password can expire are checked.

SMTP
  An SMTP server that is reachable from this server (provider, mail gateway or local relay). Exchange or Microsoft 365 is NOT required.
  Supported: unencrypted, STARTTLS and SSL/TLS, with or without login.
  The sender address must be allowed to send through that server.

Network
  Outgoing connection to the SMTP server port (usually 25, 465 or 587) and to a domain controller (LDAP).

Data
  Configuration, state and logs are stored in C:\ProgramData\ADPasswordReminder.


LICENSE

ADPassword-Reminder is free software under the MIT License. It can be used by everyone, privately and commercially, free of charge.
Used components: MailKit / MimeKit and .NET (all MIT License). See THIRD-PARTY-NOTICES.txt in the installation folder.",
@"VORAUSSETZUNGEN

Betriebssystem
  Windows Server 2022 oder Windows Server 2025 (x64). Eine separate .NET-Installation ist nicht nötig, sie ist enthalten.

Domäne
  Der Server muss Mitglied der Active-Directory-Domäne (oder ein Domänencontroller) sein und einen Domänencontroller erreichen können.

Berechtigungen
  Setup und dieses Konfigurationsfenster benötigen Administratorrechte.
  Standardmäßig läuft der Dienst als LocalSystem und liest das Active Directory mit dem Computerkonto des Servers.
  Alternativ ein gMSA oder Domänen-Dienstkonto mit Leserechten auf die Benutzerobjekte und dem Recht „Anmelden als Dienst“.

Active Directory
  Benutzer werden nur benachrichtigt, wenn das Attribut „mail“ gefüllt ist. Geprüft werden nur aktive Konten, deren Kennwort ablaufen kann.

SMTP
  Ein SMTP-Server, der von diesem Server aus erreichbar ist (Provider, Mail-Gateway oder lokales Relay). Exchange oder Microsoft 365 sind NICHT nötig.
  Unterstützt: unverschlüsselt, STARTTLS und SSL/TLS, mit oder ohne Anmeldung.
  Die Absenderadresse muss über diesen Server senden dürfen.

Netzwerk
  Ausgehende Verbindung zum Port des SMTP-Servers (meist 25, 465 oder 587) und zu einem Domänencontroller (LDAP).

Daten
  Konfiguration, Zustand und Logs liegen in C:\ProgramData\ADPasswordReminder.


LIZENZ

ADPassword-Reminder ist freie Software unter der MIT-Lizenz. Sie kann von jedem privat und kommerziell kostenlos genutzt werden.
Verwendete Komponenten: MailKit / MimeKit und .NET (alle MIT-Lizenz). Siehe THIRD-PARTY-NOTICES.txt im Installationsordner."),

            // errors and dialogs
            ["err.badDay"] = ("Invalid notification day: \"{0}\".", "Ungültiger Benachrichtigungstag: „{0}“."),
            ["err.noDay"] = ("Please enter at least one notification day.", "Bitte mindestens einen Benachrichtigungstag angeben."),
            ["err.loadOus"] = ("OUs could not be loaded from Active Directory: {0}", "OUs konnten nicht aus dem AD geladen werden: {0}"),
            ["err.needServer"] = ("Please enter the SMTP server first.", "Bitte zuerst den SMTP-Server eintragen."),
            ["err.needFrom"] = ("Please enter a sender address first.", "Bitte zuerst eine Absenderadresse eintragen."),
            ["err.needTo"] = ("Please enter a test recipient.", "Bitte einen Testempfänger angeben."),
            ["err.userNotFound"] = ("User \"{0}\" was not found in Active Directory.", "Benutzer „{0}“ wurde im AD nicht gefunden."),
            ["err.adQuery"] = ("Active Directory query failed: {0}", "AD-Abfrage fehlgeschlagen: {0}"),
            ["err.svc"] = ("Service control failed: {0}", "Dienststeuerung fehlgeschlagen: {0}"),
            ["title.error"] = ("Error", "Fehler"),
            ["title.saved"] = ("Saved", "Gespeichert"),
            ["msg.saved"] = ("Settings saved. The service picks them up automatically.", "Einstellungen gespeichert. Der Dienst übernimmt sie automatisch."),

            // OU picker
            ["ou.title"] = ("Select OUs", "OUs auswählen"),
        });
    }
}
