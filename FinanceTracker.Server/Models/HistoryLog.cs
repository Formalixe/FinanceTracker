namespace FinanceTracker.Server.Models;

public class HistoryLog
{
    public int Id {get; set;}
    public string Action {get; set;} = string.Empty;
    public DateTime Timestamp {get; set;}
    public string Details {get; set;} = string.Empty;

    public int UserId {get; set;}
    public User? User {get; set;}

}