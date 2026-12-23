using Mailbox.Data;

namespace Mailbox.Domain.Repositories;

public class MailRepository(MailboxDbContext dbContext)
{
    public void AddMail(Mail mail)
    {
        dbContext.Mails.Add(mail);
        dbContext.SaveChanges();
    }
}