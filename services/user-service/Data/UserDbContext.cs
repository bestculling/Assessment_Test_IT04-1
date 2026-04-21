using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("user_db");

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(50).IsRequired();
            entity.Property(e => e.BirthDay).HasColumnName("birth_day").HasColumnType("date").IsRequired();
            entity.Property(e => e.Occupation).HasColumnName("occupation").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Sex).HasColumnName("sex").HasMaxLength(10).IsRequired();
            entity.Property(e => e.ProfileId).HasColumnName("profile_id").IsRequired();
            entity.Property(e => e.CreatedAt)
                  .HasColumnName("created_at")
                  .HasDefaultValueSql("NOW()")
                  .ValueGeneratedOnAdd();

            entity.HasIndex(e => e.Email).HasDatabaseName("idx_users_email");
        });
    }
}
