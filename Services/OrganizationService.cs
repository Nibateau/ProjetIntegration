using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;

public class OrganizationService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly EventNotifierService _notifierService;
    private readonly IWebHostEnvironment _environment;

    public OrganizationService(
        IDbContextFactory<AppDbContext> dbFactory, 
        EventNotifierService notifierService, 
        IWebHostEnvironment environment)
    {
        _dbFactory = dbFactory;
        _notifierService = notifierService;
        _environment = environment;
    }

    // Read all organizations along with their linked utilisateurs
    public async Task<List<Organization>> GetAllAsync()
    {
        await using var context = await _dbFactory.CreateDbContextAsync();
        
        var organizations = await context.Organizations
            .Include(o => o.Utilisateurs)
            .ToListAsync();

        return organizations;
    }

    // Read one organization by ID with its utilisateurs
    public async Task<Organization?> GetByIDAsync(int id)
    {
        await using var context = await _dbFactory.CreateDbContextAsync();
        
        var organization = await context.Organizations
            .Include(o => o.Utilisateurs)
            .FirstOrDefaultAsync(o => o.Id == id);
            
        if (organization is null) 
            throw new InvalidOperationException("ORGANIZATION NOT FOUND");

        return organization;
    }

    // Create an organization
    public async Task AddAsync(Organization organization)
    {
        await using var context = await _dbFactory.CreateDbContextAsync();
        
        context.Organizations.Add(organization);
        await context.SaveChangesAsync();
    }

    // Update an organization
    public async Task UpdateAsync(Organization organization)
    {
        await using var context = await _dbFactory.CreateDbContextAsync();
        
        context.Organizations.Update(organization);
        await context.SaveChangesAsync();
    }

    // Delete an organization
    public async Task DeleteAsync(int id)
    {
        await using var context = await _dbFactory.CreateDbContextAsync();
        
        var organization = await context.Organizations.FindAsync(id);
        if (organization != null)
        {
            context.Organizations.Remove(organization);
            await context.SaveChangesAsync();
        }
    }
}