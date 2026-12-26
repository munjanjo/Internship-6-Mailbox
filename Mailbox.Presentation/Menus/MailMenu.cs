namespace Mailbox.Presentation;

using Mailbox.Domain.Services;
using Mailbox.Data;
public static class MailMenu
{

    public static void Print(User user, FolderService folderService, UserMailService userMailService, MailService mailService)
    {
        while (true)
        {
            Console.Clear();
            System.Console.WriteLine("Odaberi kojoj mapi zelis pristupiti.");
            List<Folder> folders = folderService.GetFolders(user.Id);
            for (int i = 0; i < folders.Count(); i++)
            {
                if (folders[i].Type == FolderType.Inbox)
                {
                    System.Console.WriteLine($"{i + 1}) {folders[i].Name} ({userMailService.CountMails(folders[i])} mailova, {userMailService.CountUnreadMails(folders[i])} neprocitana)");
                }
                else
                {
                    System.Console.WriteLine($"{i + 1}) {folders[i].Name} ({userMailService.CountMails(folders[i])} mailova)");
                }
            }
            System.Console.WriteLine("k) Komande");
            System.Console.WriteLine("0) Povratak");

            string input = Console.ReadLine() ?? "";
            switch (input)
            {
                case "0":
                    return;
                case "k":
                    CommandWindow(user, folderService);
                    System.Console.WriteLine("Pritisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
                default:
                    if (int.TryParse(input, out int choice) && choice >= 1 && choice <= folders.Count)
                    {
                        FolderMenu.PrintFolderMails(user, folders[choice - 1], userMailService, mailService, folderService);
                    }
                    else
                    {
                        System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                        System.Console.WriteLine("Pritisni bilo koju tipku...");
                        Console.ReadKey();
                    }
                    break;
            }
        }
    }
    public static void CommandWindow(User user, FolderService folderService)
    {
        Console.Clear();
        System.Console.WriteLine("Dostupne komande:");
        System.Console.WriteLine("stvori mapu 'ime mape'");
        System.Console.WriteLine("izbrisi mapu 'ime mape'");
        System.Console.WriteLine("0 za odustajanje");
        System.Console.Write("> ");
        string message = folderService.ReadCommandAndExecute(Console.ReadLine(), user.Id);
        System.Console.WriteLine(message);
    }
    public static void PrintNewMailMenu(User user, UserMailService userMailService, MailService mailService)
    {
        Console.Clear();
        System.Console.WriteLine("Za izlaz u bilo kojem trenutku upisi \"/exit\"");
        string? emailInput = null;
        while (emailInput == null)
        {
            System.Console.WriteLine("Unesi posiljatelja (ako ih je vise odvoji zarezom (,)): ");
            emailInput = Console.ReadLine();
        }
        if (emailInput == "/exit")
            return;
        List<string> emails = emailInput
        .Split(',')
        .Select(e => e.Trim().ToLower())
        .Where(e => e != "")
        .ToList();
        string? title = null;
        while (title == null)
        {
            System.Console.WriteLine("Unesi naslov:");
            title = Console.ReadLine();
        }
        if (title == "/exit")
            return;
        List<string> lines = new List<string>();
        System.Console.WriteLine("Unesi text(prazan redzaustavlja unos):");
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

        string message = mailService.SendMail(user.Id, emails, title, text);

        System.Console.WriteLine(message);

        System.Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
}