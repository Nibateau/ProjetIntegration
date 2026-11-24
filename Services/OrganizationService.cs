using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using ProjetIntegration.Services;

public class OrganizationService
{
    private readonly AppDbContext _dbContext;
    private readonly EventNotifierService _notifierService;
    private readonly IWebHostEnvironment _environment;
    private readonly LogService _logService;

    public OrganizationService(
        AppDbContext dbContext, 
        EventNotifierService notifierService, 
        IWebHostEnvironment environment,
        LogService logService)
    {
        _dbContext = dbContext;
        _notifierService = notifierService;
        _environment = environment;
        _logService = logService;
    }

    // Read all organizations along with their linked utilisateurs
    public async Task<List<Organization>> GetAllAsync()
    {
        
        var organizations = await _dbContext.Organizations
            .Include(o => o.Utilisateurs)
            .ToListAsync();

        return organizations;
    }

    // Read one organization by ID with its utilisateurs
    public async Task<Organization?> GetByIDAsync(int id)
    {
        
        var organization = await _dbContext.Organizations
            .Include(o => o.Utilisateurs)
            .FirstOrDefaultAsync(o => o.Id == id);
            
        if (organization is null) 
            throw new InvalidOperationException("ORGANIZATION NOT FOUND");

        return organization;
    }

    // Create an organization
    public async Task AddAsync(Organization organization)
    {
        
        _dbContext.Organizations.Add(organization);
        await _logService.Add(new Log(TypeLog.Création, $"L'organisation \"{organization.Nom}\" a été créée"));
        await _dbContext.SaveChangesAsync();
    }

    // Update an organization
    public async Task UpdateAsync(Organization organization)
    {
        
        _dbContext.Organizations.Update(organization);
        await _logService.Add(new Log(TypeLog.Modification, $"L'organisation #{organization.Id} \"{organization.Nom}\" a été modifiée"));
        await _dbContext.SaveChangesAsync();
    }

    // Delete an organization
    public async Task DeleteAsync(int id)
    {
        
        var organization = await _dbContext.Organizations.FindAsync(id);
        if (organization != null)
        {
            _dbContext.Organizations.Remove(organization);
            await _logService.Add(new Log(TypeLog.Suppression, $"L'organisation #{organization.Id} \"{organization.Nom}\" a été supprimée"));
            await _dbContext.SaveChangesAsync();
        }
    }
}