using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProjetIntegration.Components.Email;
using ProjetIntegration.Services;

public class ExpirationOffreListeAttenteService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;

    // Intervalle entre deux vérifications d'expiration.
    private static readonly TimeSpan IntervalleVerification = TimeSpan.FromMinutes(5);

    // Durée pendant laquelle une offre reste valide (ex. 24 heures).
    private static readonly TimeSpan DelaiOffre = TimeSpan.FromHours(24);

    public ExpirationOffreListeAttenteService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(IntervalleVerification);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await VerifierEtExpirerAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'expiration des offres : {ex}");
            }
        }
    }

    private async Task VerifierEtExpirerAsync(CancellationToken stoppingToken)
    {
        using IServiceScope scope = _scopeFactory.CreateScope();
        var inscriptionService = scope.ServiceProvider.GetRequiredService<InscriptionService>();
        var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();

        string baseUrl = _configuration["App:BaseUrl"] ?? "https://localhost:5001/";
        var emailAttente = new EmailAttente();

        await inscriptionService.TraiterOffresExpireesAsync(
            DelaiOffre,
            async (promue, token) =>
            {
                if (stoppingToken.IsCancellationRequested ||
                    promue.Citoyen == null ||
                    promue.Activite == null)
                {
                    return;
                }

                string lienConfirmation = new Uri(
                    new Uri(baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/"),
                    $"confirmation/{Uri.EscapeDataString(token)}"
                ).AbsoluteUri;

                string message = emailAttente.GenerateWaitlistSpotEmail(
                    promue.Citoyen.Prenom,
                    promue.Activite.Titre,
                    promue.Activite.Lieu,
                    promue.Activite.DateHeure.ToString("dd MMMM yyyy 'à' HH'h'"),
                    lienConfirmation
                );

                await emailService.EnvoyerEmailAsync(
                    promue.Citoyen.Courriel,
                    "Une place s'est libérée sur votre liste d'attente",
                    message
                );
            }
        );
    }
}