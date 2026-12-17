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
}