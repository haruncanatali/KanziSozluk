using KanziSozluk.Application.Common.Interfaces;
using System.Security.Claims;

namespace KanziSozluk.Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            string UserIdStr = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            string fullName = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.GivenName);
            string username = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);
            UserId = Convert.ToInt64(UserIdStr);
            IsAuthenticated = UserId != null;
            FullName = fullName;
            Username = username;
        }

        public long UserId { get; }
        public string FullName { get; }
        public string Username { get; set; }
        public bool IsAuthenticated { get; }
    }
}
