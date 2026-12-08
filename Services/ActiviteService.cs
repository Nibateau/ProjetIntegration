using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using ProjetIntegration.Enums;
using Org.BouncyCastle.Crypto.Engines;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using ProjetIntegration.Entities;
using ProjetIntegration.Services;

public class ActiviteService
{
    private readonly AppDbContext _dbContext;
    private readonly EventNotifierService _notifierService;
    private readonly IWebHostEnvironment _environment;
    private readonly AuthenticationStateProvider _authProvider;
    private readonly LogService _logService;
    private readonly UtilisateurService _utilisateurService;

    public ActiviteService(AppDbContext dbContext, EventNotifierService notifierService, IWebHostEnvironment environment, AuthenticationStateProvider authProvider, LogService logService, UtilisateurService utilisateurService)
    {
        _dbContext = dbContext;
        _notifierService = notifierService;
        _environment = environment;
        _authProvider = authProvider;
        _logService = logService;
        _utilisateurService = utilisateurService;
    }


    // Read all
    public async Task<List<Activite>> GetAll()
    {
        Utilisateur? utilisateur = await _utilisateurService.GetUtilisateurConnecteAsync();
        bool isAdmin = utilisateur?.Role == "Administrateur";
        int organisationId = utilisateur?.ID_Organisation ?? 0;
        List<Activite>? activiteList;
        if (isAdmin)
        {
            activiteList = await _dbContext.Activites
                .Include(a => a.Inscriptions)
                .Include(a => a.ActiviteCategories)
                    .ThenInclude(ac => ac.Categorie)
                .ToListAsync();
        }
        else
        {
            activiteList = await _dbContext.Activites
                .Where(a => a.ID_Organisation == organisationId)
                    .Include(a => a.Inscriptions)
                    .Include(a => a.ActiviteCategories)
                        .ThenInclude(ac => ac.Categorie)
                    .ToListAsync();
        }
        if (activiteList is null) throw new InvalidOperationException("ACTIVITY NOT FOUND");

        return activiteList;
    }

    public async Task<List<Activite>> GetAllPublic()
    {
        List<Activite> activiteList = await _dbContext.Activites
            .Where(a => a.Statut == StatutActivité.Ouverte || a.Statut == StatutActivité.Pleine)
            .Include(a => a.Inscriptions)
            .Include(a => a.ActiviteCategories)
            .ThenInclude(ac => ac.Categorie)
            .ToListAsync();

        if (activiteList is null || !activiteList.Any()) 
            throw new InvalidOperationException("Aucune activité pour l'instant");

        /*
        foreach (Activite a in activiteList)
        {
            a.Inscriptions = await _dbContext.Inscriptions
                .AsNoTracking()
                .Where(i => i.ID_Activite == a.Id)
                .ToListAsync();
        }*/

        
        return activiteList;
    }


    // Read one 
    public async Task<Activite?> GetByID(int id)
    {
        Activite? activite = await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == id);
        if (activite is null) throw new InvalidOperationException("ACTIVITY NOT FOUND");

