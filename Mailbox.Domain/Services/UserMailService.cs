using Mailbox.Data;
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
}