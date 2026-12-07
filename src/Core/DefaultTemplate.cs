namespace ADPasswordReminder.Core;

public static class DefaultTemplate
{
    public static string GetSubject(string lang) =>
        lang == "de" ? "Ihr Kennwort läuft {TimeLeft} ab" : "Your password expires {TimeLeft}";

    public static string GetBodyHtml(string lang) => lang == "de" ? BodyDe : BodyEn;

    const string BodyEn = """
<html>
<body style='background:#f5f5f5;font-family:Segoe UI,Arial,sans-serif;'>

<table width='650' align='center' cellpadding='0' cellspacing='0' style='background:#ffffff;border:1px solid #dddddd;'>

<tr>
<td style='background:#004174;color:white;padding:20px;'>
<h2 style='margin:0;'>{Logo}{Organization}</h2>
</td>
</tr>

<tr>
<td style='padding:20px;'>

<h3 style='color:#C50F1F;'>Your password expires soon</h3>

<p>Hello <b>{DisplayName}</b>,</p>

<p>Your password expires on <b>{ExpiryDate}</b>.</p>

<p><b>Time left:</b> {DaysLeft} days</p>

<p><b>Minimum requirements:</b></p>
<ul>
<li>at least {MinLength} characters</li>
<li>upper and lower case letters and at least 1 number</li>
<li>the password must be changed every {MaxAgeDays} days</li>
<li>the last {HistoryCount} passwords cannot be reused</li>
</ul>

<p>Please change your password in time to avoid your account being locked.</p>

<div style='background:#f3f2f1;padding:15px;border-left:4px solid #004174;margin-top:15px;margin-bottom:15px;'>
<b>How to change your password:</b><br><br>
1. Connect to a client<br>
2. Press CTRL + ALT + END<br>
3. Select "Change a password"
</div>

<p>If you have any questions or problems, please contact the support team.</p>

</td>
</tr>

<tr>
<td style='background:#f3f2f1;padding:10px;font-size:12px;color:#666666;text-align:center;'>
Automatically generated message
</td>
</tr>

</table>

</body>
</html>
""";

    const string BodyDe = """
<html>
<body style='background:#f5f5f5;font-family:Segoe UI,Arial,sans-serif;'>

<table width='650' align='center' cellpadding='0' cellspacing='0' style='background:#ffffff;border:1px solid #dddddd;'>

<tr>
<td style='background:#004174;color:white;padding:20px;'>
<h2 style='margin:0;'>{Logo}{Organization}</h2>
</td>
</tr>

<tr>
<td style='padding:20px;'>

<h3 style='color:#C50F1F;'>Ihr Kennwort läuft bald ab</h3>

<p>Hallo <b>{DisplayName}</b>,</p>

<p>Ihr Kennwort läuft am <b>{ExpiryDate}</b> ab.</p>

<p><b>Verbleibende Zeit:</b> {DaysLeft} Tage</p>

<p><b>Die Minimalanforderungen lauten:</b></p>
<ul>
<li>mind. {MinLength} Zeichen</li>
<li>Groß-/Kleinschreibung und mind. 1 Zahl</li>
<li>Das Kennwort muss alle {MaxAgeDays} Tage geändert werden</li>
<li>Die letzten {HistoryCount} Kennwörter können nicht wiederholt verwendet werden</li>
</ul>

<p>Bitte ändern Sie Ihr Kennwort rechtzeitig, um eine Sperrung Ihres Kontos zu vermeiden.</p>

<div style='background:#f3f2f1;padding:15px;border-left:4px solid #004174;margin-top:15px;margin-bottom:15px;'>
<b>Kennwort ändern:</b><br><br>
1. Mit einem Client verbinden<br>
2. STRG + ALT + ENDE drücken<br>
3. "Kennwort ändern" auswählen
</div>

<p>Bei Fragen oder Problemen wenden Sie sich bitte an das Supportteam.</p>

</td>
</tr>

<tr>
<td style='background:#f3f2f1;padding:10px;font-size:12px;color:#666666;text-align:center;'>
Automatisch generierte Nachricht
</td>
</tr>

</table>

</body>
</html>
""";
}
