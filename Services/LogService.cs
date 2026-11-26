using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
namespace ProjetIntegration.Services;

public class LogService
{
    private readonly AppDbContext _dbContext;
    private readonly AuthenticationStateProvider _authProvider;

    public LogService(AppDbContext dbContext, AuthenticationStateProvider authProvider)
    {
        _dbContext = dbContext;
        _authProvider = authProvider;
    }

    public async Task Add(Log log)
    {
        if (log.Id_Utilisateur != 0)
        {
            var state = await _authProvider.GetAuthenticationStateAsync();
            string? userId = state.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int id))
            {
                Utilisateur? currUser = await _dbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);
                
                if (!(currUser is null))
                {
                    log.Id_Utilisateur = currUser.Id;
                    log.NomUtilisateur = currUser.Identifiant;
                }
            }
        }

        _dbContext.Logs.Add(log);
        await _dbContext.SaveChangesAsync();
    }
}
