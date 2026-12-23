namespace Mailbox.Presentation;

using Mailbox.Data;
using Mailbox.Domain.Services;

public static class MainMenu
{
    public static void Print(User user, FolderService folderService, UserMailService userMailService, MailService mailService)
    {
        while (true)
        {
            Console.Clear();
            System.Console.WriteLine($"Prijavljen: {user.FirstName} {user.LastName}");
            System.Console.WriteLine("Odaberi jednu od opcija:");
            System.Console.WriteLine("1) Moji mailovi");
            System.Console.WriteLine("2) Novi mail");
            System.Console.WriteLine("3) Postavke profila");
            System.Console.WriteLine("4) Odjava");
            if (user.Role == UserRole.Admin)
            {
                System.Console.WriteLine("5) Upravljanje korisnicima");
            }
            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                    MailMenu.Print(user, folderService, userMailService, mailService);
                    break;
                case 2:
                    MailMenu.PrintNewMailMenu(user, userMailService, mailService);
                    break;
                case 3:
                    break;
                case 4:
                    System.Console.WriteLine("Korisnik uspjesno odjavljen.");
                    System.Console.WriteLine("Pritisni bilo koju tipku...");
                    Console.ReadKey();
                    return;
                case 5 when user.Role == UserRole.Admin:
                    break;
                default:
                    System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                    System.Console.WriteLine("Pritisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}