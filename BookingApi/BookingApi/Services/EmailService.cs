using System.Net;
using System.Net.Mail;

namespace BookingApi.Services;
public class EmailService
{
    private readonly IConfiguration _cfg;
    public EmailService(IConfiguration cfg) => _cfg = cfg;

    public async Task SendAsync(string to, string subject, string html)
    {
        var host = _cfg["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host)) return; // no configured
        var port = int.Parse(_cfg["Smtp:Port"] ?? "587");
        var user = _cfg["Smtp:User"];
        var pass = _cfg["Smtp:Pass"];
        var from = _cfg["Smtp:From"] ?? user;

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(user, pass),
            EnableSsl = true
        };
        using var msg = new MailMessage(from, to, subject, html) { IsBodyHtml = true };
        await client.SendMailAsync(msg);
    }
}
