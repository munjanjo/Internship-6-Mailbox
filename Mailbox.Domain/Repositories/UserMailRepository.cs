using Mailbox.Data;

namespace Mailbox.Domain.Repositories;

public class UserMailRepository(MailboxDbContext dbContext)
{
    public int CountMailsInFolder(int folderId)
    {
        return dbContext.UserMails.Count(um => um.FolderId == folderId && !um.IsDeleted);
    }
    public int CountUnreadMailsInFolder(int folderId)
    {
        return dbContext.UserMails.Count(um => um.FolderId == folderId && !um.IsDeleted && !um.IsRead);
    }
    public int CountFlaggedMails(int userId)
    {
        return dbContext.UserMails.Count(um => um.UserId == userId && !um.IsDeleted && um.IsFlagged);
    }

}