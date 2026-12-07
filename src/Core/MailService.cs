using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ADPasswordReminder.Core;

public static class MailService
{
    /// <param name="userMail">true = mail to a user (with BCC/Reply-To/logo), false = internal mail (summary).</param>
    public static MimeMessage Build(AppConfig cfg, string to, string? cc, string subject, string html, bool userMail = true)
    {
        var m = new MimeMessage();
        m.From.Add(new MailboxAddress(cfg.Smtp.FromName ?? "", cfg.Smtp.From));
        m.To.AddRange(ParseList(to));
        if (!string.IsNullOrWhiteSpace(cc)) m.Cc.AddRange(ParseList(cc));
        if (userMail)
        {
            if (!string.IsNullOrWhiteSpace(cfg.Smtp.Bcc)) m.Bcc.AddRange(ParseList(cfg.Smtp.Bcc));
            if (!string.IsNullOrWhiteSpace(cfg.Smtp.ReplyTo)) m.ReplyTo.AddRange(ParseList(cfg.Smtp.ReplyTo));
        }
        m.Subject = subject;

        var body = new BodyBuilder
        {
            HtmlBody = html,
            TextBody = TemplateEngine.HtmlToText(html)
        };
        if (userMail && html.Contains("cid:logo") && File.Exists(cfg.Template.LogoPath))
        {
            var img = body.LinkedResources.Add(cfg.Template.LogoPath);
            img.ContentId = "logo";
        }
        m.Body = body.ToMessageBody();
        return m;
    }

    public static async Task SendAsync(SmtpSettings s, MimeMessage message, CancellationToken ct = default)
    {
        using var client = new SmtpClient();
        if (s.AcceptInvalidCertificate)
            client.ServerCertificateValidationCallback = (_, _, _, _) => true;
        client.Timeout = 30000;

        var options = s.Security switch
        {
            SmtpSecurity.None => SecureSocketOptions.None,
            SmtpSecurity.StartTls => SecureSocketOptions.StartTls,
            _ => SecureSocketOptions.SslOnConnect
        };

        await client.ConnectAsync(s.Server, s.Port, options, ct);
        if (s.UseAuth && !string.IsNullOrEmpty(s.User))
            await client.AuthenticateAsync(s.User, SecretProtector.Unprotect(s.PasswordProtected), ct);
        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
    }

    static IEnumerable<MailboxAddress> ParseList(string list) =>
        InternetAddressList.Parse(list.Replace(';', ',')).Mailboxes;
}
