using Mailbox.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Mailbox.Domain.Repositories;
using Mailbox.Domain.Services;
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
    public static AuthService CreateAuthService()
    {
        return new AuthService(new UserRepository(CreateDbContext()));
    }
    public static FolderService CreateFolderService()
    {
        return new FolderService(new FolderRepository(CreateDbContext()));
    }
    public static UserMailService CreateUserMailService()
    {
        MailboxDbContext dbContext = CreateDbContext();
        return new UserMailService(new UserMailRepository(dbContext), new FolderRepository(dbContext));
    }
    public static MailService CreateMailService()
    {
        MailboxDbContext dbContext = CreateDbContext();
        return new MailService(new MailRepository(dbContext), new UserRepository(dbContext), new FolderRepository(dbContext));
    }
    public static UserService CreateUserService()
    {
        return new UserService(new UserRepository(CreateDbContext()));
    }
    public static void MigrateDatabase()
    {
        using MailboxDbContext dbContext = CreateDbContext();
        dbContext.Database.Migrate();
    }
    public static StatsService CreateStatsService()
    {
        return new StatsService(new StatsRepository(CreateDbContext()));
    }

}