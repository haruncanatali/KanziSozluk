using KanziSozluk.Domain.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using KanziSozluk.Domain.Base;

namespace KanziSozluk.Persistence
{
    public class ApplicationContext : IdentityDbContext<User, Role, long, IdentityUserClaim<long>,
            UserRole, IdentityUserLogin<long>, IdentityRoleClaim<long>, IdentityUserToken<long>>,
        IApplicationContext
    {
        private readonly ICurrentUserService _currentUserService;

        public ApplicationContext(DbContextOptions<ApplicationContext> options, ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        #region CustomEntity Tables

        public DbSet<Entry> Entries { get; set; }
        public DbSet<EntryLike> EntryLikes { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<TopicCategory> TopicCategories { get; set; }
        public DbSet<UsersPermission> UsersPermissions { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<LoginRecord> LoginRecords { get; set; }

        #endregion

        #region Identity User Tables

        public DbSet<User> Users
        {
            get { return base.Users; }
            set { }
        }

        public DbSet<Role> Roles
        {
            get { return base.Roles; }
            set { }
        }

        public DbSet<UserRole> UserRoles
        {
            get { return base.UserRoles; }
            set { }
        }

        #endregion

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        if(entry.Entity.CreatedBy == 0)
                            entry.Entity.CreatedBy = _currentUserService.UserId;
                        entry.Entity.CreatedAt = DateTime.Now;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedBy = _currentUserService.UserId;
                        entry.Entity.UpdatedAt = DateTime.Now;
                        break;
                }
            }



            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
            base.OnModelCreating(builder);

            builder.Entity<User>()
                .HasMany(c => c.UserRoles)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId)
                .IsRequired();

            builder.Entity<Role>()
                .HasMany(c => c.UserRoles)
                .WithOne(c => c.Role)
                .HasForeignKey(c => c.RoleId)
                .IsRequired();

        }
    }
}
