using Mailbox.Data;
using Mailbox.Domain.Services;

namespace Mailbox.Presentation;

public static class FolderMenu
{
    public static void PrintFolderMails(User user, Folder folder, UserMailService userMailService, MailService mailService, FolderService folderService)
    {
        while (true)
        {
            Console.Clear();
            List<UserMail> userMails = userMailService.GetAllUserMails(folder, user);
            foreach (UserMail um in userMails)
            {
                Mail mail = um.Mail;
                string unread = um.IsRead ? " " : "*";
                string person;

                if (folder.Type == FolderType.Poslano)
                {
                    List<User> receivers = userMailService.GetReceivers(mail);
                    person = string.Join(", ", receivers.Select(r => $"{r.FirstName} {r.LastName}"));
                }
                else
                {
                    person = $"{mail.Sender.FirstName} {mail.Sender.LastName}";
                }

                System.Console.WriteLine($"{um.Id} - {person} - {mail.Title} - {mail.CreatedAt.ToLocalTime():dd.MM.yyyy. HH:mm} {unread}");
            }

            System.Console.WriteLine("Unesi id maila kojem zelis pristupiti (0 za povratak): ");
            if (!int.TryParse(Console.ReadLine(), out int userMailId))
            {
                System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                System.Console.WriteLine("Pritisni bilo koju tipku...");
                Console.ReadKey();
                continue;
            }

            if (userMailId == 0)
            {
                return;
            }

            UserMail? userMail = userMails.FirstOrDefault(um => um.Id == userMailId);
            if (userMail == null)
            {
                System.Console.WriteLine("Ne postoji mail s tim id-em.");
                System.Console.WriteLine("Pritisni bilo koju tipku...");
                Console.ReadKey();
                continue;
            }

            MailView.PrintMail(user, folder, userMail, userMailService, mailService, folderService);
        }
    }

}