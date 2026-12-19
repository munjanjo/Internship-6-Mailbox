namespace Mailbox.Presentation;

using Mailbox.Domain.Services;
using Mailbox.Data;
public static class MailMenu
{

    public static void Print(User user, FolderService folderService, UserMailService userMailService)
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
                        FolderMenu.PrintFolderMails(user, folders[choice - 1], userMailService);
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
        System.Console.WriteLine("Dostupne komande:");
        System.Console.WriteLine("stvori mapu 'ime mape'");
        System.Console.WriteLine("izbrisi mapu 'ime mape'");
        System.Console.Write("> ");
        string message = folderService.ReadCommandAndExecute(Console.ReadLine(), user.Id);
        System.Console.WriteLine(message);
    }
}