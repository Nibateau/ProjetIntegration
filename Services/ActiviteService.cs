using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

public class ActiviteService
{
    private AppDbContext _dbContext;
    private IHubContext<ActiviteHub> _hubContext;

    public ActiviteService(AppDbContext dbContext, IHubContext<ActiviteHub> hubContext)
    {
        _dbContext = dbContext;
        _hubContext = hubContext;
    }

    // read all
    public async Task <List<Activite>> GetAll()
    {
        return await _dbContext.Activites.ToListAsync();
    }

    // read one 
    public async Task<Activite?> GetByID(int id)
    {
        Activite? activite = await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == id);
        if (activite is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");

        activite.Inscriptions = await _dbContext.Inscriptions.AsNoTracking().Where(i => i.ID_Activite == id).ToListAsync();
        return activite;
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


    public async Task SubscribeAsync(int ID_Activite, int ID_Citoyen)
    {
        Activite? activite = await _dbContext.Activites.FindAsync(ID_Activite);
        if (activite is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");
        

        int numInscriptions = await _dbContext.Inscriptions.CountAsync(inscription => inscription.ID_Activite == ID_Activite);

        if (numInscriptions >= activite.CapaciteMax)
        {
            Console.WriteLine("LIMIT REACHED");
        }
        else if (numInscriptions == activite.CapaciteMax + 1 && activite.Statut == Statut.Ouverte)
        {
            activite.Statut = Statut.Complétée;
            _dbContext.Inscriptions.Add(new Inscription(ID_Activite, ID_Citoyen, Statut.Passée));
            await _dbContext.SaveChangesAsync();

            EventNotifierService ens = new EventNotifierService(_dbContext, _hubContext);
            await ens.ActiviteStatutChange(ID_Activite);
        }
        else
        {
            _dbContext.Inscriptions.Add(new Inscription(ID_Activite, ID_Citoyen, Statut.Passée));
            await _dbContext.SaveChangesAsync();
        }
    }


    public async Task SignalRTest_Increment(int ID_Activite)
    {
        Activite? activite = await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == ID_Activite);
        if (activite is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");

        if (activite.Statut == Statut.Envoyée)
            activite.Statut = (Statut) 0;
        else activite.Statut += 1;
        _dbContext.Activites.Update(activite);
        await _dbContext.SaveChangesAsync();
        EventNotifierService ens = new EventNotifierService(_dbContext, _hubContext);
        await ens.ActiviteStatutChange(ID_Activite);

        /*
        int numInscriptions = await _dbContext.Inscriptions.CountAsync(inscription => inscription.ID_Activite == ID_Activite);

        if (numInscriptions == activite.CapaciteMax + 1 && activite.Statut == Statut.Ouverte)
        {
            activite.Statut = Statut.Complétée;
            _dbContext.Inscriptions.Add(new Inscription(ID_Activite, 1, Statut.Passée));
            await _dbContext.SaveChangesAsync();

            EventNotifierService ens = new EventNotifierService(_dbContext, _hubContext);
            await ens.ActiviteStatutChange(ID_Activite);
        }
        else
        {
            _dbContext.Inscriptions.Add(new Inscription(ID_Activite, 1, Statut.Passée));
            await _dbContext.SaveChangesAsync();
        }*/
    }
}
