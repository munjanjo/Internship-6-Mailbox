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
    public void ChangeFirstNameAndLastName(User user, string firstName, string lastName)
    {
        user.FirstName = firstName;
        user.LastName = lastName;
        dbContext.Users.Update(user);
        dbContext.SaveChanges();
    }
    public void ChangePassword(User user, string hashPassword)
    {
        user.PasswordHash = hashPassword;
        dbContext.Users.Update(user);
        dbContext.SaveChanges();
    }
    public void ChangeEmail(User user, string email)
    {
        user.Email = email;
        dbContext.Users.Update(user);
        dbContext.SaveChanges();
    }
    public List<User>? GetAllUsers()
    {
        return dbContext.Users.OrderBy(u => u.Email).ToList();
    }
    public User? GetUserById(int userId)
    {
        return dbContext.Users.FirstOrDefault(u => u.Id == userId);
    }
    public void DeleteUser(User user)
    {
        dbContext.Users.Remove(user);
        dbContext.SaveChanges();
    }
    public void ChangeRole(User user, UserRole userRole)
    {
        user.Role = userRole;
        dbContext.Users.Update(user);
        dbContext.SaveChanges();
    }
}