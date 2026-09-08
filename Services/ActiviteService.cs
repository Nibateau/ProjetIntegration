using Microsoft.EntityFrameworkCore;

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
    public async Task<Activite?> ReadPerID(int id)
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
        var activite = await _dbContext.Activites.FindAsync(a);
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
}
