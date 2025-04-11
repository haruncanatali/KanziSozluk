using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Domain.Identity
{
    public class Role : IdentityRole<long>
    {
        public Role() : base()
        {

        }

        public Role(string roleName) : base(roleName)
        {

        }

        public virtual ICollection<UserRole> UserRoles { get; set; }
    }
}
