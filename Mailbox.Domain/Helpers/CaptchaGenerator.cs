namespace Mailbox.Domain.Helpers;

public static class CaptchaGenerator
{
    private const string Letters = "abcdefghijklmnopqrstuvwxyz";
    private const string Digits = "0123456789";
    private const string Special = "!@#$%&*?";
    private const string All = Letters + Digits + Special;

    public static string Generate()
    {
        char[] captcha =
        [
            PickFrom(Letters),
            PickFrom(Digits),
            PickFrom(Special),
            PickFrom(All),
            PickFrom(All)
        ];

        Random.Shared.Shuffle(captcha);
        return new string(captcha);
    }

    private static char PickFrom(string characters)
    {
        return characters[Random.Shared.Next(characters.Length)];
    }
}