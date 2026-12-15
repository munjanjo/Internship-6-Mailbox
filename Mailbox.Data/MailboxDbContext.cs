using Microsoft.EntityFrameworkCore;

namespace Mailbox.Data;

public class MailboxDbContext(DbContextOptions<MailboxDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}