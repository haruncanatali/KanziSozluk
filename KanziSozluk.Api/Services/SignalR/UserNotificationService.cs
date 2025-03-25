using KanziSozluk.Api.Hubs;
using KanziSozluk.Application.Common.Interfaces.SignalR;
using Microsoft.AspNetCore.SignalR;

namespace KanziSozluk.Api.Services.SignalR
{
    public class UserNotificationService : IUserNotificationService
    {
        private readonly IHubContext<UserHub> _hubContext;

        public UserNotificationService(IHubContext<UserHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyUserCreatedAsync(string message)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveUserCreated", message);
        }
    }
}
