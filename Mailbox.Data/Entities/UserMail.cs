namespace Mailbox.Data;

public class UserMail : BaseEntity
{
    public int MailId { get; set; }
    public Mail Mail { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int FolderId { get; set; }
    public Folder Folder { get; set; } = null!;

    public bool IsRead { get; set; } = false;
    public bool IsFlagged { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public bool IsSender { get; set; } = false;
}