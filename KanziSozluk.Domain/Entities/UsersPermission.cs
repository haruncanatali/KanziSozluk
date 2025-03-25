using KanziSozluk.Domain.Base;
using KanziSozluk.Domain.Identity;

namespace KanziSozluk.Domain.Entities
{
    public class UsersPermission : BaseEntity
    {
        public long UserId { get; set; }
        public long Permission { get; set; }
        public User User { get; set; }
    }
}
