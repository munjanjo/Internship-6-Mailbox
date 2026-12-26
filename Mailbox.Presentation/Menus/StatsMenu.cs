using Mailbox.Data;
using Mailbox.Domain.Services;

namespace Mailbox.Presentation;

public class StatsMenu
{
    public static void Print(StatsService statsService)
    {
        while (true)
        {
            Console.Clear();
            System.Console.WriteLine("1) broj registriranih korisnika po rolama (korisnik/admin) \n2) broj poslanih mailova\n3) prosječni broj poslanih mailova po korisniku\n4) top 3 korisnika po broju poslanih mailova\n5) top 3 korisnika s najviše primljenih mailova\n6) Povratak");
            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                    Console.Clear();
                    System.Console.WriteLine(statsService.CountUsersByRole(UserRole.Admin));
                    System.Console.WriteLine();
                    System.Console.WriteLine(statsService.CountUsersByRole(UserRole.User));
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    System.Console.WriteLine(statsService.CountSentMails());
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Clear();
                    System.Console.WriteLine(statsService.CountAverageMailsPerUser());
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    PrintTop("Danas:", statsService.TopSenders(statsService.TodayStart()));
                    PrintTop("Ovaj mjesec:", statsService.TopSenders(statsService.MonthStart()));
                    PrintTop("Ukupno:", statsService.TopSenders(statsService.AllTimeStart()));
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
                case 5:
                    Console.Clear();
                    PrintTop("Danas:", statsService.TopReceivers(statsService.TodayStart()));
                    PrintTop("Ovaj mjesec:", statsService.TopReceivers(statsService.MonthStart()));
                    PrintTop("Ukupno:", statsService.TopReceivers(statsService.AllTimeStart()));
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
                case 6:
                    return;
                default:
                    System.Console.WriteLine("Krivi unos! Pokusaj ponovo.");
                    System.Console.WriteLine("Pristisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
            }
        }
    }
    private static void PrintTop(string title, List<UserCount> users)
    {
        System.Console.WriteLine(title);
        if (users.Count == 0)
        {
            System.Console.WriteLine("Nema podataka.");
            return;
        }
        for (int i = 0; i < users.Count; i++)
        {
            System.Console.WriteLine($"  {i + 1}. {users[i].Name} ({users[i].Count})");
        }
    }
}