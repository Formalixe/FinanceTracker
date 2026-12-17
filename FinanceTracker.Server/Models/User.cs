namespace FinanceTracker.Server.Models;

public class User
{
    public int Id {get; set;}
    public string Username {get; set;} = string.Empty;
    public string PasswordHash {get; set;} = string.Empty;

    public ICollection<Transaction> Transactions {get; set;} = new List<Transaction>();
    public ICollection<HistoryLog> HistoryLogs {get; set;} = new List<HistoryLog>();
}