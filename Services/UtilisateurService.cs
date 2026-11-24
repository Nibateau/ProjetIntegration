using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration;

namespace ProjetIntegration.Services;

public class UtilisateurService
{
    private readonly AppDbContext _dbcontext;
    private readonly LogService _logService;

    public UtilisateurService(AppDbContext dbContext, LogService logService)
    {
        _dbcontext = dbContext;
        _logService = logService;
    }

    public async Task<Utilisateur?> Authenticate(string identifiant, string password)
    {
        Utilisateur? utilisateur = await _dbcontext.Utilisateurs.FirstOrDefaultAsync(u => u.Identifiant == identifiant);

        if (utilisateur != null)
        {
            if (string.IsNullOrEmpty(utilisateur.MotDePasseHash)) return null;
            return VerifyPassword(utilisateur, password);
        }

        return null;
    }

    public async Task<Utilisateur?> GetUtilisateurByIdentifiantAsync(string identifiant)
    {
        return await _dbcontext.Utilisateurs
            .FirstOrDefaultAsync(u => u.Identifiant == identifiant);
    }

    public async Task<Utilisateur?> GetUtilisateurById(int id)
    {
        return await _dbcontext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<Utilisateur>> GetUnassignedUsersAsync()
    {
        return await _dbcontext.Utilisateurs
            .Where(u => u.ID_Organisation == null)
            .ToListAsync();
    }


    public async Task CreateUserForOrganizationAsync(Utilisateur newUser, int organizationId)
    {
        newUser = await CreatePasswordHash(newUser, newUser.MotDePasseHash);

        newUser.ID_Organisation = organizationId;
        newUser.Role = "Organisateur";

        _dbcontext.Utilisateurs.Add(newUser);
        await _logService.Add(new Log(TypeLog.Création, $"L'utilisateur {newUser.Identifiant} a été créé pour l'organisation #{organizationId}"));
        await _dbcontext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _dbcontext.Utilisateurs.FindAsync(id);
        if (user != null)
        {
            _dbcontext.Utilisateurs.Remove(user);
            await _logService.Add(new Log(TypeLog.Suppression, $"L'utilisateur {user.Identifiant} a été supprimé"));
            await _dbcontext.SaveChangesAsync();
        }
    }

    public async Task ModifyPassword(string identifiant, string newPwd)
    {
        Utilisateur? utilisateur = await _dbcontext.Utilisateurs.FirstOrDefaultAsync(u => u.Identifiant == identifiant);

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