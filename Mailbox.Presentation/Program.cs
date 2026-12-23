using Mailbox.Presentation;
using Mailbox.Domain.Factories;
using Mailbox.Domain.Services;
AuthMenu.Print(DbContext.CreateAuthService(), DbContext.CreateFolderService(), DbContext.CreateUserMailService(), DbContext.CreateMailService(), DbContext.CreateUserService());