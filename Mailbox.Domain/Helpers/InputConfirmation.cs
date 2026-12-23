namespace Mailbox.Domain.Helpers;

public static class InputHelper
{
    public static bool Confirm(string message)
    {
        while (true)
        {
            System.Console.Write($"{message} (y/n)?: ");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "y")
                return true;
            else
                return false;

        }
    }
}