using FinanceTracker.Server.Data;
using FinanceTracker.Server.DTOs; 
using FinanceTracker.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FinanceTracker.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TransactionsController(AppDbContext context)
    {
        _context = context;
    }



    private int? GetUserIdFromToken()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null || !int.TryParse(claim.Value, out int userId))
        {
            return null;
        }
        return userId;
    }

    private static string? PrepareTransaction(Transaction transaction, string type,
        string category, string? customCategory, string? title)
    {
        if (type != "Income" && type != "Expense")
        {
            return "Тип должен быть Income или Expense";
        }
        transaction.Type = type; 
        if (type == "Income")
        {
            transaction.Category = Categories.Income; 
            transaction.CustomCategory = null;
        }
        else
        {
            if (!Categories.Predefined.Contains(category)) 
            {
                return "Недопустимая категория";
            }
            transaction.Category = category;
            transaction.CustomCategory = category == Categories.Other ? customCategory : null; 
        }

        transaction.Title = !string.IsNullOrWhiteSpace(title)
            ? title
            : (transaction.CustomCategory ?? transaction.Category);

        return null;
    }

    private static TransactionResponse ToResponse(Transaction transaction) => new()
    {
        Id = transaction.Id,
        Amount = transaction.Amount,
        Type = transaction.Type,
        Date = transaction.Date,
        Category = transaction.Category,
        CustomCategory = transaction.CustomCategory,
        Title = transaction.Title,
        Comment = transaction.Comment
    };

    // === API МЕТОДЫ ===

    // POST: api/transactions
    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(TransactionRequest request)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized(new { Message = "Ошибка авторизации" });
    
        if (request.Amount <= 0)
            return BadRequest(new { Message = "Некорректная сумма. Сумма должна быть больше нуля." });

        if (string.IsNullOrWhiteSpace(request.Category))
            return BadRequest(new { Message = "Категория не может быть пустой." });

        if (request.Date > DateTime.Now)
            return BadRequest(new { Message = "Дата транзакции не может быть в будущем." });

        var transaction = new Transaction
        {
            Amount = request.Amount,
            Date = request.Date,
            Comment = request.Comment,
            UserId = userId.Value 
        };

        var error = PrepareTransaction(transaction, request.Type, request.Category, request.CustomCategory, request.Title);
        if (error != null)
            return BadRequest(new { Message = error });

        _context.Transactions.Add(transaction);
        HistoryLogger.Log(_context, userId.Value, HistoryActions.CreateTransaction,
            $"Создана транзакция: «{transaction.Title}», {transaction.Amount} {transaction.Type}");
        
        await _context.SaveChangesAsync();
        return Ok(ToResponse(transaction));
    }

    // GET: api/transactions
    [HttpGet]
    public async Task<ActionResult<List<TransactionResponse>>> GetList([FromQuery] TransactionFilter filter)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized(); 
        
        var query = _context.Transactions
            .Where(t => t.UserId == userId)
            .AsQueryable();

        if (filter.From.HasValue) query = query.Where(t => t.Date >= filter.From.Value);
        if (filter.To.HasValue) query = query.Where(t => t.Date <= filter.To.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchTitle))
            query = query.Where(t => t.Title.Contains(filter.SearchTitle));

        if (filter.SearchAmount.HasValue)
        {
            var transactions = await query
                .Select(t => new { Transaction = t, Diff = Math.Abs(t.Amount - filter.SearchAmount.Value) })
                .OrderBy(x => x.Diff)
                .Take(5)
                .Select(x => x.Transaction)
                .ToListAsync();
            return Ok(transactions.Select(ToResponse).ToList());
        }

        query = filter.SortBy?.ToLower() switch
        {
            "date_asc" => query.OrderBy(t => t.Date),
            "amount_desc" => query.OrderByDescending(t => t.Amount),
            "amount_asc" => query.OrderBy(t => t.Amount),
            _ => query.OrderByDescending(t => t.Date)
        };

        var allTransactions = await query.ToListAsync();
        return Ok(allTransactions.Select(ToResponse).ToList());
    }

    // GET: api/transactions/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionResponse>> GetOne(int id)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized();
        
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (transaction == null) return NotFound(new { Message = "Транзакция не найдена" });
        return Ok(ToResponse(transaction));
    }


    // GET: api/transactions/category-breakdown
    [HttpGet("category-breakdown")]
    public async Task<ActionResult<List<CategoryBreakdownDto>>> GetCategoryBreakdown(
        [FromQuery] DateTime? from = null, 
        [FromQuery] DateTime? to = null)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized(new { Message = "Ошибка авторизации" });

        var startDate = from ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var endDate = to ?? startDate.AddMonths(1).AddDays(-1);

        var breakdown = await _context.Transactions
            .Where(t => t.UserId == userId && 
                        t.Type == "Expense" && 
                        t.Date >= startDate && 
                        t.Date <= endDate)
            .GroupBy(t => t.Category)
            .Select(g => new CategoryBreakdownDto
            {
                Category = g.Key,
                Amount = g.Sum(t => t.Amount)
            })
            .ToListAsync();

        breakdown = breakdown.OrderByDescending(x => x.Amount).ToList();

        return Ok(breakdown);
    }

    public class CategoryBreakdownDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    // GET: api/transactions/categories
    [HttpGet("categories")]
    [AllowAnonymous]
    public ActionResult<List<string>> GetCategories()
    {
        return Ok(Categories.Predefined.ToList());
    }
    
    // DELETE: api/transactions/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized();
        
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        
        if (transaction == null) return NotFound(new { Message = "Транзакция не найдена" });

        _context.Transactions.Remove(transaction);
        HistoryLogger.Log(_context, userId.Value, HistoryActions.DeleteTransaction,
            $"Удалена транзакция Id={id} («{transaction.Title}»), сумма {transaction.Amount}");

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // GET: api/transactions/monthly-summary
    [HttpGet("monthly-summary")]
    public async Task<ActionResult<MonthlySummaryDto>> GetMonthlySummary(
        [FromQuery] DateTime? from = null, 
        [FromQuery] DateTime? to = null)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized(new { Message = "Не удалось определить пользователя" });

        var startDate = from ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var endDate = to ?? startDate.AddMonths(1).AddDays(-1);

        var income = await _context.Transactions
            .Where(t => t.UserId == userId && t.Type == "Income" && t.Date >= startDate && t.Date <= endDate)
            .SumAsync(t => t.Amount);

        var expense = await _context.Transactions
            .Where(t => t.UserId == userId && t.Type == "Expense" && t.Date >= startDate && t.Date <= endDate)
            .SumAsync(t => t.Amount);

        return Ok(new MonthlySummaryDto
        {
            MonthIncome = income,
            MonthExpense = expense
        });
    }

    public class MonthlySummaryDto
    {
        public decimal MonthIncome { get; set; }
        public decimal MonthExpense { get; set; }
    }

    // PUT: api/transactions/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<TransactionResponse>> Update(int id, TransactionUpdateRequest request)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized();
        
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        
        if (transaction == null) return NotFound(new { Message = "Транзакция не найдена" });
        
        if (request.Amount <= 0) return BadRequest(new { Message = "Некорректная сумма." });
        if (string.IsNullOrWhiteSpace(request.Category)) return BadRequest(new { Message = "Категория не может быть пустой." });
        if (request.Date > DateTime.Now) return BadRequest(new { Message = "Дата не может быть в будущем." });

        var error = PrepareTransaction(transaction, request.Type, request.Category, request.CustomCategory, request.Title);
        if (error != null) return BadRequest(new { Message = error });

        transaction.Amount = request.Amount;
        transaction.Date = request.Date;
        transaction.Comment = request.Comment;

        HistoryLogger.Log(_context, userId.Value, HistoryActions.UpdateTransaction,
            $"Изменена транзакция Id={id} («{transaction.Title}»), сумма {transaction.Amount}");

        await _context.SaveChangesAsync();
        return Ok(ToResponse(transaction));
    }

    // PATCH: api/transactions/{id}
    [HttpPatch("{id}")]
    public async Task<ActionResult<TransactionResponse>> PartialUpdate(int id, TransactionPatchRequest request)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized();
        
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (transaction == null) return NotFound(new { Message = "Транзакция не найдена" });

        if (request.Comment == null && request.Category == null && request.CustomCategory == null)
            return BadRequest(new { Message = "Передайте хотя бы одно поле для изменения" });

        var category = request.Category ?? transaction.Category;
        var customCategory = request.CustomCategory ?? transaction.CustomCategory;
        var title = request.Category != null ? null : transaction.Title;

        var error = PrepareTransaction(transaction, transaction.Type, category, customCategory, title);
        if (error != null) return BadRequest(new { Message = error });

        if (request.Comment != null)
            transaction.Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment;

        HistoryLogger.Log(_context, userId.Value, HistoryActions.PatchTransaction,
            $"Частично изменена транзакция Id={id} («{transaction.Title}»)");

        await _context.SaveChangesAsync();
        return Ok(ToResponse(transaction));
    }

    // GET: api/transactions/balance
    [HttpGet("balance")]
    public async Task<ActionResult<BalanceResponse>> GetBalance()
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized();


        var totals = await _context.Transactions
            .Where(t => t.UserId == userId)
            .GroupBy(t => 1) 
            .Select(g => new 
            {
                Income = g.Where(t => t.Type == "Income").Sum(t => t.Amount),
                Expense = g.Where(t => t.Type == "Expense").Sum(t => t.Amount)
            })
            .FirstOrDefaultAsync();

        var totalIncome = totals?.Income ?? 0;
        var totalExpense = totals?.Expense ?? 0;

        return Ok(new BalanceResponse
        {
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            Balance = totalIncome - totalExpense
        });
    }

    // GET: api/transactions/statistics
    [HttpGet("statistics")]
    public async Task<ActionResult<StatisticsResponse>> GetStatistics(
        [FromQuery] DateTime? from, 
        [FromQuery] DateTime? to)
    {
        var userId = GetUserIdFromToken();
        if (userId == null) return Unauthorized();

        var query = _context.Transactions.Where(t => t.UserId == userId);

        if (from.HasValue) query = query.Where(t => t.Date >= from.Value);
        if (to.HasValue) query = query.Where(t => t.Date <= to.Value);

        var stats = await query
            .GroupBy(t => 1)
            .Select(g => new 
            {
                Count = g.Count(),
                TotalIncome = g.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpense = g.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                AvgAmount = g.Average(t => t.Amount),
                MaxIncome = g.Where(t => t.Type == "Income").Max(t => (decimal?)t.Amount),
                MaxExpense = g.Where(t => t.Type == "Expense").Max(t => (decimal?)t.Amount)
            })
            .FirstOrDefaultAsync();

        if (stats == null)
        {
            return Ok(new StatisticsResponse 
            { 
                PeriodFrom = from, 
                PeriodTo = to 
            });
        }

        return Ok(new StatisticsResponse
        {
            TotalIncome = stats.TotalIncome,
            TotalExpense = stats.TotalExpense,
            Balance = stats.TotalIncome - stats.TotalExpense,
            TransactionCount = stats.Count,
            AverageTransaction = stats.AvgAmount,
            LargestIncome = stats.MaxIncome ?? 0,
            LargestExpense = stats.MaxExpense ?? 0,
            PeriodFrom = from,
            PeriodTo = to
        });
    }
}