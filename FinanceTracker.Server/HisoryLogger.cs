using FinanceTracker.Server.Data;
using FinanceTracker.Server.Models;

namespace FinanceTracker.Server;


public static class HistoryActions
{
    public const string Register = "Register";
    public const string Login = "Login";
    public const string CreateTransaction = "CreateTransaction";
    public const string UpdateTransaction = "UpdateTransaction";
    public const string PatchTransaction = "PatchTransaction";
    public const string DeleteTransaction = "DeleteTransaction";
}


public static class HistoryLogger
{
    public static void Log(AppDbContext context, int userId, string action, string details)
    {
        context.HistoryLogs.Add(new HistoryLog
        {
            UserId = userId,
            Action = action,
            Details = details,
            Timestamp = DateTime.UtcNow
        });
    }
}