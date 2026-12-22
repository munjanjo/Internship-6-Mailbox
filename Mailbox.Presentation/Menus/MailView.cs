namespace Mailbox.Presentation;

using System.Text;
using Mailbox.Data;
using Mailbox.Domain.Services;

public static class MailView
{
    public static void PrintMail(User user, Folder folder, UserMail userMail, UserMailService userMailService)
    {
        Mail mail = userMail.Mail;
        userMailService.MarkAsRead(userMail);
        List<User> receivers = userMailService.GetReceivers(mail);
        StringBuilder people = new StringBuilder();
        foreach (var p in receivers)
        {
            people.Append($"{p.FirstName} {p.LastName} <{p.Email}> ");
        }
        System.Console.WriteLine($"Posiljatelj:{mail.Sender.FirstName} {mail.Sender.LastName} <{mail.Sender.Email}>\n{(receivers.Count == 1 ? "Primatelj: " : "Primatelji: ")} {people}\nPoslano u: {mail.CreatedAt} \n{mail.Title} \n{mail.Text}");
        System.Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
}