using Mailbox.Data;
using Mailbox.Domain.Repositories;

namespace Mailbox.Domain.Services;

public class StatsService(StatsRepository statsRepository)
{
    public DateTime TodayStart() => DateTime.Today.ToUniversalTime();

    public DateTime MonthStart() => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToUniversalTime();

    public DateTime AllTimeStart() => DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
    public string CountUsersByRole(UserRole userRole)
    {
        return $"Rola: {userRole}\nDanas: {statsRepository.GetNumberOfUsersByRole(userRole, TodayStart())} korisnika.\nOvaj mjesec: {statsRepository.GetNumberOfUsersByRole(userRole, MonthStart())} korisnika.\nUkupno: {statsRepository.GetNumberOfUsersByRole(userRole, AllTimeStart())} korisnika.";
    }
    public string CountSentMails()
    {
        return $"Danas: {statsRepository.CountSentMails(TodayStart())} poslanih mailova.\nOvaj mjesec: {statsRepository.CountSentMails(MonthStart())} poslanih mailova.\nUkupno: {statsRepository.CountSentMails(AllTimeStart())} poslanih mailova.";
    }
    public string CountAverageMailsPerUser()
    {
        return $"Danas: {(double)statsRepository.CountSentMails(TodayStart()) / statsRepository.CountAllUsers():F2} poslanih mailova po korisniku.\nOvaj mjesec: {(double)statsRepository.CountSentMails(MonthStart()) / statsRepository.CountAllUsers():F2} poslanih mailova po korisniku.\nUkupno: {(double)statsRepository.CountSentMails(AllTimeStart()) / statsRepository.CountAllUsers():F2} poslanih mailova po korisniku.";
    }
    public List<UserCount> TopSenders(DateTime from)
    {
        return statsRepository.TopSenders(from);
    }
    public List<UserCount> TopReceivers(DateTime from)
    {
        return statsRepository.TopReceivers(from);
    }
}