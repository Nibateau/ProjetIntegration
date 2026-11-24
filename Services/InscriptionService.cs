using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Services;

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
    public async Task <List<Inscription>> GetAll()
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

    public async Task Update (Inscription a)
    {
        _dbContext.Inscriptions.Update(a);
        await _logService.Add(new Log(TypeLog.Modification, $"L'inscription #{a.Id} du citoyen #{a.ID_Citoyen} a été modifiée"));
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(Inscription a)
    {
        var inscription = await _dbContext.Inscriptions.FindAsync(a);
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
}
