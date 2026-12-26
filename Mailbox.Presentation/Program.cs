using Mailbox.Presentation;
using Mailbox.Domain.Factories;

DbContext.MigrateDatabase();
AuthMenu.Print(DbContext.CreateAuthService(), DbContext.CreateFolderService(), DbContext.CreateUserMailService(), DbContext.CreateMailService(), DbContext.CreateUserService(), DbContext.CreateStatsService());