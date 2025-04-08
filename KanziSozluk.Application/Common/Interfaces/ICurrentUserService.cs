namespace KanziSozluk.Application.Common.Interfaces
{
    public interface ICurrentUserService
    {
        long UserId { get; }
        string FullName { get; }
        string Username { get; }
        bool IsAuthenticated { get; }
    }
}
