namespace Mailbox.Presentation;

using Mailbox.Data;
using Mailbox.Domain.Services;
public static class AuthMenu
{

    public static void Print(AuthService authService)
    {
        Console.Clear();
        while (true)
        {
            System.Console.WriteLine("Odaberi jednu od opcija:");
            System.Console.WriteLine("1) Login");
            System.Console.WriteLine("2) Register");
            System.Console.WriteLine("3) Exit");
            int.TryParse(Console.ReadLine(), out int choice);
            if (choice == 1)
            {
                Console.Write("Email: ");
                string email = Console.ReadLine() ?? "";
                Console.Write("Lozinka: ");
                string password = Console.ReadLine() ?? "";
                User? user = authService.Login(email, password);
                if (user != null)
                {
                    System.Console.WriteLine("Prijava je uspjesna!");
                }
                else
                {
                    System.Console.WriteLine("Pogresan mail ili lozinka!(Pricekaj 30s)");
                    Thread.Sleep(30000);
                }
                System.Console.WriteLine("Pristisni bilo koju tipku...");
                Console.ReadKey();

            }
            else if (choice == 2)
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
                string? error = authService.Register(firstName, lastName, email, password, confirmPassword);
                if (error != null)
                {
                    System.Console.WriteLine(error);
                }
                else
                {
                    System.Console.WriteLine("Registracija uspjesna!");
                }
                System.Console.WriteLine("Pristisni bilo koju tipku...");
                Console.ReadKey();

            }
            else if (choice == 3)
            {
                break;
            }
            else
            {
                System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
            }
        }
    }
}