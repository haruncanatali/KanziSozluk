using Microsoft.AspNetCore.SignalR;

namespace KanziSozluk.Api.Hubs
{
    public class UserHub : Hub
    {
        public async Task SendUserCreated(string message)
        {
            await Clients.All.SendAsync("ReceiveUserCreated", message);
        }
    }
}
