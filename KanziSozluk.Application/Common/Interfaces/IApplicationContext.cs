using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Common.Interfaces
{
    public interface IApplicationContext
    {
        #region Identities

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        #endregion

        #region Entities

        public DbSet<Entry> Entries { get; set; }
        public DbSet<EntryLike> EntryLikes { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<TopicCategory> TopicCategories { get; set; }
        public DbSet<UsersPermission> UsersPermissions { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<LoginRecord> LoginRecords { get; set; }

        #endregion

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
