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


    public async Task SubscribeAsync(int ID_Activite, int ID_Citoyen)
    {
        Activite? activite = await _dbContext.Activites.FindAsync(ID_Activite);
        if (activite is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");
        

        int numInscriptions = await _dbContext.Inscriptions.CountAsync(inscription => inscription.ID_Activite == ID_Activite);

        if (numInscriptions >= activite.CapaciteMax && activite.Statut == Statut.Ouverte)
        {
            activite.Statut = Statut.Complétée;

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


    public async Task DecrementCapacity(int id)
    {
        Activite? activiteSelected = await _dbContext.Activites.FirstOrDefaultAsync(activite => activite.Id == id);
        if (activiteSelected is null)
            throw new InvalidOperationException("ACTIVITY NOT FOUND");

        activiteSelected.CapaciteMax -= 1;
        await _dbContext.SaveChangesAsync();
    }
}
