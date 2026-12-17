using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Server.Models;

// Составной индекс: позволяет быстро искать транзакции конкретного юзера за конкретный период
[Index(nameof(UserId), nameof(Date))]
public class Transaction
{
    public int Id { get; set; }
    
    public decimal Amount { get; set; }
    
    // Убрали [Index] отсюда, так как он уже учтен в составном индексе выше
    public DateTime Date { get; set; }
    
    public string Type { get; set; } = string.Empty; 
    
    public string? Comment { get; set; } = string.Empty; 
    
    public string Category { get; set; } = string.Empty; 
    
    public string? CustomCategory { get; set; } = string.Empty; 
    
    public string Title { get; set; } = string.Empty; 

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}