
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ProjetIntegration.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _env;
    private readonly LogService _logService;

    public EmailService(IConfiguration configuration, IWebHostEnvironment env, LogService logService)
    {
        _configuration = configuration;
        _env = env;
        _logService = logService;
    }

    public async Task EnvoyerEmailAsync(
        string destinataire,
        string sujet,
        string message)
    {
        var smtpServer = _configuration["Brevo:SmtpServer"]
            ?? throw new InvalidOperationException("Brevo:SmtpServer est manquant.");

        var portString = _configuration["Brevo:Port"]
            ?? throw new InvalidOperationException("Brevo:Port est manquant.");

        if (!int.TryParse(portString, out var port))
        {
            throw new InvalidOperationException("Brevo:Port est invalide.");
        }

        var username = _configuration["Brevo:Username"]
            ?? throw new InvalidOperationException("Brevo:Username est manquant.");

        var password = _configuration["Brevo:Password"]
            ?? throw new InvalidOperationException("Brevo:Password est manquant.");

        var fromEmail = _configuration["Brevo:FromEmail"]
            ?? throw new InvalidOperationException("Brevo:FromEmail est manquant.");

        var fromName = _configuration["Brevo:FromName"] ?? "Mon site";

        var email = new MimeMessage();

        email.From.Add(new MailboxAddress(fromName, fromEmail));
        email.To.Add(MailboxAddress.Parse(destinataire));
        email.Subject = sujet;

        var builder = new BodyBuilder();

        var cheminLogo = Path.Combine(_env.WebRootPath, "images", "Logo.png");

        if (message.Contains("cid:logo") && File.Exists(cheminLogo))
        {
            var logo = builder.LinkedResources.Add(cheminLogo);
            logo.ContentId = "logo";
        }

        builder.HtmlBody = message;
        email.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(username, password);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);

        await _logService.Add(new Log(TypeLog.Courriel, $"Courriel envoyé à \"{destinataire}\""));
    }
}
