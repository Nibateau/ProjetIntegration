using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Services;

public class CategorieService
{
    private AppDbContext _dbContext;
    private readonly UtilisateurService _utilisateurService;

    public CategorieService (AppDbContext dbContext, UtilisateurService utilisateurService)
    {
        _dbContext = dbContext;
        _utilisateurService = utilisateurService;

    }

    public async Task<List<Categorie>> GetAllCategoriesAsync()
    {
        return await _dbContext.Categories
                    .AsNoTracking()
                    .OrderBy(c => c.Nom)
                    .ToListAsync();
    }
    
    public async Task Add (Categorie c)
    {
        Utilisateur? utilisateur = await _utilisateurService.GetUtilisateurConnecteAsync();
        if (utilisateur is null)
        {
            throw new InvalidOperationException("Utilisateur non connecté");

        }
            
        bool isAdmin = utilisateur?.Role == "Administrateur";
        if (!isAdmin)
        {
            if(utilisateur.ID_Organisation is null)
            {
                throw new InvalidOperationException("Pas le droit");
            }
        }

        c.Nom = c.Nom.Trim();
        await CheckDuplicateAsync(c);

        _dbContext.Categories.Add(c);
        
        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            _dbContext.Entry(c).State = EntityState.Detached;
            throw new InvalidOperationException($"La catégorie « {c.Nom} » existe déjà");
        }
    }

    public async Task Update(Categorie c)
    {
        Utilisateur? utilisateur = await _utilisateurService.GetUtilisateurConnecteAsync();
        if (utilisateur is null)
            throw new InvalidOperationException("Utilisateur non connecté");
        bool isAdmin = utilisateur?.Role == "Administrateur";
        if (!isAdmin && utilisateur.ID_Organisation is null)
            throw new InvalidOperationException("Pas le droit");
        
        c.Nom = c.Nom.Trim();
        await CheckDuplicateAsync(c);

        Categorie? existing = await _dbContext.Categories.FindAsync(c.Id);
        if (existing is null)
            throw new InvalidOperationException("Catégorie introuvable");

        existing.Nom = c.Nom;
        //_dbContext.Categories.Update(c);
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete (int id)
    {
        Utilisateur? utilisateur = await _utilisateurService.GetUtilisateurConnecteAsync();
        if (utilisateur is null)
            throw new InvalidOperationException("Utilisateur non connecté");
        bool isAdmin = utilisateur?.Role == "Administrateur";
        if (!isAdmin)
        {
            if(utilisateur.ID_Organisation is null)
            {
                throw new InvalidOperationException("Pas le droit");
            }
        }
        Categorie? c = await _dbContext.Categories.FindAsync(id);
        if (c != null)
        {
            _dbContext.Categories.Remove(c);
            await _dbContext.SaveChangesAsync();
        }
    }
    private async Task CheckDuplicateAsync(Categorie c){
        string name = c.Nom.Trim();
        bool exists = await _dbContext.Categories
            .AnyAsync(x => x.Nom.ToLower() == name.ToLower() && x.Id != c.Id);

         if (exists)
        throw new InvalidOperationException($"La catégorie « {name} » existe déjà");
    }

    public async Task<List<Activite>> GetRecommandationsAsync(int activiteId, int nombre = 3)
    {
        //  Les Id des catégories de l'activité affichée
        List<int> categorieIds = await _dbContext.Activites
            .AsNoTracking()
            .Where(a => a.Id == activiteId)
            .SelectMany(a => a.ActiviteCategories)
            .Select(ac => ac.Categorie.Id)
            .ToListAsync();

        // Les autres activités qui partagent au moins une de ces catégories
        return await _dbContext.Activites
            .AsNoTracking()
            .Where(a => a.Id != activiteId)
            .Where(a => a.Statut == StatutActivité.Ouverte || a.Statut == StatutActivité.Pleine)
            .Where(a => a.ActiviteCategories
                .Any(ac => categorieIds.Contains(ac.Categorie.Id)))
            .OrderBy(a => a.DateHeure)
            .Take(nombre)
            .ToListAsync();
    }

    

    public async Task<Categorie?> GetCategorieByActiviteAsync(int activiteId)
    {
        return await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.ActiviteCategories.Any(ac => ac.ID_Activite == activiteId));
    }

    public async Task<Organization?> GetOrganizationByIdAsync(int? organisationId)
    {
        if (organisationId is null)
            return null;

        return await _dbContext.Organizations
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == organisationId);
    }
}
