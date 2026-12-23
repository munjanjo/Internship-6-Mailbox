using Mailbox.Data;
using Mailbox.Domain.Helpers;
using Mailbox.Domain.Repositories;

namespace Mailbox.Domain.Services;

public class MailService(MailRepository mailRepository, UserRepository userRepository, FolderRepository folderRepository)
{
    public string SendMail(int senderId, List<string> emails, string title, string text)
    {
        if (emails.Count == 0)
            return "Morate unijeti barem jednog primatelja!";
        if (string.IsNullOrWhiteSpace(title))
            return "Naslov ne smije biti prazan!";
        if (title.Length > 100)
            return "Naslov smije imati najvise 100 znakova!";
        if (string.IsNullOrWhiteSpace(text))
            return "Tekst ne smije biti prazan!";

        List<User> receivers = new List<User>();
        foreach (string email in emails)
        {
            User? receiver = userRepository.GetUserByEmail(email);
            if (receiver == null)
                return $"Korisnik {email} ne postoji!";
            receivers.Add(receiver);
        }

        Mail mail = new Mail
        {
            SenderId = senderId,
            Title = title,
            Text = text
        };

        mail.UserMails.Add(new UserMail
        {
            UserId = senderId,
            FolderId = folderRepository.GetFolderByType(senderId, FolderType.Poslano).Id,
            IsSender = true,
            IsRead = true
        });

        foreach (User receiver in receivers)
        {
            mail.UserMails.Add(new UserMail
            {
                UserId = receiver.Id,
                FolderId = folderRepository.GetFolderByType(receiver.Id, FolderType.Inbox).Id
            });
        }
        if (InputHelper.Confirm($"Zelite li poslati primatelj:{string.Join(", ", emails)}\n{mail.Title}\n{mail.Text}\n"))
        {
            mailRepository.AddMail(mail);
            return "Mail uspjesno poslan!";
        }
        else
        {
            return "Korisnik je odustao.";
        }
    }
}