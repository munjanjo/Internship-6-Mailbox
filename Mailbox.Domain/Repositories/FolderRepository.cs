using Mailbox.Data;

namespace Mailbox.Domain.Repositories;

public class FolderRepository(MailboxDbContext dbContext)
{
    public List<Folder> GetFoldersByUserId(int userId)
    {
        return dbContext.Folders.Where(f => f.UserId == userId).OrderBy(f => f.Type).ThenBy(f => f.Name).ToList();
    }
}