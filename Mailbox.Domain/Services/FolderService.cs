using Mailbox.Data;
using Mailbox.Domain.Repositories;
using Mailbox.Domain.Helpers;

namespace Mailbox.Domain.Services;

public class FolderService(FolderRepository folderRepository)
{

    public List<Folder> GetFolders(int userId)
    {
        return folderRepository.GetFoldersByUserId(userId);
    }
    public string ReadCommandAndExecute(string? command, int userId)
    {
        if (command == "0")
            return "korisnik odustao";
        if (command == null)
            return "Morate unjeti komandu";
        string[] commandSplit = command.Split(" ");
        if (commandSplit.Length != 3 || commandSplit[2].Length < 3 || commandSplit[2][0] != ('\'') || commandSplit[2][commandSplit[2].Length - 1] != ('\''))
            return "Nepoznata komanda!";
        else if (commandSplit[0].ToLower() == "stvori" && commandSplit[1].ToLower() == "mapu")
        {
            string folderName = commandSplit[2].Substring(1, commandSplit[2].Length - 2);
            if (folderName.Contains(' '))
            {
                return "Ime mape ne smije imati razmak u imenu";
            }
            if (folderName.Length > 50)
                return "Ime foldera ne smije biti duzi od 50 znakova";
            if (folderRepository.ExistsByName(folderName, userId))
                return "Vec postoji folder s istim imenom";

            Folder folder = new Folder
            {
                Name = folderName,
                Type = FolderType.Ostalo,
                UserId = userId
            };
            if (InputHelper.Confirm($"Zelite li napraviti mapu {folderName}"))
            {
                folderRepository.Add(folder);
                return $"Uspjeno kreirana mapa {folderName}.";
            }
            else
                return "Korisnik odustao!";
        }
        else if (commandSplit[0].ToLower() == "izbrisi" && commandSplit[1].ToLower() == "mapu")
        {
            string folderName = commandSplit[2].Substring(1, commandSplit[2].Length - 2);
            if (folderName.Contains(' '))
            {
                return "Ime mape ne smije imati razmak u imenu";
            }
            Folder? folder = folderRepository.FindFolderByUserIdAndFolderName(userId, folderName);
            if (folder == null)
                return "Nepostoji folder s tim imenom.";
            if (folder.Type != FolderType.Ostalo)
                return "Mozes samo izbrisati folder sa 'Ostalo' tipom.";

            if (InputHelper.Confirm($"Zelite li izbrisati mapu {folderName}"))
            {
                folderRepository.DeleteFolder(folder, folderRepository.FindTrashFolder(userId));
                return $"Uspjesno izbrisan folder {folderName}";
            }
            else
                return "Korisnik odustao!";
        }
        return "Nepoznata komanda!";
    }
    public string ChangeFolder(UserMail userMail, Folder folder)
    {
        if (folder.Type == FolderType.Oznaceno)
            return "Mail se ne moze premjestiti u Oznacene, koristi opciju Oznaci.";
        if (folder.Id == userMail.FolderId)
            return "Mail je vec u toj mapi.";
        if (InputHelper.Confirm($"Da li zelite premjestiti mail u {folder.Name}"))
        {
            folderRepository.ChangeFolder(userMail.Id, folder.Id);
            userMail.FolderId = folder.Id;
            return $"Uspjesno premjesteno u mapu {folder.Name}";
        }
        else
        {
            return "Korisnik odustao.";
        }
    }
}
