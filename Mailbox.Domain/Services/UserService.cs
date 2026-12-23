using Mailbox.Data;
using Mailbox.Domain.Helpers;
using Mailbox.Domain.Repositories;

namespace Mailbox.Domain.Services;

public class UserService(UserRepository userRepository)
{
    public string ChangeFirstNameAndLastName(User user, string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return "Ime i prezime ne smiju biti prazni!";
        if (firstName.Length > 30 || lastName.Length > 30)
            return "Ime i prezime ne smiju biti dulji od 30 znakova!";
        if (InputHelper.Confirm($"Zelite li promjeniti ime i prezime u {firstName} {lastName}"))
        {
            userRepository.ChangeFirstNameAndLastName(user, firstName, lastName);
            return "Ime i prezime uspjesno promjenjeni!";
        }
        return "Korisnik odustao.";


    }
    public string ChangePassword(User user, string password, string confirmPassword)
    {
        if (password != confirmPassword)
        {
            return "Lozinke nisu jednake";
        }
        if (password.Length < 8 || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            return "Lozinka mora biti najmanje 8 znakova duljine, te najmanje 1 slovo i 1 broj!";
        }
        if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return "Ne mozes promjeniti u istu lozinku";
        }
        string hashPassword = BCrypt.Net.BCrypt.HashPassword(password);
        if (InputHelper.Confirm($"Jeste li sigurni da zelite promjeniti lozinku"))
        {
            userRepository.ChangePassword(user, hashPassword);
            return "Lozinka uspjesno promjenjena!";
        }
        return "Korisnik odustao.";
    }
}