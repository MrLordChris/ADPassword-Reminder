using System.Net;
using System.Text.RegularExpressions;

namespace ADPasswordReminder.Core;

public static class TemplateEngine
{
    /// <summary>Placeholder name (without braces) → resource key of its description.</summary>
    public static readonly string[] PlaceholderNames =
    {
        "DisplayName", "FirstName", "LastName", "Username", "Email",
        "ExpiryDate", "ExpiryTime", "DaysLeft", "TimeLeft",
        "MinLength", "MaxAgeDays", "HistoryCount",
        "SenderAddress", "ReplyToAddress", "Organization", "Logo"
    };

    public static string Render(string template, IDictionary<string, string> values, bool html, ISet<string>? rawKeys = null)
    {
        return Regex.Replace(template, @"\{(\w+)\}", m =>
        {
            var key = m.Groups[1].Value;
            if (!values.TryGetValue(key, out var val)) return m.Value;
            var raw = rawKeys != null && rawKeys.Contains(key);
            return html && !raw ? WebUtility.HtmlEncode(val) : val;
        });
    }

    /// <summary>Simple plain-text alternative for mail clients without HTML.</summary>
    public static string HtmlToText(string html)
    {
        var t = Regex.Replace(html, @"<(style|script)[^>]*>.*?</\1>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"<li[^>]*>", "• ", RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"<br\s*/?>|</(p|div|tr|h\d|li|ul)>", "\n", RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"</t[dh]>", " ", RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"<[^>]+>", "");
        t = WebUtility.HtmlDecode(t).Replace("\r", "");
        t = Regex.Replace(t, @"^[ \t]+", "", RegexOptions.Multiline);
        t = Regex.Replace(t, @"[ \t]+$", "", RegexOptions.Multiline);
        t = Regex.Replace(t, @"\n{3,}", "\n\n");
        return t.Trim();
    }
}
