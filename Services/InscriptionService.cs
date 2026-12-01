using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Enums;

namespace ProjetIntegration.Services;

public class InscriptionService
{
    private readonly AppDbContext _dbContext;
    private readonly LogService _logService;

    public InscriptionService(AppDbContext dbContext, LogService logService)
    {
        _dbContext = dbContext;
        _logService = logService;
    }

    // read all
    public async Task<List<Inscription>> GetAll()
    {
        return await _dbContext.Inscriptions.ToListAsync();
    }

    // read one
    public async Task<Inscription?> ReadPerID(int id)
    {
        return await _dbContext.Inscriptions.FirstOrDefaultAsync(inscription => inscription.Id == id);
    }

    public async Task<List<Inscription>> GetInscriptionsByActiviteId(int activiteId)
    {
        return await _dbContext.Inscriptions
            .Include(inscription => inscription.Citoyen)
            .Where(inscription => inscription.ID_Activite == activiteId)
            .ToListAsync();
    }

    public async Task Update(Inscription a)
    {
        var tracked = _dbContext.ChangeTracker.Entries<Inscription>()
            .FirstOrDefault(e => e.Entity.Id == a.Id);

        if (tracked != null)
        {
            if (!ReferenceEquals(tracked.Entity, a))
            {
                tracked.CurrentValues.SetValues(a);
            }

            tracked.State = EntityState.Modified;
        }
        else
        {
            _dbContext.Inscriptions.Update(a);
            await _logService.Add(new Log(TypeLog.Modification, $"L'inscription #{a.Id} du citoyen #{a.ID_Citoyen} a été modifiée"));
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(Inscription a)
    {
        var inscription = await _dbContext.Inscriptions.FindAsync(a.Id);
        if (inscription != null)
        {
            _dbContext.Inscriptions.Remove(inscription);
            await _logService.Add(new Log(TypeLog.Suppression, $"L'inscription entre citoyen #{a.ID_Citoyen} & activité #{a.ID_Activite} a été supprimée"));
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task Add(Inscription a)
    {
        _dbContext.Inscriptions.Add(a);
        await _logService.Add(new Log(TypeLog.Modification, $"L'inscription entre citoyen #{a.ID_Citoyen} & activité #{a.ID_Activite} a été créée"));
        await _dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Réutilise une inscription annulée (Statut 2) ou en crée une nouvelle (0 ou 3),
    /// puis met à jour le statut de l'activité à Pleine si la dernière place vient d'être prise.
    /// </summary>
    public async Task<Inscription> EnregistrerOuReutiliserAsync(
        int activiteId,
        int citoyenId,
        string token,
        StatutInscription nouveauStatut,
        Inscription? inscriptionExistante = null)
    {
        DateTime maintenant = DateTime.Now;

        Inscription cible;
        if (inscriptionExistante != null)
        {
            // Écriture directe en SQL : contourne le change tracker, dont la sauvegarde
            // de cette entité ne persistait pas le nouveau statut.
            await _dbContext.Inscriptions
                .Where(i => i.Id == inscriptionExistante.Id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(i => i.Statut, nouveauStatut)
                    .SetProperty(i => i.Token, token)
                    .SetProperty(i => i.DateInscription, maintenant));

            // Recharger l'entité pour que l'instance suivie reflète la base de données.
            cible = await _dbContext.Inscriptions
                .FirstAsync(i => i.Id == inscriptionExistante.Id);
            await _dbContext.Entry(cible).ReloadAsync();
        }
        else
        {
            cible = new Inscription(activiteId, citoyenId, maintenant, token, nouveauStatut);
            _dbContext.Inscriptions.Add(cible);
            await _dbContext.SaveChangesAsync();
        }

        if (nouveauStatut != StatutInscription.ListeAttente)
        {
            await MettreAJourStatutPleineAsync(activiteId);
        }

        return cible;
    }

    public async Task<Inscription?> PromouvoirProchainListeAttenteAsync(int activiteId)
    {
        // Vérifier qu'aucune offre n'est déjà en cours pour cette activité.
        bool offreDejaActive = await _dbContext.Inscriptions.AnyAsync(i =>
            i.ID_Activite == activiteId &&
            i.Statut == StatutInscription.OffreListeAttente);

        if (offreDejaActive)
            return null;

        // Prendre le plus ancien inscrit en liste d'attente (FIFO).
        Inscription? prochaine = await _dbContext.Inscriptions
            .Include(i => i.Citoyen)
            .Include(i => i.Activite)
            .Where(i => i.ID_Activite == activiteId && i.Statut == StatutInscription.ListeAttente)
            .OrderBy(i => i.DateInscription)
            .ThenBy(i => i.Id)
            .FirstOrDefaultAsync();

        if (prochaine is null)
            return null;

        prochaine.Statut = StatutInscription.OffreListeAttente;
        prochaine.DateInscription = DateTime.Now;
        prochaine.Token = Guid.NewGuid().ToString("N");

        await _dbContext.SaveChangesAsync();
        return prochaine;
    }

    public async Task<List<Inscription>> TraiterOffresExpireesAsync(
        TimeSpan delaiOffre,
        Func<Inscription, string, Task>? envoyerOffreEmailAsync = null)
    {
        DateTime limite = DateTime.Now - delaiOffre;

        // Trouver toutes les offres en cours dont la date d'offre (DateInscription) est dépassée.
        List<Inscription> offresExpirees = await _dbContext.Inscriptions
            .Include(i => i.Citoyen)
            .Include(i => i.Activite)
            .Where(i => i.Statut == StatutInscription.OffreListeAttente &&
                        i.DateInscription <= limite)
            .OrderBy(i => i.DateInscription)
            .ThenBy(i => i.Id)
            .ToListAsync();

        List<Inscription> nouvellesOffres = new();

        foreach (Inscription offre in offresExpirees)
        {
            int activiteId = offre.ID_Activite;

            // 1. Marquer l'offre expirée comme Annulée (4 -> 2) et effacer son token.
            offre.Statut = StatutInscription.Annulée;
            offre.Token = null;
            await _dbContext.SaveChangesAsync();

            // 2. Promouvoir le prochain inscrit en liste d'attente (3 -> 4).
            Inscription? promue = await PromouvoirProchainListeAttenteAsync(activiteId);
            if (promue != null)
            {
                nouvellesOffres.Add(promue);

                if (envoyerOffreEmailAsync != null && !string.IsNullOrWhiteSpace(promue.Token))
                {
                    await envoyerOffreEmailAsync(promue, promue.Token);
                }
            }
            else
            {
                // 3. Aucun inscrit en liste d'attente : rouvrir l'activité si une place est libre.
                await MettreAJourStatutOuverteAsync(activiteId);
            }
        }

        return nouvellesOffres;
    }

    // ------------------------------------------------------------------
    // Helpers privés
    // ------------------------------------------------------------------

    /// <summary>
    /// Charge l'activité en s'assurant que les valeurs viennent de la base de données
    /// et non d'une instance périmée dans le change tracker.
    /// </summary>
    private async Task<Activite?> ChargerActiviteFraicheAsync(int activiteId)
    {
        Activite? activite = await _dbContext.Activites
            .FirstOrDefaultAsync(a => a.Id == activiteId);

        if (activite != null)
        {
            await _dbContext.Entry(activite).ReloadAsync();
        }

        return activite;
    }

    private async Task<(bool aListeAttenteOuOffre, int placesPrises)> CalculerOccupationAsync(int activiteId)
    {
        bool aListeAttenteOuOffre = await _dbContext.Inscriptions.AnyAsync(i =>
            i.ID_Activite == activiteId &&
            (i.Statut == StatutInscription.ListeAttente ||
             i.Statut == StatutInscription.OffreListeAttente));

        int placesPrises = await _dbContext.Inscriptions.CountAsync(i =>
            i.ID_Activite == activiteId &&
            (i.Statut == StatutInscription.EnAttente ||
             i.Statut == StatutInscription.Confirmée ||
             i.Statut == StatutInscription.OffreListeAttente));

        return (aListeAttenteOuOffre, placesPrises);
    }

    /// <summary>
    /// Passe l'activité de Ouverte à Pleine si la capacité est atteinte
    /// ou s'il y a une liste d'attente / une offre en cours.
    /// </summary>
    private async Task MettreAJourStatutPleineAsync(int activiteId)
    {
        Activite? activite = await ChargerActiviteFraicheAsync(activiteId);

        if (activite == null || activite.Statut != StatutActivité.Ouverte)
            return;

        var (aListeAttenteOuOffre, placesPrises) = await CalculerOccupationAsync(activiteId);

        if (aListeAttenteOuOffre || placesPrises >= activite.CapaciteMax)
        {
            activite.Statut = StatutActivité.Pleine;
            await _dbContext.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Rouvre l'activité (Pleine -> Ouverte) si aucune liste d'attente / offre
    /// n'existe et qu'il reste au moins une place libre.
    /// </summary>
    private async Task MettreAJourStatutOuverteAsync(int activiteId)
    {
        Activite? activite = await ChargerActiviteFraicheAsync(activiteId);

        if (activite == null || activite.Statut != StatutActivité.Pleine)
            return;

        var (aListeAttenteOuOffre, placesPrises) = await CalculerOccupationAsync(activiteId);

        if (!aListeAttenteOuOffre && placesPrises < activite.CapaciteMax)
        {
            activite.Statut = StatutActivité.Ouverte;
            await _dbContext.SaveChangesAsync();
        }
    }
}