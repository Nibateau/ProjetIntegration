using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Services;

public class CitoyenService
{
    private readonly AppDbContext _dbContext;
    private readonly LogService _logService;

    public CitoyenService(AppDbContext dbContext, LogService logService)
    {
        _dbContext = dbContext;
        _logService = logService;
    }

    // read all
    public async Task <List<Citoyen>> GetAll()
    {
        return await _dbContext.Citoyens.ToListAsync();
    }

    // read one 
    public async Task<Citoyen?> ReadPerID(int id)
    {
        return await _dbContext.Citoyens.FirstOrDefaultAsync(citoyen => citoyen.Id == id);
    }

    public async Task Update (Citoyen a)
    {
        _dbContext.Citoyens.Update(a);
        await _logService.Add(new Log(TypeLog.Modification, $"Citoyen #{a.Id} {a.Prenom} {a.Nom} a été modifié"));
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(Citoyen a)
    {
        var citoyen = await _dbContext.Citoyens.FindAsync(a);
        if (citoyen != null)
        {
            _dbContext.Citoyens.Remove(citoyen);
            await _logService.Add(new Log(TypeLog.Suppression, $"Citoyen #{a.Id} {a.Prenom} {a.Nom} a été supprimé"));
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task Add(Citoyen a)
    {
        _dbContext.Citoyens.Add(a);
        await _logService.Add(new Log(TypeLog.Création, $"Citoyen #{a.Id} {a.Prenom} {a.Nom} a été créé"));
        await _dbContext.SaveChangesAsync();
    }

    // check if email exists or not (email must be unique)
    public async Task<bool> EmailExists(string email)
    {
        return await _dbContext.Citoyens.AnyAsync(c => c.Courriel == email);
    }
}
