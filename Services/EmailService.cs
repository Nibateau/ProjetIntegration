
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ProjetIntegration.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _env;

    public EmailService(IConfiguration configuration, IWebHostEnvironment env)
    {
        _configuration = configuration;
        _env = env;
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

        var username = _configuration["Brevo:Username"]
            ?? throw new InvalidOperationException(
                "Brevo:Username est manquant.");

        var password = _configuration["Brevo:Password"]
            ?? throw new InvalidOperationException(
                "Brevo:Password est manquant.");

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

        // IMPORTANT :
        // On utilise "html" pour que les boutons et liens
        // soient cliquables dans le courriel.
        var builder = new BodyBuilder();

        // Si le message contient "cid:logo", on joint le logo au courriel
        var cheminLogo = Path.Combine(_env.WebRootPath, "images", "Logo.png");
        if (message.Contains("cid:logo") && File.Exists(cheminLogo))
            {
                var logo = builder.LinkedResources.Add(cheminLogo);
                logo.ContentId = "logo";
            }

        builder.HtmlBody = message;
        email.Body = builder.ToMessageBody();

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


    // ============================================================
    // COURRIEL DE CONFIRMATION D'INSCRIPTION
    // ============================================================

    public async Task EnvoyerConfirmationInscription(
        string destinataire,
        string prenom,
        string nomActivite,
        string token)
    {
        // URL de désinscription
        string lienDesinscription =
            $"http://localhost:5184/desinscription/{token}";

        string sujet = "Confirmation de votre inscription";

        string message = $@"
<html>
<body style=""font-family: Arial, sans-serif;"">

    <h2>Inscription confirmée</h2>

    <p>
        Bonjour <strong>{prenom}</strong>,
    </p>

    <p>
        Votre inscription à l'activité
        <strong>{nomActivite}</strong>
        a bien été enregistrée.
    </p>

    <p>
        Si vous souhaitez vous désinscrire de cette activité,
        vous pouvez utiliser le bouton ci-dessous.
    </p>

    <p>
        <a href=""{lienDesinscription}""
           style=""
               display:inline-block;
               padding:12px 20px;
               background-color:#dc3545;
               color:white;
               text-decoration:none;
               border-radius:5px;
               font-weight:bold;
           "">
            Se désinscrire
        </a>
    </p>

    <p>
        Si le bouton ne fonctionne pas, vous pouvez également
        copier ce lien dans votre navigateur :
    </p>

    <p>
        <a href=""{lienDesinscription}"">
            {lienDesinscription}
        </a>
    </p>

</body>
</html>";

        await EnvoyerEmailAsync(
            destinataire,
            sujet,
            message);
    }


    // ============================================================
    // COURRIEL DE CONFIRMATION DE DÉSINSCRIPTION
    // ============================================================

    public async Task EnvoyerConfirmationDesinscription(
        string destinataire,
        string prenom,
        string nomActivite)
    {
        string sujet = "Confirmation de votre désinscription";

        string message = $@"
<html>
<body style=""font-family: Arial, sans-serif;"">

    <h2>Désinscription confirmée</h2>

    <p>
        Bonjour <strong>{prenom}</strong>,
    </p>

    <p>
        Nous vous confirmons que votre désinscription
        de l'activité
        <strong>{nomActivite}</strong>
        a bien été effectuée.
    </p>

    <p>
        Vous n'êtes maintenant plus inscrit à cette activité.
    </p>

    <p>
        Merci et au plaisir de vous revoir!
    </p>

</body>
</html>";

        await EnvoyerEmailAsync(
            destinataire,
            sujet,
            message);
    }
}

