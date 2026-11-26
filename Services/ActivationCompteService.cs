using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ProjetIntegration.Services;

public class ActivationCompteService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public ActivationCompteService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    // Crée le compte sans mot de passe et retourne le jeton à mettre dans le courriel
    public async Task<(string? Erreur, int Id, string? Jeton)> CreerCompteAsync(
        string courriel, string role, int? idOrganisation)
    {
        await using var db = await _factory.CreateDbContextAsync();
        if (await db.Utilisateurs.AnyAsync(u => u.Identifiant == courriel))
            return ("Ce courriel existe déjà.", 0, null);

        string jeton = Guid.NewGuid().ToString("N");
        var u = new Utilisateur
        {
            Identifiant = courriel,
            Role = role,
            ID_Organisation = idOrganisation,
            MotDePasseHash = "",
            Token = jeton   // garde le nom de propriété que tu as dans ton entité
        };
        db.Utilisateurs.Add(u);
        await db.SaveChangesAsync();

        return (null, u.Id, jeton);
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
        if (string.IsNullOrWhiteSpace(jeton)) return null;
        return await db.Utilisateurs.FirstOrDefaultAsync(u => u.Token == jeton);
    }

    public async Task<(string? Erreur, string? Jeton)> CreerJetonReinitialisationAsync(int userId)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var u = await db.Utilisateurs.FindAsync(userId);
        if (u == null) return ("Utilisateur introuvable.", null);

        string jeton = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        u.Token = jeton;
        await db.SaveChangesAsync();

        return (null, jeton);
    }
}