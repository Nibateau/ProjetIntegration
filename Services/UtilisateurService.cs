using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace ProjetIntegration.Services;

public class UtilisateurService
{
    private readonly AppDbContext _dbcontext;
    private readonly AuthenticationStateProvider _authProvider;

    public UtilisateurService(AppDbContext dbContext, AuthenticationStateProvider authProvider)
    {
        _dbcontext = dbContext;
        _authProvider = authProvider;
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
        newUser = CreatePasswordHash(newUser, newUser.MotDePasseHash);

        newUser.ID_Organisation = organizationId;
        newUser.Role = "Organisateur";

        _dbcontext.Utilisateurs.Add(newUser);
        await _dbcontext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _dbcontext.Utilisateurs.FindAsync(id);
        if (user != null)
        {
            _dbcontext.Utilisateurs.Remove(user);
            await _dbcontext.SaveChangesAsync();
        }
    }

    private Utilisateur CreatePasswordHash(Utilisateur user, string plainPwd)
    {
        var passwordHasher = new PasswordHasher<Utilisateur>();
        string hash = passwordHasher.HashPassword(user, plainPwd);
        user.MotDePasseHash = hash;

        return user;
    }

    private Utilisateur? VerifyPassword(Utilisateur user, string plainPwd)
    {
        var passwordHasher = new PasswordHasher<Utilisateur>();
        PasswordVerificationResult pwdVerRes = passwordHasher.VerifyHashedPassword(user, user.MotDePasseHash, plainPwd);

        if (pwdVerRes == PasswordVerificationResult.SuccessRehashNeeded)
        {
            return CreatePasswordHash(user, plainPwd);
        }
        else if (pwdVerRes == PasswordVerificationResult.Success)
        {
            return user;
        }

        return null;
    }

    public async Task<Utilisateur?> GetUtilisateurConnecteAsync()
    {
        var state = await _authProvider.GetAuthenticationStateAsync();
        string? userId = state.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
            return null;
        Utilisateur? utilisateur = await _dbcontext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);
        return utilisateur;
    }
}

