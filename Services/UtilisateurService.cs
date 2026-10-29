using Microsoft.EntityFrameworkCore;
using ProjetIntegration;
namespace ProjetIntegration.Services;
public class UtilisateurService
{
    private AppDbContext _dbcontext;

    public UtilisateurService (AppDbContext dbContext)
    {
        _dbcontext = dbContext;
    }

    public async Task<Utilisateur?> Authenticate(string identifiant, string password)
    {
        Utilisateur? utiliateur = await _dbcontext.Utilisateurs.FirstOrDefaultAsync(u=> 
            u.Identifiant == identifiant && u.MotDePasseHash == password
        );
    
        return utiliateur;
    }

    public async Task<Utilisateur?> GetUtilisateurByIdentifiantAsync(string identifiant)
    {
        return await _dbcontext.Utilisateurs
            .FirstOrDefaultAsync(u => u.Identifiant == identifiant);
    }

    public async Task<Utilisateur?> GetUtilisateurById (int id)
    {
        return await _dbcontext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);
    }
}