using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ProjetIntegration.Services;

public class ActivationCompteService
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    private readonly EmailService _email;
    private readonly IConfiguration _config;

    public ActivationCompteService(IDbContextFactory<AppDbContext> factory, EmailService email, IConfiguration config)
    {
        _factory = factory; _email = email; _config = config;
    }

    // Retourne null si succès, sinon un message d'erreur
    public async Task<string?> CreerCompteAsync(string courriel, string role, int? idOrganisation, string baseUrl)
    {
        await using var db = await _factory.CreateDbContextAsync();
        if (await db.Utilisateurs.AnyAsync(u => u.Identifiant == courriel))
            return "Ce courriel existe déjà.";

        var jeton = GenererJeton();
        var u = new Utilisateur
        {
            Identifiant = courriel,
            Role = role,
            ID_Organisation = idOrganisation,
            MotDePasseHash = "",
            Token = jeton
        };
        db.Utilisateurs.Add(u);
        await db.SaveChangesAsync();

        var lien = $"{baseUrl.TrimEnd('/')}/activate-account/{Uri.EscapeDataString(jeton)}";
        var html = $@"<p>Bonjour,</p>
            <p>Un compte a été créé pour vous. Cliquez ici pour choisir votre mot de passe et l'activer :</p>
            <p><a href=""{System.Net.WebUtility.HtmlEncode(lien)}"">Activer mon compte</a></p>";
        await _email.EnvoyerEmailAsync(courriel, "Activation de votre compte", html);
        return null;
    }

    public async Task<bool> JetonValideAsync(string jeton)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await ChargerSiValideAsync(db, jeton) != null;
    }

    public async Task<bool> DefinirMotDePasseAsync(string jeton, string motDePasse)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var u = await ChargerSiValideAsync(db, jeton);
        if (u == null) return false;

        u.MotDePasseHash = new PasswordHasher<Utilisateur>().HashPassword(u, motDePasse);
        u.Token = null;
        await db.SaveChangesAsync();
        return true;
    }

    private async Task<Utilisateur?> ChargerSiValideAsync(AppDbContext db, string jeton)
    {
        return await db.Utilisateurs.FirstOrDefaultAsync(u =>
            u.Token == jeton && u.MotDePasseHash == "");
    }

    private static string GenererJeton() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
               .Replace("+", "-").Replace("/", "_").TrimEnd('=');

    private static string Hacher(string v) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(v)));
}