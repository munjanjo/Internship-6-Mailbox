namespace Mailbox.Presentation;

using Mailbox.Domain.Services;
using Mailbox.Data;
public static class MailMenu
{

    public static void Print(User user, FolderService folderService)
    {
        Console.Clear();
        System.Console.WriteLine("Odaberi kojoj mapi zelis pristupiti.");
        List<Folder> folders = folderService.GetFolders(user.Id);
        for (int i = 0; i < folders.Count(); i++)
        {
            System.Console.WriteLine($"{i + 1}) {folders[i].Name}");
        }
        System.Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
}
