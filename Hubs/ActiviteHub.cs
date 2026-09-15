using Microsoft.AspNetCore.SignalR;

public class ActiviteHub : Hub
{
    //public EventNotifierService ens => new EventNotifierService();


    public async Task JoinActivity(int ID_Activite)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"activity-{ID_Activite}");
    }

    public async Task LeaveActivity(int ID_Activite)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            $"activity-{ID_Activite}");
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
