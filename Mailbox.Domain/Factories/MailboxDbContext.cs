using Mailbox.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Mailbox.Domain.Factories;

public static class DbContext
{
    private static DbContextOptions<MailboxDbContext> CreateDbContextOptions()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("Database");
        return new DbContextOptionsBuilder<MailboxDbContext>().UseNpgsql(connectionString).Options;
    }

    private static MailboxDbContext CreateDbContext()
    {
        var options = CreateDbContextOptions();
        return new MailboxDbContext(options);
    }
}