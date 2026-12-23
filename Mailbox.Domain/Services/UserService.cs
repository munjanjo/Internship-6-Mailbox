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
}