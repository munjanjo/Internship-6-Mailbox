using Mailbox.Data;
using Mailbox.Domain.Services;

namespace Mailbox.Presentation;

public static class FolderMenu
{
    public static void PrintFolderMails(User user, Folder folder, UserMailService userMailService)
    {
        Console.Clear();
        List<UserMail> userMails = userMailService.GetAllUserMails(folder, user);
        foreach (UserMail um in userMails)
        {
            Mail mail = um.Mail;
            string unread = um.IsRead ? " " : "*";
            System.Console.WriteLine($"{um.Id}-{mail.Sender.FirstName} {mail.Sender.LastName} - {mail.Title} - {mail.CreatedAt} {unread}");
        }
        System.Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
}