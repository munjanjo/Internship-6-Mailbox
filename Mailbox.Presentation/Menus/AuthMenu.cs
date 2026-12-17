namespace Mailbox.Presentation;

public static class AuthMenu
{
    public static void Print()
    {
        Console.Clear();
        while (true)
        {
            System.Console.WriteLine("Odaberi jednu od opcija:");
            System.Console.WriteLine("1) Login");
            System.Console.WriteLine("2) Signup");
            System.Console.WriteLine("3) Exit");
            int.TryParse(Console.ReadLine(), out int choice);
            if (choice == 1)
            {
                System.Console.WriteLine("Pristisni bilo koju tipku...");
                Console.ReadKey();

            }
            else if (choice == 2)
            {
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