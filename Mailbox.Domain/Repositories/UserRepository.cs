using Mailbox.Data;
namespace Mailbox.Domain.Repositories;

public class UserRepository(MailboxDbContext dbContext)
{
    public User? GetUserByEmail(string email)
    {
        return dbContext.Users.FirstOrDefault(u => u.Email == email.ToLower());
    }
    public void Add(User user)
    {
        dbContext.Users.Add(user);
        dbContext.SaveChanges();
    }
}