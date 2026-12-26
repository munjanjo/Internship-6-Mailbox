using Mailbox.Data;

namespace Mailbox.Domain.Repositories;

public class StatsRepository(MailboxDbContext dbContext)
{
    public int GetNumberOfUsersByRole(UserRole userRole, DateTime from)
    {
        return dbContext.Users.Count(u => u.Role == userRole && u.CreatedAt >= from);
    }
    public int CountSentMails(DateTime from)
    {
        return dbContext.UserMails.Count(um => um.IsSender && um.Mail.CreatedAt >= from);
    }
    public int CountAllUsers()
    {
        return dbContext.Users.Count();
    }
    public List<UserCount> TopSenders(DateTime from)
    {
        return dbContext.UserMails
            .Where(um => um.IsSender && um.Mail.CreatedAt >= from)
            .GroupBy(um => new { um.User.FirstName, um.User.LastName })
            .Select(g => new UserCount
            {
                Name = g.Key.FirstName + " " + g.Key.LastName,
                Count = g.Count()
            })
            .OrderByDescending(uc => uc.Count)
            .Take(3)
            .ToList();
    }
    public List<UserCount> TopReceivers(DateTime from)
    {
        return dbContext.UserMails
            .Where(um => !um.IsSender && um.Mail.CreatedAt >= from)
            .GroupBy(um => new { um.User.FirstName, um.User.LastName })
            .Select(g => new UserCount
            {
                Name = g.Key.FirstName + " " + g.Key.LastName,
                Count = g.Count()
            })
            .OrderByDescending(uc => uc.Count)
            .Take(3)
            .ToList();
    }
}