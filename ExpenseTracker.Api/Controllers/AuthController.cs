using ExpenseTracker.Api.Entities;
using ExpenseTracker.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using ExpenseTracker.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AuthController(UserManager<AppUser> userManager, TokenService tokenService, AppDbContext db, ILogger<AuthController> logger) : ControllerBase

{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.Select(e => e.Description));
        }

        return Ok(new { message = "Registrasi Berhasil" });
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if(user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            logger.LogWarning("Login gagal untuk {Email}", request.Email);
            return Unauthorized(new { message = "Email atau Password Salah" });
        }

        logger.LogInformation("Login Berhasil untuk User {userId}", user.Id);
        return Ok(await IssueTokensAsync(user));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest request)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(r => r.TokenHash == hash);

        if (stored is null || stored.ExpiresAt <= DateTime.UtcNow) return Unauthorized();

       // Token yang sudah dipakai muncul lagi: kemungkinan dicuri, cabut semua
        if (stored.RevokedAt is not null)
        {
            logger.LogWarning("Refresh Token yang sudah dicabut dipakai ulang untuk user {UserId}. Semua Token aktif user dicabut.", stored.UserId);

            await db.RefreshTokens
            .Where(r => r.UserId == stored.UserId && r.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.RevokedAt, DateTime.UtcNow));
            return Unauthorized();
        }

        var user = await userManager.FindByIdAsync(stored.UserId);
        if (user is null) return Unauthorized();

        stored.RevokedAt = DateTime.UtcNow;
        return Ok(await IssueTokensAsync(user));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request)
    {
        var hash = Hash(request.RefreshToken);
        await db.RefreshTokens
        .Where(r => r.TokenHash == hash && r.RevokedAt == null)
        .ExecuteUpdateAsync(s => s.SetProperty(r => r.RevokedAt, DateTime.UtcNow));

        return NoContent();
    }

    private async Task<AuthResponse> IssueTokensAsync(AppUser user)
    {
        var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = Hash(raw),
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });
        await db.SaveChangesAsync();

        var response = tokenService.CreateToken(user);
        response.RefreshToken = raw;
        return response;
    }

    private static string Hash(string token) =>
    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

}

