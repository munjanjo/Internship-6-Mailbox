using Microsoft.EntityFrameworkCore;

namespace Mailbox.Data.Seed;

public static class DataSeed
{
    private static readonly DateTime SeedDate = new(2026, 12, 26, 10, 25, 0, DateTimeKind.Utc);

    private const string PasswordHash = "$2b$11$G40Y5D44mCmZy2CC6yBJW.J6go./4iAe2MuxkcWf8QZy1AbtVRYuS";

    private const int AdminId = 1;
    private const int AnaId = 2;
    private const int MarkoId = 3;

    private const int AdminInboxId = 1;
    private const int AdminSentId = 2;
    private const int AdminFlaggedId = 3;
    private const int AdminTrashId = 4;

    private const int AnaInboxId = 5;
    private const int AnaSentId = 6;
    private const int AnaFlaggedId = 7;
    private const int AnaTrashId = 8;

    private const int MarkoInboxId = 9;
    private const int MarkoSentId = 10;
    private const int MarkoFlaggedId = 11;
    private const int MarkoTrashId = 12;

    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = AdminId,
                FirstName = "Ivo",
                LastName = "Ivic",
                Email = "admin@gmail.com",
                PasswordHash = PasswordHash,
                Role = UserRole.Admin,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new User
            {
                Id = AnaId,
                FirstName = "Ana",
                LastName = "Horvat",
                Email = "ana@gmail.com",
                PasswordHash = PasswordHash,
                Role = UserRole.User,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new User
            {
                Id = MarkoId,
                FirstName = "Marko",
                LastName = "Maric",
                Email = "marko@gmail.com",
                PasswordHash = PasswordHash,
                Role = UserRole.User,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            });

        modelBuilder.Entity<Folder>().HasData(
            new Folder { Id = AdminInboxId, UserId = AdminId, Name = "Inbox", Type = FolderType.Inbox, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = AdminSentId, UserId = AdminId, Name = "Poslano", Type = FolderType.Poslano, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = AdminFlaggedId, UserId = AdminId, Name = "Oznaceno", Type = FolderType.Oznaceno, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = AdminTrashId, UserId = AdminId, Name = "Smece", Type = FolderType.Smece, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new Folder { Id = AnaInboxId, UserId = AnaId, Name = "Inbox", Type = FolderType.Inbox, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = AnaSentId, UserId = AnaId, Name = "Poslano", Type = FolderType.Poslano, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = AnaFlaggedId, UserId = AnaId, Name = "Oznaceno", Type = FolderType.Oznaceno, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = AnaTrashId, UserId = AnaId, Name = "Smece", Type = FolderType.Smece, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new Folder { Id = MarkoInboxId, UserId = MarkoId, Name = "Inbox", Type = FolderType.Inbox, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = MarkoSentId, UserId = MarkoId, Name = "Poslano", Type = FolderType.Poslano, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = MarkoFlaggedId, UserId = MarkoId, Name = "Oznaceno", Type = FolderType.Oznaceno, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Folder { Id = MarkoTrashId, UserId = MarkoId, Name = "Smece", Type = FolderType.Smece, CreatedAt = SeedDate, UpdatedAt = SeedDate });

        modelBuilder.Entity<Mail>().HasData(
            new Mail { Id = 1, SenderId = AnaId, Title = "Projekt", Text = "Bok Marko, jesi li poceo s projektom?", CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Mail { Id = 2, SenderId = MarkoId, Title = "Projekt", Text = "Jesam.", CreatedAt = SeedDate.AddHours(1), UpdatedAt = SeedDate.AddHours(1) },
            new Mail { Id = 3, SenderId = AnaId, Title = "Projekt", Text = "Super!", CreatedAt = SeedDate.AddHours(2), UpdatedAt = SeedDate.AddHours(2) },
            new Mail { Id = 4, SenderId = MarkoId, Title = "Projekt", Text = "javi kad zavrsis.", CreatedAt = SeedDate.AddHours(3), UpdatedAt = SeedDate.AddHours(3) },
            new Mail { Id = 5, SenderId = AnaId, Title = "Projekt", Text = "Gotovo je.", CreatedAt = SeedDate.AddHours(4), UpdatedAt = SeedDate.AddHours(4) },
            new Mail { Id = 6, SenderId = AdminId, Title = "Dobrodosli", Text = "Dobrodosli!", CreatedAt = SeedDate.AddHours(5), UpdatedAt = SeedDate.AddHours(5) },
            new Mail { Id = 7, SenderId = MarkoId, Title = "Kava?", Text = "U 5?", CreatedAt = SeedDate.AddHours(6), UpdatedAt = SeedDate.AddHours(6) },
            new Mail { Id = 8, SenderId = AnaId, Title = "Kava?", Text = "Moze", CreatedAt = SeedDate.AddHours(7), UpdatedAt = SeedDate.AddHours(7) },
            new Mail { Id = 9, SenderId = AdminId, Title = "Lozinka", Text = "Promijeni lozinku.", CreatedAt = SeedDate.AddHours(8), UpdatedAt = SeedDate.AddHours(8) },
            new Mail { Id = 10, SenderId = AnaId, Title = "Sastanak", Text = "Kad je sastanak?", CreatedAt = SeedDate.AddHours(9), UpdatedAt = SeedDate.AddHours(9) });

        modelBuilder.Entity<UserMail>().HasData(

            new UserMail { Id = 1, MailId = 1, UserId = AnaId, FolderId = AnaSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 2, MailId = 1, UserId = MarkoId, FolderId = MarkoInboxId, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new UserMail { Id = 3, MailId = 2, UserId = MarkoId, FolderId = MarkoSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 4, MailId = 2, UserId = AnaId, FolderId = AnaInboxId, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new UserMail { Id = 5, MailId = 3, UserId = AnaId, FolderId = AnaSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 6, MailId = 3, UserId = MarkoId, FolderId = MarkoInboxId, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new UserMail { Id = 7, MailId = 4, UserId = MarkoId, FolderId = MarkoSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 8, MailId = 4, UserId = AnaId, FolderId = AnaInboxId, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new UserMail { Id = 9, MailId = 5, UserId = AnaId, FolderId = AnaSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 10, MailId = 5, UserId = MarkoId, FolderId = MarkoInboxId, IsRead = false, CreatedAt = SeedDate, UpdatedAt = SeedDate },


            new UserMail { Id = 11, MailId = 6, UserId = AdminId, FolderId = AdminSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 12, MailId = 6, UserId = AnaId, FolderId = AnaInboxId, IsRead = true, IsFlagged = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 13, MailId = 6, UserId = MarkoId, FolderId = MarkoTrashId, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 14, MailId = 7, UserId = MarkoId, FolderId = MarkoSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 15, MailId = 7, UserId = AnaId, FolderId = AnaInboxId, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new UserMail { Id = 16, MailId = 8, UserId = AnaId, FolderId = AnaSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 17, MailId = 8, UserId = MarkoId, FolderId = MarkoInboxId, IsRead = false, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new UserMail { Id = 18, MailId = 9, UserId = AdminId, FolderId = AdminSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 19, MailId = 9, UserId = MarkoId, FolderId = MarkoInboxId, IsRead = false, IsFlagged = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },

            new UserMail { Id = 20, MailId = 10, UserId = AnaId, FolderId = AnaSentId, IsSender = true, IsRead = true, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new UserMail { Id = 21, MailId = 10, UserId = AdminId, FolderId = AdminInboxId, IsRead = false, CreatedAt = SeedDate, UpdatedAt = SeedDate });
    }
}