using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Mailbox.Data;

public class MailboxDbContextFactory : IDesignTimeDbContextFactory<MailboxDbContext>
{
    public MailboxDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "Mailbox.Presentation"))
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var options = new DbContextOptionsBuilder<MailboxDbContext>()
            .UseNpgsql(configuration.GetConnectionString("Database"))
            .Options;

        return new MailboxDbContext(options);
    }
}