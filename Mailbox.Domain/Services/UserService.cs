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
    public string ChangeEmail(User user, string email)
    {
        email = email.Trim().ToLower();
        if (email == user.Email)
            return "Ne mozes promjeniti u isti email.";
        if (!AuthService.IsValidEmail(email))
            return "Email nije u ispravnom formatu!";
        if (userRepository.GetUserByEmail(email) != null)
            return "Korisnik s tim emailom već postoji!";
        if (email.Length > 100)
            return "Email ne smije biti duzi od 100 znakova!";
        if (InputHelper.Confirm($"Jeste li sigurni da zelite promjeniti email u {email}"))
        {
            userRepository.ChangeEmail(user, email);
            return "Email uspjesno promjenjen!";
        }
        return "Korisnik odustao.";
    }
    public List<User>? GetAllUsers()
    {
        return userRepository.GetAllUsers();
    }
    public string DeleteUserById(int userId, User currentUser)
    {
        if (currentUser.Id == userId)
        {
            return "Ne mozes obrisati sam sebe (admina)";
        }
        User? user = userRepository.GetUserById(userId);
        if (user == null)
            return "Ne postoji korisnik s tim ID.";
        if (InputHelper.Confirm($"Zelis li zauvijek obrisati korsinika {user.FirstName} {user.LastName} <{user.Email}>"))
        {
            userRepository.DeleteUser(user);
            return "Korisnik uspjesno obrisan";
        }
        return "Korisnik odustao";
    }
    public User? GetUserById(int userId)
    {
        return userRepository.GetUserById(userId);
    }
    public string ChangeRole(User user)
    {
        if (user.Role == UserRole.Admin)
        {
            if (InputHelper.Confirm($"Jeste li sigurni da zelite maknuti admina korisniku {user.FirstName} {user.LastName}"))
            {
                userRepository.ChangeRole(user, UserRole.User);
                return "Korisnik uspjesno degradiran.";
            }
            return "Korisnik odustao.";
        }
        else
        {
            if (InputHelper.Confirm($"Jeste li sigurni da zelite dati admina korisniku {user.FirstName} {user.LastName}"))
            {
                userRepository.ChangeRole(user, UserRole.Admin);
                return "Korisnik uspjesno promoviran.";
            }
            return "Korisnik odustao.";
        }
    }
}