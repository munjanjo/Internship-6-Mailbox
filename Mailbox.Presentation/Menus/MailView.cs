namespace Mailbox.Presentation;

using System.Text;
using Mailbox.Data;
using Mailbox.Domain.Services;

public static class MailView
{
    public static void PrintMail(User user, Folder folder, UserMail userMail, UserMailService userMailService, MailService mailService)
    {
        Console.Clear();
        Mail mail = userMail.Mail;
        userMailService.MarkAsRead(userMail);
        List<User> receivers = userMailService.GetReceivers(mail);
        StringBuilder people = new StringBuilder();
        foreach (var p in receivers)
        {
            people.Append($"{p.FirstName} {p.LastName} <{p.Email}> ");
        }
        System.Console.WriteLine($"Posiljatelj:{mail.Sender.FirstName} {mail.Sender.LastName} <{mail.Sender.Email}>\n{(receivers.Count == 1 ? "Primatelj: " : "Primatelji: ")} {people}\nPoslano u: {mail.CreatedAt} \n{mail.Title} \n{mail.Text}\n");
        PrintMailOptions(mailService, user, mail.Sender, mail, userMail, userMailService);
    }
    public static void PrintMailOptions(MailService mailService, User sender, User receiver, Mail receivedMail, UserMail userMail, UserMailService userMailService)
    {
        while (true)
        {
            System.Console.WriteLine("Odaberi jednu od opcija:");
            System.Console.WriteLine("1) Odgovori");
            System.Console.WriteLine("2) Oznaci/Ukloni oznaku");
            System.Console.WriteLine("3) Premjesti u mapu");
            System.Console.WriteLine("4) Izbrisi");
            System.Console.WriteLine("5) Povratak");
            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                    ReplyToMail(mailService, sender, receiver, receivedMail);
                    return;
                case 2:
                    System.Console.WriteLine(userMailService.FlagOrUnflagUserMail(userMail));
                    System.Console.WriteLine("Pritisni bilo koju tipku...");
                    Console.ReadKey();
                    return;
                case 3:
                    break;
                case 4:
                    break;
                case 5:
                    return;
                default:
                    System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                    System.Console.WriteLine("Pritisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
            }
        }
    }
    public static void ReplyToMail(MailService mailService, User sender, User receiver, Mail receivedMail)
    {
        if (receiver.Id == sender.Id)
        {
            System.Console.WriteLine("Ne mozes odgovoriti na vlastiti mail!");
            System.Console.WriteLine("Pritisni bilo koju tipku...");
            Console.ReadKey();
            return;
        }
        string title = receivedMail.Title;
        title = "Re: " + title;
        List<string> lines = new List<string>();
        System.Console.WriteLine("Unesi text(prazan red zaustavlja unos):");
        while (true)
        {

            string line = Console.ReadLine() ?? "";
            if (line == "/exit")
                return;
            if (line == "")
                break;
            lines.Add(line);
        }
        string text = string.Join("\n", lines);
        string message = mailService.SendMail(sender.Id, [receiver.Email], title, text);
        System.Console.WriteLine(message);
        System.Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
}