        activite.Inscriptions = await _dbContext.Inscriptions.AsNoTracking().Where(i => i.ID_Activite == id).ToListAsync();
        activite.ActiviteCategories = await _dbContext.Set<ActiviteCategorie>().AsNoTracking().Where(ac => ac.ID_Activite == id).ToListAsync();
        return activite;
    }

    public async Task<int> CountCapacity(int id)
    {
        Activite? activiteSelected = await _dbContext.Activites
            .FirstOrDefaultAsync(activite => activite.Id == id);

        if (activiteSelected is null)
            return 0;

        bool aListeAttenteOuOffre = await _dbContext.Inscriptions.AnyAsync(i =>
            i.ID_Activite == id &&
            (i.Statut == StatutInscription.ListeAttente ||
            i.Statut == StatutInscription.OffreListeAttente));

        if (aListeAttenteOuOffre)
            return 0;

        int placesPrises = await _dbContext.Inscriptions.CountAsync(i =>
            i.ID_Activite == id &&
            (i.Statut == StatutInscription.EnAttente ||
            i.Statut == StatutInscription.Confirmée ||
            i.Statut == StatutInscription.OffreListeAttente));

        return Math.Max(0, activiteSelected.CapaciteMax - placesPrises);
    }

    // Create
    public async Task Add(Activite a)
    {
        Utilisateur? utilisateur = await _utilisateurService.GetUtilisateurConnecteAsync();
        if(utilisateur is null){
            throw new UnauthorizedAccessException("Utilisateur non connecté");
        }

        bool isAdmin = utilisateur?.Role == "Administrateur";
        if (!isAdmin)
        {
            if (utilisateur.ID_Organisation is null)
            {
                await _logService.Add(new Log(utilisateur, TypeLog.Permission, "Tentative création d'une activité sans les droits"));
                throw new InvalidOperationException("Pas le droit");
            }
            a.ID_Organisation = utilisateur.ID_Organisation;
        }

        _dbContext.Activites.Add(a);
        await _logService.Add(new Log(utilisateur, TypeLog.Création, $"{utilisateur.Identifiant} a créé l'activité {a.Titre}"));
        await _dbContext.SaveChangesAsync();
    }

    // Update
    public async Task Update(Activite a)
    {
        Utilisateur? utilisateur = await _utilisateurService.GetUtilisateurConnecteAsync();
        if(utilisateur is null){
            throw new UnauthorizedAccessException("Utilisateur non connecté");
        }

        bool isAdmin = utilisateur?.Role == "Administrateur";
        if (!isAdmin)
        {
            int organisationId = utilisateur.ID_Organisation ?? 0;

            bool isHis = await _dbContext.Activites.AnyAsync(x => x.Id == a.Id && x.ID_Organisation == organisationId);
            if (!isHis)
            {
                await _logService.Add(new Log(utilisateur, TypeLog.Permission, "Tentative modification d'une activité sans les droits"));
                throw new InvalidOperationException("Pas le droit");
            }

            a.ID_Organisation = organisationId;
        }

        _dbContext.Activites.Update(a);
        await _logService.Add(new Log(utilisateur, TypeLog.Modification, $"{utilisateur.Identifiant} a modifié l'activité {a.Titre}"));
        await _dbContext.SaveChangesAsync();
    }

    // Delete (cleans up wwwroot image)
    public async Task Delete(int id)
    {
        Utilisateur? utilisateur = await _utilisateurService.GetUtilisateurConnecteAsync();
        if(utilisateur is null){
            throw new UnauthorizedAccessException("Utilisateur non connecté");
        }

        bool isAdmin = utilisateur.Role == "Administrateur";
        var activite = await _dbContext.Activites.FindAsync(id);
        
        if (activite is null) return;
        if(!isAdmin)
        {
            int organisationId = utilisateur.ID_Organisation ?? 0;
            if (activite.ID_Organisation != organisationId)
            {
                await _logService.Add(new Log(utilisateur, TypeLog.Permission, "Tentative suppression d'une activité sans les droits"));
                throw new UnauthorizedAccessException("Pas le droit");
            }
        }
        // Remove image from wwwroot before removing entity
        await DeleteImageFile(activite.ImageRef);
        

        _dbContext.Activites.Remove(activite);
        await _logService.Add(new Log(utilisateur, TypeLog.Suppression, $"{utilisateur.Identifiant} a supprimé l'activité {activite.Titre}"));
        await _dbContext.SaveChangesAsync();
    }


    public async Task SubscribeAsync(int ID_Activite, int ID_Citoyen, string token)
    {
        Activite? activite = await _dbContext.Activites.FindAsync(ID_Activite);
        if (activite is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");
        

        int numInscriptions = await _dbContext.Inscriptions.CountAsync(i => i.ID_Activite == ID_Activite && i.Statut != StatutInscription.Annulée);

        if (numInscriptions >= activite.CapaciteMax)
        {
            await _logService.Add(new Log(TypeLog.Inscription, $"Citoyen #{ID_Citoyen} a essayer de s'inscrire à l'activité {activite.Titre} qui est complète"));
            throw new InvalidOperationException("LIMIT REACHED");
        }
        else if (numInscriptions + 1 == activite.CapaciteMax && activite.Statut == StatutActivité.Ouverte)
        {
            activite.Statut = StatutActivité.Pleine;
            _dbContext.Inscriptions.Add(new Inscription(ID_Activite, ID_Citoyen, DateTime.Now, token, StatutInscription.EnAttente));
            await _logService.Add(new Log(TypeLog.Inscription, $"Citoyen #{ID_Citoyen} s'est inscrit à l'activité {activite.Titre} qui est maintenant complète"));
            await _dbContext.SaveChangesAsync();

            await _notifierService.ActiviteStatutChange(ID_Activite);
        }
        else
        {
            _dbContext.Inscriptions.Add(new Inscription(ID_Activite, ID_Citoyen, DateTime.Now, token, StatutInscription.EnAttente));
            await _logService.Add(new Log(TypeLog.Inscription, $"Citoyen #{ID_Citoyen} s'est inscrit à l'activité {activite.Titre}"));
            await _dbContext.SaveChangesAsync();

            await _notifierService.ActiviteStatutChange(ID_Activite);
        }
    }


    public async Task SignalRTest_Increment(int ID_Activite)
    {
        Activite? activite = await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == ID_Activite);
        if (activite is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");

        StatutActivité s = activite.Statut; // remove

        if (activite.Statut == StatutActivité.Terminée)
            activite.Statut = 0;
        else activite.Statut += 1;
        
        _dbContext.Activites.Update(activite);
        await _dbContext.SaveChangesAsync();
        await _notifierService.ActiviteStatutChange(ID_Activite);

        Console.WriteLine("Test Executed Successfully");
        Console.WriteLine($"[{activite.Titre}]\n - Previous Status = {s}\n - Current Status = {activite.Statut}");

    }
    

    // Private helper method to delete the image from wwwroot
    private async Task DeleteImageFile(string? imageRef)
    {
        if (string.IsNullOrWhiteSpace(imageRef)) return;

        // Remove query parameters like "?v=638600000000000000" if present
        var cleanPath = imageRef.Split('?')[0].TrimStart('/');

        // Combine with wwwroot physical path
        var fullPath = Path.Combine(_environment.WebRootPath, cleanPath);

        if (File.Exists(fullPath))
        {
            try
            {
                File.Delete(fullPath);
                await _logService.Add(new Log(TypeLog.Suppression, $"Suppression de l'image \"{fullPath}\""));
            }
            catch
            {
                await _logService.Add(new Log(TypeLog.Suppression, $"Tentative de suppression de l'image en utilisation \"{fullPath}\""));
            }
        }
    }

    public async Task UpdateCategorie(int activiteId, int categorieId)
    {
        // Chercher les anciennes associations de cette activité
        var anciennes = await _dbContext.Set<ActiviteCategorie>()
            .Where(ac => ac.ID_Activite == activiteId)
            .ToListAsync();

        // Les supprimer
        _dbContext.RemoveRange(anciennes);

        //  Ajouter la nouvelle (0 = aucune catégorie)
        if (categorieId != 0)
        {
            _dbContext.Add(new ActiviteCategorie
            {
                ID_Activite = activiteId,
                ID_Categorie = categorieId
            });
        }

        // Un seul SaveChanges : suppression et ajout se font ensemble
        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<string>> GetAllCategorieNoms()
    {
        return await _dbContext.Categories
            .Where(c => c.Nom != null)
            .Select(c => c.Nom!)
            .Distinct()
            .OrderBy(n => n)
            .ToListAsync();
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
}
    

