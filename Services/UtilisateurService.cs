using Microsoft.EntityFrameworkCore;
using ProjetIntegration;

namespace ProjetIntegration.Services;

public class UtilisateurService
{
    private readonly AppDbContext _dbcontext;

    public UtilisateurService(AppDbContext dbContext)
    {
        _dbcontext = dbContext;
    }

    public async Task<Utilisateur?> Authenticate(string identifiant, string password)
    {
        Utilisateur? utilisateur = await _dbcontext.Utilisateurs.FirstOrDefaultAsync(u => 
            u.Identifiant == identifiant && u.MotDePasseHash == password
        );
    
        return utilisateur;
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

    public async Task AssignUserToOrganizationAsync(int userId, int? organizationId)
    {
        var utilisateur = await _dbcontext.Utilisateurs.FindAsync(userId);
        if (utilisateur != null)
        {
            utilisateur.ID_Organisation = organizationId;
            _dbcontext.Utilisateurs.Update(utilisateur);
            await _dbcontext.SaveChangesAsync();
        }
    }

    public async Task CreateUserForOrganizationAsync(Utilisateur newUser, int organizationId)
    {
        newUser.ID_Organisation = organizationId;
        _dbcontext.Utilisateurs.Add(newUser);
        await _dbcontext.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int userId)
    {
        var user = await _dbcontext.Utilisateurs.FindAsync(userId);
        if (user != null)
        {
            _dbcontext.Utilisateurs.Remove(user);
            await _dbcontext.SaveChangesAsync();
        }
    }
}