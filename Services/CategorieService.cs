using Microsoft.EntityFrameworkCore;

public class CategorieService
{
    private AppDbContext _dbContext;

    public CategorieService (AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Categorie>> GetAllCategoriesAsync()
    {
        return await _dbContext.Categories
                    .AsNoTracking()
                    .OrderBy(c => c.Nom)
                    .ToListAsync();
    }
    
}