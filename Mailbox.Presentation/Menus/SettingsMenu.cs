using Mailbox.Data;
using Mailbox.Domain.Services;

namespace Mailbox.Presentation;

public static class SettingsMenu
{
    public static void Print(User user, UserService userService)
    {
        while (true)
        {
            Console.Clear();
            System.Console.WriteLine("Odaberi jednu od opcija:\n1)Promjeni ime i prezime\n2)Promjeni lozinku\n3)Promjeni email\n4)Korak unazad");
            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                    Console.Write("Ime: ");
                    string firstName = Console.ReadLine() ?? "";
                    if (firstName == "")
                        return;
                    Console.Write("Prezime: ");
                    string lastName = Console.ReadLine() ?? "";
                    if (lastName == "")
                        return;
                    System.Console.WriteLine(userService.ChangeFirstNameAndLastName(user, firstName, lastName));
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    return;
                case 2:
                    Console.Write("Nova lozinka: ");
                    string password = Console.ReadLine() ?? "";
                    if (password == "")
                        return;
                    Console.Write("Potvrdi novu lozinku: ");
                    string confirmPassword = Console.ReadLine() ?? "";
                    if (confirmPassword == "")
                        return;
                    System.Console.WriteLine(userService.ChangePassword(user, password, confirmPassword));
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    return;
                case 3:
                    Console.Write("Novi email: ");
                    string email = Console.ReadLine() ?? "";
                    if (email == "")
                        return;
                    System.Console.WriteLine(userService.ChangeEmail(user, email));
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    return;
                case 4:
                    return;
                default:
                    System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}