using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Domain.Identity
{
    public class UserRole : IdentityUserRole<long>
    {
        public UserRole() : base()
        {

        }
    }
}
