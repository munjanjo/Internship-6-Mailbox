using Mailbox.Data;
using Mailbox.Domain.Factories;
using Mailbox.Domain.Repositories;


namespace Mailbox.Domain.Services;

public class FolderService(FolderRepository folderRepository)
{

    public List<Folder> GetFolders(int userId)
    {
        return folderRepository.GetFoldersByUserId(userId);
    }
}