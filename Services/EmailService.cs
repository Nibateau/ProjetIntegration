using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ProjetIntegration.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task EnvoyerEmailAsync(
        string destinataire,
        string sujet,
        string message)
    {
        var smtpServer = _configuration["Brevo:SmtpServer"]
            ?? throw new InvalidOperationException(
                "Brevo:SmtpServer est manquant.");

        var portString = _configuration["Brevo:Port"]
            ?? throw new InvalidOperationException(
                "Brevo:Port est manquant.");

        if (!int.TryParse(portString, out var port))
        {
            throw new InvalidOperationException(
                "Brevo:Port est invalide.");
        }

        // Identifiant SMTP Brevo
        var username = _configuration["Brevo:Username"]
            ?? throw new InvalidOperationException(
                "Brevo:Username est manquant.");

        // Clé SMTP Brevo
        var password = _configuration["Brevo:Password"]
            ?? throw new InvalidOperationException(
                "Brevo:Password est manquant.");

        // Expéditeur validé dans Brevo
        var fromEmail = _configuration["Brevo:FromEmail"]
            ?? throw new InvalidOperationException(
                "Brevo:FromEmail est manquant.");

        var fromName = _configuration["Brevo:FromName"]
            ?? "Mon site";

        var email = new MimeMessage();

        email.From.Add(
            new MailboxAddress(
                fromName,
                fromEmail));

        email.To.Add(
            MailboxAddress.Parse(destinataire));

        email.Subject = sujet;

        email.Body = new TextPart("plain")
        {
            Text = message
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            smtpServer,
            port,
            SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            username,
            password);

        await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }
}