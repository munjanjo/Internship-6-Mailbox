using Microsoft.EntityFrameworkCore;
using Mailbox.Data.Seed;
namespace Mailbox.Data;

public class MailboxDbContext(DbContextOptions<MailboxDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Folder> Folders { get; set; }
    public DbSet<Mail> Mails { get; set; }
    public DbSet<UserMail> UserMails { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<User>().Property(u => u.FirstName).IsRequired().HasMaxLength(30);
        modelBuilder.Entity<User>().Property(u => u.LastName).IsRequired().HasMaxLength(30);
        modelBuilder.Entity<User>().Property(u => u.Email).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);

        modelBuilder.Entity<Folder>().HasIndex(f => new { f.UserId, f.Name }).IsUnique();
        modelBuilder.Entity<Folder>().Property(f => f.Name).IsRequired().HasMaxLength(50);
        modelBuilder.Entity<Folder>().HasOne(f => f.User).WithMany(u => u.Folders).HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Mail>().Property(m => m.Title).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<Mail>().Property(m => m.Text).IsRequired();
        modelBuilder.Entity<Mail>().HasOne(m => m.Sender).WithMany().HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserMail>().HasOne(um => um.Mail).WithMany(m => m.UserMails).HasForeignKey(um => um.MailId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserMail>().HasOne(um => um.User).WithMany().HasForeignKey(um => um.UserId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserMail>().HasOne(um => um.Folder).WithMany().HasForeignKey(um => um.FolderId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>().Property(u => u.Id).HasIdentityOptions(startValue: 100);
        modelBuilder.Entity<Folder>().Property(f => f.Id).HasIdentityOptions(startValue: 100);
        modelBuilder.Entity<Mail>().Property(m => m.Id).HasIdentityOptions(startValue: 100);
        modelBuilder.Entity<UserMail>().Property(um => um.Id).HasIdentityOptions(startValue: 100);

        modelBuilder.Seed();
    }
}