using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Security;

public class ActiviteService
{
    private AppDbContext _dbContext;

    public ActiviteService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // read all
    public async Task <List<Activite>> GetAll()
    {
        return await _dbContext.Activites.ToListAsync();
    }

    // read one 
    public async Task<Activite?> GetByID(int id)
    {
        return await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == id);
    }

    public async Task Update (Activite a)
    {
        _dbContext.Activites.Update(a);
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(Activite a)
    {
        var activite = await _dbContext.Activites.FindAsync(a.Id);
        if (activite != null)
        {
            _dbContext.Activites.Remove(activite);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task Add(Activite a)
    {
        _dbContext.Activites.Add(a);

        await _dbContext.SaveChangesAsync();
    }

    public async Task DecrementCapacity(int id)
    {
        Activite? activiteSelected = await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == id);
        if (activiteSelected is null)
        {
            return;
        }

        activiteSelected.CapaciteMax -= 1;
        await _dbContext.SaveChangesAsync();
    }

    public async Task<int> CountCapacity(int id)
    {
        Activite? activiteSelected = await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == id);
        return activiteSelected?.CapaciteMax ?? 0;
    }
}
