using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

    public DbSet<TbUser> TbUsers => Set<TbUser>();
    public DbSet<TbSoftware> TbSoftwares => Set<TbSoftware>();
    public DbSet<TbUserSoftwareAccess> TbUserSoftwareAccesses => Set<TbUserSoftwareAccess>();
    public DbSet<TbRole> TbRoles => Set<TbRole>();
    public DbSet<TbUserRole> TbUserRoles => Set<TbUserRole>();
    public DbSet<TbPermission> TbPermissions => Set<TbPermission>();
    public DbSet<TbRolePermission> TbRolePermissions => Set<TbRolePermission>();
    public DbSet<TbUserPermission> TbUserPermissions => Set<TbUserPermission>();
    public DbSet<TbRefreshToken> TbRefreshTokens => Set<TbRefreshToken>();
    public DbSet<TbAuthLog> TbAuthLogs => Set<TbAuthLog>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var entries = ChangeTracker.Entries<TbUser>()
            .Where(x => x.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.IsActive = true;
            }

            entry.Entity.UpdatedAt = now;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuthDbContext).Assembly);
    }
}
