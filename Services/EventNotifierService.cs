using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Enums;

public class EventNotifierService
{
    private readonly AppDbContext _dbContext;
    private readonly IHubContext<ActiviteHub> _hubContext;

    public EventNotifierService(AppDbContext dbContext, IHubContext<ActiviteHub> hubContext)
    {
        _dbContext = dbContext;
        _hubContext = hubContext;
    }

    public async Task ActiviteStatutChange(int ID_Activite)
    {
        Activite? activite = await _dbContext.Activites.FindAsync(ID_Activite);
        if (activite is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");

        int numInsc = await _dbContext.Inscriptions.CountAsync(i => i.ID_Activite == ID_Activite && i.Statut != StatutInscription.Annulée);
        numInsc = activite.CapaciteMax - numInsc;
        Console.WriteLine($"Activite {ID_Activite} en ligne");

        // Detail
        await _hubContext.Clients
            .Group($"activite-{ID_Activite}")
            .SendAsync(
                "ActiviteStatutChange",
                ID_Activite,
                activite.Statut,
                numInsc
            );

        // Home
        await _hubContext.Clients
            .Group($"activite-main")
            .SendAsync(
                "ActiviteStatutChange",
                ID_Activite,
                activite.Statut,
                numInsc
            );
    }
}