
using Mailbox.Data;
using Mailbox.Domain.Repositories;
using BC = BCrypt.Net.BCrypt;

namespace Mailbox.Domain.Services;

public class AuthService(UserRepository userRepository)
{
    public User? Login(string email, string password)
    {
        User? user = userRepository.GetUserByEmail(email);
        if (user == null)
        {
            return null;
        }

        if (BC.Verify(password, user.PasswordHash))
        {
            return user;
        }
        return null;
    }
    public string? Register(string firstName, string lastName, string email, string password, string confirmPassword)
    {
        if (userRepository.GetUserByEmail(email) != null)
            return "Korisnik s tim emailom već postoji!";
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            return "Ime i prezime nesmiju biti prazni";
        }
        if (!IsValidEmail(email))
        {
            return "Email nije u ispravnom formatu!";
        }
        if (firstName.Length > 30 || lastName.Length > 30)
            return "Ime i prezime ne smiju biti dulji od 30 znakova!";
        if (email.Length > 100)
            return "Email ne smije biti duzi od 100 znakova!";
        if (password != confirmPassword)
        {
            return "Lozinke nisu jednake";
        }
        if (password.Length < 8 || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            return "Lozinka mora biti najmanje 8 znakova duljine, te najmanje 1 slovo i 1 broj!";
        }
        User user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email.ToLower(),
            PasswordHash = BC.HashPassword(password),
            Folders = [
                new Folder { Name = "Inbox", Type = FolderType.Inbox },
                new Folder { Name = "Poslano", Type = FolderType.Poslano },
                new Folder { Name = "Oznaceno", Type = FolderType.Oznaceno },
                new Folder { Name = "Smece", Type = FolderType.Smece }
            ]
        };
        userRepository.Add(user);
        return null;

    }
    public static bool IsValidEmail(string email)
    {
        string[] parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length < 1)
            return false;

        string domain = parts[1];
        int dot = domain.LastIndexOf('.');
        if (dot == -1)
            return false;

        string name = domain.Substring(0, dot);
        string ending = domain.Substring(dot + 1);

        return name.Length >= 2 && ending.Length >= 3;
    }
}