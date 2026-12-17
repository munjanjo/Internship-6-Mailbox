namespace Mailbox.Data;

public class Mail : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Text { get; set; } = null!;

    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public ICollection<UserMail> UserMails { get; set; } = [];
}