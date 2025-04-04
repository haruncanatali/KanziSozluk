using KanziSozluk.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Common.Interfaces
{
    public interface IMailManager
    {
        Task<bool> PrepareVerificationMail(UserManager<User> userManager, User user);
        Task<bool> SendEmail(List<string> toAddresses, string subject, string body);
    }
}
