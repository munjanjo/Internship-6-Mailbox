using Mailbox.Data;

namespace Mailbox.Domain.Repositories;

public class FolderRepository(MailboxDbContext dbContext)
{
    public List<Folder> GetFoldersByUserId(int userId)
    {
        return dbContext.Folders.Where(f => f.UserId == userId).OrderBy(f => f.Type).ThenBy(f => f.Name).ToList();
    }
    public void Add(Folder folder)
    {
        dbContext.Folders.Add(folder);
        dbContext.SaveChanges();
    }
    public void DeleteFolder(Folder folder, Folder trash)
    {
        List<UserMail> mails = dbContext.UserMails.Where(um => um.FolderId == folder.Id).ToList();
        foreach (UserMail mail in mails)
        {
            mail.FolderId = trash.Id;
        }

        dbContext.Folders.Remove(folder);
        dbContext.SaveChanges();
    }
    public Folder? FindFolderByUserIdAndFolderName(int userId, string folderName)
    {
        return dbContext.Folders.FirstOrDefault(f => f.UserId == userId && f.Name == folderName);
    }
    public Folder FindTrashFolder(int userId)
    {
        return dbContext.Folders.First(f => f.Type == FolderType.Smece && f.UserId == userId);
    }
    public bool ExistsByName(string name, int userId)
    {
        if (dbContext.Folders.FirstOrDefault(f => f.UserId == userId && f.Name == name) != null)
            return true;
        return false;
    }
    public Folder GetFolderByType(int userId, FolderType type)
    {
        return dbContext.Folders.First(f => f.UserId == userId && f.Type == type);
    }
    public void ChangeFolder(int userMailId, int folderId)
    {
        UserMail userMail = dbContext.UserMails.First(um => um.Id == userMailId);
        userMail.FolderId = folderId;
        dbContext.SaveChanges();
    }
}