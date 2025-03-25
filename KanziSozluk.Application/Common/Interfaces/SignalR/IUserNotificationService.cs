namespace KanziSozluk.Application.Common.Interfaces.SignalR
{
    public interface IUserNotificationService
    {
        Task NotifyUserCreatedAsync(string message);
    }
}
