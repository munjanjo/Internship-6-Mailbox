namespace Mailbox.Presentation;

using Mailbox.Data;
using Mailbox.Domain.Services;
using Mailbox.Domain.Helpers;
public static class AuthMenu
{

    public static void Print(AuthService authService, FolderService folderService,
    UserMailService userMailService, MailService mailService, UserService userService, StatsService statsService)
    {

        while (true)
        {
            Console.Clear();
            System.Console.WriteLine("Odaberi jednu od opcija:");
            System.Console.WriteLine("1) Login");
            System.Console.WriteLine("2) Register");
            System.Console.WriteLine("3) Exit");
            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                    Login(authService, folderService, userMailService, mailService, userService, statsService);
                    break;
                case 2:
                    Register(authService);
                    break;
                case 3:
                    System.Console.WriteLine("Izlaz iz aplikacije.");
                    return;
                default:
                    System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static void Login(AuthService authService, FolderService folderService, UserMailService userMailService, MailService mailService, UserService userService, StatsService statsService)
    {
        while (true)
        {
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";
            if (email == "")
            {
                return;
            }
            Console.Write("Lozinka: ");
            string password = Console.ReadLine() ?? "";
            User? user = authService.Login(email, password);
            if (user != null)
            {
                System.Console.WriteLine("Prijava je uspjesna!");
                System.Console.WriteLine("Pristisni bilo koju tipku...");
                Console.ReadKey();
                MainMenu.Print(user, folderService, userMailService, mailService, userService, statsService);
                return;
            }
            else
            {
                System.Console.WriteLine("Pogresan mail ili lozinka!(Pricekaj 30s)");
                Thread.Sleep(30000);
            }
            System.Console.WriteLine("Pristisni bilo koju tipku...");
            Console.ReadKey();
        }
    }

    private static void Register(AuthService authService)
    {
        Console.Write("Ime: ");
        string firstName = Console.ReadLine() ?? "";
        Console.Write("Prezime: ");
        string lastName = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Lozinka: ");
        string password = Console.ReadLine() ?? "";
        Console.Write("Potvrdi lozinku: ");
        string confirmPassword = Console.ReadLine() ?? "";
        string captcha = CaptchaGenerator.Generate();
        System.Console.WriteLine($"Rijesi captcha (prepisi u konzoli) {captcha}");
        string captchaInput = Console.ReadLine() ?? "";
        if (captcha != captchaInput)
        {
            System.Console.WriteLine("Captcha je krivo prepisana!");
            System.Console.WriteLine("Registracija nije uspjela!");
            System.Console.WriteLine("Pristisni bilo koju tipku...");
            Console.ReadKey();
            return;
        }
        string? error = authService.Register(firstName, lastName, email, password, confirmPassword);
        if (error != null)
        {
            System.Console.WriteLine(error);
            System.Console.WriteLine("Registracija nije uspjela!");
        }
        else
        {
            System.Console.WriteLine("Registracija uspjesna!");
        }
        System.Console.WriteLine("Pristisni bilo koju tipku...");
        Console.ReadKey();
    }
}