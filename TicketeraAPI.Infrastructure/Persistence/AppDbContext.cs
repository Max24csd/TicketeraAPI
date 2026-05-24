using Microsoft.EntityFrameworkCore;
using TicketeraAPI.Domain.Entities;

namespace TicketeraAPI.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Users => Set<Usuario>();

    public DbSet<Role> Roles => Set<Role>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>()
            .ToTable("users");

        modelBuilder.Entity<Usuario>()
            .HasKey(x => x.UserId);

        modelBuilder.Entity<Usuario>()
            .Property(x => x.UserId)
            .HasColumnName("user_id");

        modelBuilder.Entity<Usuario>()
            .Property(x => x.Username)
            .HasColumnName("username");

        modelBuilder.Entity<Usuario>()
            .Property(x => x.PasswordHash)
            .HasColumnName("password_hash");

        modelBuilder.Entity<Usuario>()
            .Property(x => x.Email)
            .HasColumnName("email");

        modelBuilder.Entity<Role>()
            .ToTable("roles");

        modelBuilder.Entity<Role>()
            .HasKey(x => x.RoleId);

        modelBuilder.Entity<Role>()
            .Property(x => x.RoleId)
            .HasColumnName("role_id");

        modelBuilder.Entity<Role>()
            .Property(x => x.RoleName)
            .HasColumnName("role_name");
    }
}