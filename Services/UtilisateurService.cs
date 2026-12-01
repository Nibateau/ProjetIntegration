using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace ProjetIntegration.Services;

public class UtilisateurService
{
    private readonly AppDbContext _dbContext;
    private readonly LogService _logService;
    private readonly AuthenticationStateProvider _authProvider;

    public UtilisateurService(AppDbContext dbContext, LogService logService, AuthenticationStateProvider authProvider)
    {
        _dbContext = dbContext;
        _logService = logService;
        _authProvider = authProvider;
    }

    public async Task<Utilisateur?> Authenticate(string identifiant, string password)
    {
        Utilisateur? utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Identifiant == identifiant);

        if (utilisateur != null)
        {
            if (string.IsNullOrEmpty(utilisateur.MotDePasseHash)) return null;
            return await VerifyPassword(utilisateur, password);
        }

        return null;
    }

    public async Task<Utilisateur?> GetUtilisateurConnecteAsync()
    {
        var state = await _authProvider.GetAuthenticationStateAsync();
        string? userId = state.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
            return null;
        Utilisateur? utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);
        return utilisateur;
    }

    public async Task<Utilisateur?> GetUtilisateurByIdentifiantAsync(string identifiant)
    {
        return await _dbContext.Utilisateurs
            .FirstOrDefaultAsync(u => u.Identifiant == identifiant);
    }

    public async Task<Utilisateur?> GetUtilisateurById(int id)
    {
        return await _dbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<Utilisateur>> GetUnassignedUsersAsync()
    {
        return await _dbContext.Utilisateurs
            .Where(u => u.ID_Organisation == null)
            .ToListAsync();
    }


    public async Task CreateUserForOrganizationAsync(Utilisateur newUser, int organizationId)
    {
        newUser = await CreatePasswordHash(newUser, newUser.MotDePasseHash);

        newUser.ID_Organisation = organizationId;
        newUser.Role = "Organisateur";

        _dbContext.Utilisateurs.Add(newUser);
        await _logService.Add(new Log(TypeLog.Création, $"L'utilisateur {newUser.Identifiant} a été créé pour l'organisation #{organizationId}"));
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _dbContext.Utilisateurs.FindAsync(id);
        if (user != null)
        {
            _dbContext.Utilisateurs.Remove(user);
            await _logService.Add(new Log(TypeLog.Suppression, $"L'utilisateur {user.Identifiant} a été supprimé"));
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task ModifyPassword(string identifiant, string newPwd)
    {
        Utilisateur? utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Identifiant == identifiant);

        if (utilisateur != null)
        {
            await CreatePasswordHash(utilisateur, newPwd);
        }
    }

    private async Task<Utilisateur> CreatePasswordHash(Utilisateur user, string plainPwd)
    {
        var passwordHasher = new PasswordHasher<Utilisateur>();
        string hash = passwordHasher.HashPassword(user, plainPwd);
        user.MotDePasseHash = hash;

        await _logService.Add(new Log(TypeLog.MotDePasse, $"Le mot de passe de {user.Identifiant} a été modifié"));
        return user;
    }

    private async Task<Utilisateur?> VerifyPassword(Utilisateur user, string plainPwd)
    {
        var passwordHasher = new PasswordHasher<Utilisateur>();
        PasswordVerificationResult pwdVerRes = passwordHasher.VerifyHashedPassword(user, user.MotDePasseHash, plainPwd);

        if (pwdVerRes == PasswordVerificationResult.SuccessRehashNeeded)
        {
            await _logService.Add(new Log(TypeLog.Connexion, $"{user.Identifiant} s'est connecté"));
            return await CreatePasswordHash(user, plainPwd);
        }
        else if (pwdVerRes == PasswordVerificationResult.Success)
        {
            await _logService.Add(new Log(TypeLog.Connexion, $"{user.Identifiant} s'est connecté"));
            return user;
        }

        await _logService.Add(new Log(TypeLog.Connexion, $"{user.Identifiant} a essayé de se connecté"));
        return null;
    }
}

