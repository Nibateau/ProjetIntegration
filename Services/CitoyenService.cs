using Microsoft.EntityFrameworkCore;

public class CitoyenService
{
    private AppDbContext _dbContext;

    public CitoyenService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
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
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(Citoyen a)
    {
        var citoyen = await _dbContext.Citoyens.FindAsync(a);
        if (citoyen != null)
        {
            _dbContext.Citoyens.Remove(citoyen);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task Add(Citoyen a)
    {
        _dbContext.Citoyens.Add(a);

        await _dbContext.SaveChangesAsync();
    }

    // check if email exists or not (email must be unique)
    public async Task<bool> EmailExists(string email)
    {
        return await _dbContext.Citoyens.AnyAsync(c => c.Courriel == email);
    }
}
