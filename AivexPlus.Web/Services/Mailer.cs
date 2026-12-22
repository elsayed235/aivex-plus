using AivexPlus.Web.Data;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.DataProtection;
using MimeKit;

namespace AivexPlus.Web.Services;

public sealed class Mailer(SiteContentStore store, IDataProtectionProvider protection, ILogger<Mailer> log)
{
    readonly IDataProtector _protector = protection.CreateProtector("smtp-password");

    public string Protect(string secret) => _protector.Protect(secret);

    /// <summary>Alerts the company about a new request. The request is already saved, so a mail failure is only logged.</summary>
    public async Task NotifyAsync(QuoteRequest q)
    {
        var c = await store.GetAsync();
        if (!c.On("mail.on")) return;
        try
        {
            await SendAsync(c, $"New quote request: {q.Goods}",
                $"""
                Service: {q.Service}
                Goods: {q.Goods}
                From: {q.From}
                To: {q.To}
                Name: {q.Name}
                Email: {q.Email}

                {q.Details}
                """, replyTo: q.Email);
        }
        catch (Exception e) { log.LogError(e, "Could not email quote request {Id}", q.Id); }
    }

    public async Task SendTestAsync() =>
        await SendAsync(await store.GetAsync(), "Test from the Aivex Plus dashboard", "Email alerts are working.", null);

    async Task SendAsync(SiteContent c, string subject, string body, string? replyTo)
    {
        var from = c.S("mail.from") is { Length: > 0 } f ? f : c.S("mail.user");
        var message = new MimeMessage { Subject = subject.ReplaceLineEndings(" "), Body = new TextPart("plain") { Text = body } };
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(c.S("mail.to")));
        if (replyTo is not null && MailboxAddress.TryParse(replyTo, out var reply)) message.ReplyTo.Add(reply);

        using var smtp = new SmtpClient { Timeout = 15000 };
        await smtp.ConnectAsync(c.S("mail.host"), (int)c.Num("mail.port"), SecureSocketOptions.Auto);
        if (c.S("mail.user") is { Length: > 0 } user)
            await smtp.AuthenticateAsync(user, c.S("mail.password") is { Length: > 0 } p ? _protector.Unprotect(p) : "");
        await smtp.SendAsync(new SendRequest(message));
        await smtp.DisconnectAsync(true);
    }
}
