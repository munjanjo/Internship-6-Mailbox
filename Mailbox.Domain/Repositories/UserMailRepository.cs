using Mailbox.Data;
using Microsoft.EntityFrameworkCore;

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
    public List<UserMail> GetUserMails(int folderId, int userId)
    {
        return dbContext.UserMails
        .Include(um => um.Mail)
            .ThenInclude(m => m.Sender)
        .Include(um => um.Mail)
            .ThenInclude(m => m.UserMails)
            .ThenInclude(copy => copy.User)
        .Where(um => um.UserId == userId && um.FolderId == folderId && !um.IsDeleted)
        .OrderByDescending(um => um.Mail.CreatedAt)
        .ToList();
    }
    public List<UserMail> GetFlaggedUserMails(int userId)
    {
        return dbContext.UserMails
        .Include(um => um.Mail)
            .ThenInclude(m => m.Sender)
        .Include(um => um.Mail)
            .ThenInclude(m => m.UserMails)
            .ThenInclude(copy => copy.User)
        .Where(um => um.UserId == userId && !um.IsDeleted && um.IsFlagged)
        .OrderByDescending(um => um.Mail.CreatedAt)
        .ToList();
    }
    public UserMail? GetUserMail(int userMailId, int userId)
    {
        return dbContext.UserMails.FirstOrDefault(um => um.Id == userMailId && um.UserId == userId);
    }
    public void MarkAsRead(UserMail userMail)
    {
        userMail.IsRead = true;
        dbContext.SaveChanges();
    }
    public void UnflagUserMail(UserMail userMail)
    {
        userMail.IsFlagged = false;
        dbContext.SaveChanges();
    }
    public void FlagUserMail(UserMail userMail)
    {
        userMail.IsFlagged = true;
        dbContext.SaveChanges();
    }
    public void DeleteUserMail(UserMail userMail)
    {
        userMail.IsDeleted = true;
        dbContext.SaveChanges();
    }
    public void MoveToTrash(UserMail userMail, int trashFolderId)
    {
        userMail.FolderId = trashFolderId;
        dbContext.SaveChanges();
    }


}