using Mailbox.Data;
using Mailbox.Domain.Factories;
using Mailbox.Domain.Repositories;

namespace Mailbox.Domain.Services;

public class UserMailService(UserMailRepository userMailRepository)
{
    public int CountMails(Folder folder)
    {
        if (folder.Type == FolderType.Oznaceno)
        {
            return userMailRepository.CountFlaggedMails(folder.UserId);
        }
        else
            return userMailRepository.CountMailsInFolder(folder.Id);
    }
    public int CountUnreadMails(Folder folder)
    {
        return userMailRepository.CountUnreadMailsInFolder(folder.Id);
    }
    public List<UserMail> GetAllUserMails(Folder folder, User user)
    {
        if (folder.Type == FolderType.Oznaceno)
            return userMailRepository.GetFlaggedUserMails(user.Id);
        else
            return userMailRepository.GetUserMails(folder.Id, user.Id);
    }
    public List<User> GetReceivers(Mail mail)
    {
        return mail.UserMails
            .Where(um => !um.IsSender)
            .Select(um => um.User)
            .ToList();
    }
    public UserMail? GetUserMail(int userMailId, int userId)
    {
        return userMailRepository.GetUserMail(userMailId, userId);
    }
    public void MarkAsRead(UserMail userMail)
    {
        userMailRepository.MarkAsRead(userMail);
    }
    public string FlagOrUnflagUserMail(UserMail userMail)
    {
        if (userMail.IsFlagged)
        {
            userMailRepository.UnflagUserMail(userMail);
            return "Oznaka uklonjena.";
        }

        else
        {
            userMailRepository.FlagUserMail(userMail);
            return "Oznaceno.";
        }
    }
}