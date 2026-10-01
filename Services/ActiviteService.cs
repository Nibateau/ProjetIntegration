using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.IO;

public class ActiviteService
{
    private readonly AppDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;

    public ActiviteService(AppDbContext dbContext, IWebHostEnvironment environment)
    {
        _dbContext = dbContext;
        _environment = environment;
    }

    // Read all
    public async Task<List<Activite>> GetAll()
    {
        return await _dbContext.Activites.ToListAsync();
    }

    // Read one 
    public async Task<Activite?> GetByID(int id)
    {
        return await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == id);
    }

    // Create
    public async Task Add(Activite a)
    {
        _dbContext.Activites.Add(a);
        await _dbContext.SaveChangesAsync();
    }

    // Update
    public async Task Update(Activite a)
    {
        _dbContext.Activites.Update(a);
        await _dbContext.SaveChangesAsync();
    }

    // Delete (Accepts ID and cleans up wwwroot image)
    public async Task Delete(int id)
    {
        //var activite = await _dbContext.Activites.FindAsync(a.Id);

        var activite = await _dbContext.Activites.FindAsync(id);
        if (activite != null)
        {
            // Remove image from wwwroot before removing entity
            DeleteImageFile(activite.ImageRef);

            _dbContext.Activites.Remove(activite);
            await _dbContext.SaveChangesAsync();
        }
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

    // Private helper method to delete the image from wwwroot
    private void DeleteImageFile(string? imageRef)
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
            }
            catch
            {
                // Silently swallow or log if file is in use
            }
        }
    }
}