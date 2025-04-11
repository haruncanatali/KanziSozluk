using Microsoft.AspNetCore.Identity;
using System.Runtime.Serialization;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Domain.Identity
{
    public class User : IdentityUser<long>
    {
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string? ProfilePhoto { get; set; }
        public DateTime Birthdate { get; set; }
        public string VerificationCode { get; set; }
        public DateTime VerificationValidityTime { get; set; }

        public Gender Gender { get; set; }
        public UserStatus Status { get; set; }

        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiredTime { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long CreatedBy { get; set; }
        public long? UpdatedBy { get; set; }

        public List<Entry> Entries { get; set; }
        public List<UsersPermission> UserPermissions { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }


        [IgnoreDataMember]
        public string FullName
        {
            get { return $"{FirstName} {Surname}"; }
        }
    }
}
