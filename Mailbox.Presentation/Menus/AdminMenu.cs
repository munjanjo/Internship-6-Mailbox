using Mailbox.Domain.Services;
using Mailbox.Data;
namespace Mailbox.Presentation;


public static class AdminMenu
{

    public static void Print(UserService userService, User user, StatsService statsService)
    {

        while (true)
        {
            Console.Clear();
            System.Console.WriteLine("Odaberi jednu od opcija:");
            System.Console.WriteLine("1) Brisanje korisnika\n2) Uredivanje emaila\n3) Promjena role\n4) Statistika\n5) Povratak");
            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                    PrintAllUsers(userService);
                    PickUserToDelete(userService, user);
                    break;
                case 2:
                    PrintAllUsers(userService);
                    PickUserToChangeEmail(userService);
                    break;
                case 3:
                    PrintAllUsers(userService);
                    PickUserToDemoteOrPromote(userService, user);
                    break;
                case 4:
                    StatsMenu.Print(statsService);
                    break;
                case 5:
                    System.Console.WriteLine("Povratak.");
                    return;
                default:
                    System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
            }
        }
    }
    private static void PickUserToDelete(UserService userService, User user)
    {

        System.Console.Write("Unesi id korisinka kojeg zelis izbrisati(0 za povratak): ");
        int.TryParse(Console.ReadLine(), out int userId);
        if (userId == 0)
            return;
        System.Console.WriteLine(userService.DeleteUserById(userId, user));
        System.Console.WriteLine("Pristisni bilo koju tipku...");
        Console.ReadKey();
    }
    private static void PrintAllUsers(UserService userService)
    {
        Console.Clear();
        List<User>? allUsers = userService.GetAllUsers();
        if (allUsers == null || allUsers.Count == 0)
        {
            System.Console.WriteLine("Nema niti jedan korisnik!");
            return;
        }
        foreach (var user in allUsers)
        {
            System.Console.WriteLine($"{user.Id}) {user.FirstName} {user.LastName} <{user.Email}> {user.Role}");
        }
    }
    private static void PickUserToChangeEmail(UserService userService)
    {
        System.Console.Write("Unesi id korisinka kojem zelis promjeniti email (0 za povratak): ");
        int.TryParse(Console.ReadLine(), out int userId);
        if (userId == 0)
            return;
        User? user = userService.GetUserById(userId);
        if (user == null)
        {
            System.Console.WriteLine("Ne postoji korisnik s tim id.");
            System.Console.WriteLine("Pristisni bilo koju tipku...");
            Console.ReadKey();
            return;
        }
        System.Console.Write("Unesi novi email: ");
        string email = Console.ReadLine() ?? "";
        System.Console.WriteLine(userService.ChangeEmail(user, email));
        System.Console.WriteLine("Pristisni bilo koju tipku...");
        Console.ReadKey();
    }
    private static void PickUserToDemoteOrPromote(UserService userService, User currentUser)
    {
        System.Console.Write("Unesi id korisinka kojem zelis promjeniti rolu(0 za povratak): ");
        int.TryParse(Console.ReadLine(), out int userId);
        if (userId == 0)
            return;
        if (userId == currentUser.Id)
        {
            System.Console.WriteLine("Ne mozes promijeniti vlastitu rolu!");
            System.Console.WriteLine("Pristisni bilo koju tipku...");
            Console.ReadKey();
            return;
        }
        User? user = userService.GetUserById(userId);
        if (user == null)
        {
            System.Console.WriteLine("Ne postoji korisnik s tim id.");
            System.Console.WriteLine("Pristisni bilo koju tipku...");
            Console.ReadKey();
            return;
        }
        System.Console.WriteLine(userService.ChangeRole(user));
        System.Console.WriteLine("Pristisni bilo koju tipku...");
        Console.ReadKey();
    }
}