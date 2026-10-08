using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

public class EventNotifierService
{
    private AppDbContext _dbContext;
    private IHubContext<ActiviteHub> _hubContext;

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

        int numInsc = await _dbContext.Inscriptions.CountAsync(inscription => inscription.ID_Activite == ID_Activite);
        numInsc = activite.CapaciteMax - numInsc;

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