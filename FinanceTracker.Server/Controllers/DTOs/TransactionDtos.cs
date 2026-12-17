using System.Globalization;

namespace FinanceTracker.Server.Models;

public class TransactionRequest
{
    public decimal Amount {get; set;}
    public DateTime Date {get; set;}
    public string Type {get; set;} = string.Empty; 
    public string? Comment {get; set;} = string.Empty; // Необязательное поле, может быть null
    public string Category {get; set;} = string.Empty;
    public string? CustomCategory {get; set;} = string.Empty; // Если Category = Other 
    public string? Title {get; set;} = string.Empty; // Может быть null 
}

public class TransactionResponse
{
    public int Id {get; set;}
    public decimal Amount {get; set;}
    public DateTime Date {get; set;}
    public string Type {get; set;} = string.Empty; 
    public string? Comment {get; set;} = string.Empty; 
    public string Category {get; set;} = string.Empty;
    public string? CustomCategory {get; set;} = string.Empty; 
    public string Title {get; set;} = string.Empty; // Если null = Category или CustomCategory
}

public class TransactionFilter
{
    public int UserId {get; set;}
    public DateTime? From {get; set;}
    public DateTime? To {get; set;}
    public string? SortBy {get; set;}
    public string? SearchTitle {get; set;}
    public decimal? SearchAmount {get; set;}
}

public class TransactionUpdateRequest 
{
    public decimal Amount {get; set;}
    public DateTime Date {get; set;}
    public string Type {get; set;} = string.Empty; 
    public string? Comment {get; set;} = string.Empty; 
    public string Category {get; set;} = string.Empty;
    public string? CustomCategory {get; set;} = string.Empty; 
    public string? Title {get; set;} = string.Empty; 
}

public class TransactionPatchRequest 
{
    public string? Comment {get; set;} 
    public string? Category {get; set;} 
    public string? CustomCategory {get; set;} 

}