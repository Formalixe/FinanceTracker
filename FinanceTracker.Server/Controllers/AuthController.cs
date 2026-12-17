using FinanceTracker.Server.Data;
using FinanceTracker.Server.DTOs;
using FinanceTracker.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FinanceTracker.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration; 

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return BadRequest(new {Message = "Пользователь с таким логином уже существует"});
        }

        var user = new User
        {
            Username = request.Username,
            PasswordHash = PasswordHasher.Hash(request.Password)

        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        HistoryLogger.Log(_context, user.Id, HistoryActions.Register,
            $"Зарегистрирован пользователь «{user.Username}»");
        await _context.SaveChangesAsync();

        return Ok(new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Message = "Регистрация произведена успешно"
        });
    }

    [HttpPost ("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            return Unauthorized(new {Message = "Пользователь не найден или неверный пароль"});
        }

        if(!PasswordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new {Message = "Неверный пароль или логин"});
        }

        var token = GenerateJwtToken(user);
        HistoryLogger.Log(_context, user.Id, HistoryActions.Login,
            $"Вход пользователя «{user.Username}»");
        await _context.SaveChangesAsync();

        return Ok(new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Message = "Добро пожаловать Господин много денег!",
            Token = token
        });

    }

    private string GenerateJwtToken(User user)
    {

        var keyString = _configuration["Jwt:Key"];
        Console.WriteLine($"[DEBUG] JWT Key length: {keyString?.Length}");
        Console.WriteLine($"[DEBUG] Issuer: {_configuration["Jwt:Issuer"]}");
        Console.WriteLine($"[DEBUG] Audience: {_configuration["Jwt:Audience"]}");
        
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24), // токен живёт 24 часа
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    



}