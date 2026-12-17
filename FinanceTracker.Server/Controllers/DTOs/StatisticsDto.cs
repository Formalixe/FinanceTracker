namespace FinanceTracker.Server.DTOs;

public class BalanceResponse
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance { get; set; }
}

public class StatisticsResponse 
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance { get; set; }
    public int TransactionCount { get; set; }
    public decimal AverageTransaction { get; set; }
    public decimal LargestIncome { get; set; }
    public decimal LargestExpense { get; set; }
    public DateTime? PeriodFrom { get; set; }
    public DateTime? PeriodTo { get; set; }
}