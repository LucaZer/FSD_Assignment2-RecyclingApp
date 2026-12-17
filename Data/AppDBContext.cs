using FSD_Assignment2.Domain;
using Microsoft.EntityFrameworkCore;

namespace FSD_Assignment2.Data;

public class AppDBContext(DbContextOptions<AppDBContext> options) : DbContext(options)
{
    public DbSet<RecyclingApp> RecyclingApp => Set<RecyclingApp>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<AppUser>(user =>
        {
            user.Property(x => x.Id).HasMaxLength(36);
            user.Property(x => x.Email).HasMaxLength(254);
            user.HasIndex(x => x.Email).IsUnique();
        });
        builder.Entity<RecyclingApp>().Property(x => x.UserId).HasMaxLength(450);
        builder.Entity<RecyclingApp>().HasIndex(x => new { x.UserId, x.CreatedAt });
    }
}
