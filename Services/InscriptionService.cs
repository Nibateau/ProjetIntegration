using Microsoft.EntityFrameworkCore;

public class InscriptionService
{
    private AppDbContext _dbContext;

    public InscriptionService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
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
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(Inscription a)
    {
        var inscription = await _dbContext.Inscriptions.FindAsync(a);
        if (inscription != null)
        {
            _dbContext.Inscriptions.Remove(inscription);
            await _dbContext.SaveChangesAsync();
        }
    }


    // ### AJUSTER UNE FOIS LE SYSTEME DE MAIL TERMINE ###
    public async Task Add(Inscription a)
    {
        _dbContext.Inscriptions.Add(a);

        await _dbContext.SaveChangesAsync();
    }
}
