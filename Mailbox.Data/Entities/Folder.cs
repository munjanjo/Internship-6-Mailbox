namespace Mailbox.Data;

public class Folder : BaseEntity
{
    public string Name { get; set; } = null!;
    public FolderType Type { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

}