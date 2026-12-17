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
public class HistoryController : ControllerBase
{
    private readonly AppDbContext _context;

    public HistoryController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/history?action=Login
    [HttpGet]
    public async Task<ActionResult<List<HistoryLogResponse>>> GetList([FromQuery] string? action)
    {

        var userId = GetUserIdFromToken(); 

        var query = _context.HistoryLogs
            .Where(h => h.UserId == userId)
            .AsQueryable();

  
        if (!string.IsNullOrWhiteSpace(action))
        {
            query = query.Where(h => h.Action == action);
        }

        var logs = await query
            .OrderByDescending(h => h.Timestamp) 
            .ToListAsync();

        return Ok(logs.Select(ToResponse).ToList());
    }


    private int GetUserIdFromToken()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return int.Parse(claim!.Value);
    }

    private static HistoryLogResponse ToResponse(HistoryLog log) => new()
    {
        Id = log.Id,
        Action = log.Action,
        Details = log.Details,
        Timestamp = log.Timestamp
    };
}