using Microsoft.EntityFrameworkCore;

namespace Mailbox.Data;

public class MailboxDbContext(DbContextOptions<MailboxDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<User>().Property(u => u.FirstName).IsRequired().HasMaxLength(30);
        modelBuilder.Entity<User>().Property(u => u.LastName).IsRequired().HasMaxLength(30);
        modelBuilder.Entity<User>().Property(u => u.Email).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);
    }
}