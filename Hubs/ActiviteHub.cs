using Microsoft.AspNetCore.SignalR;

public class ActiviteHub : Hub
{
    //public EventNotifierService ens => new EventNotifierService();


    public async Task JoinActivite(int ID_Activite)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"activite-{ID_Activite}");
    }

    public async Task LeaveActivite(int ID_Activite)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            $"activite-{ID_Activite}");
    }


    public async Task JoinActiviteMain()
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"activite-main");
    }

    public async Task LeaveActiviteMain()
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            $"activite-main");
    }

}
