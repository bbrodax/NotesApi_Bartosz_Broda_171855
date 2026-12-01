
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;

namespace NotesApi.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly NotesDbContext db;
    private readonly IConfiguration config;

    public AuthController(NotesDbContext db, IConfiguration config)
    {
        this.db = db;
        this.config = config;
    }

    [HttpPost("/register")]
    public async Task<IActionResult> Register(AuthDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest();
        }

        var email = dto.Email.Trim().ToLowerInvariant();

        if (await db.Users.AnyAsync(x => x.Email == email))
        {
            return Conflict();
        }

        var user = new AppUser
        {
            Email = email,
            PasswordHash = Hash(dto.Password)
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return StatusCode(201);
    }

    [HttpPost("/login")]
    public async Task<IActionResult> Login(AuthDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email);

        if (user == null || !Verify(dto.Password ?? "", user.PasswordHash))
        {
            return Unauthorized();
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(config["Jwt:Key"]!)
        );

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            )
        );

        return Ok(new JwtSecurityTokenHandler().WriteToken(token));
    }

    private static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);

        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            120000,
            HashAlgorithmName.SHA256,
            32
        );

        return Convert.ToBase64String(salt) + "." +
               Convert.ToBase64String(hash);
    }

    private static bool Verify(string password, string stored)
    {
        try
        {
            var parts = stored.Split('.');

            var salt = Convert.FromBase64String(parts[0]);
            var expected = Convert.FromBase64String(parts[1]);

            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                120000,
                HashAlgorithmName.SHA256,
                32
            );

            return CryptographicOperations.FixedTimeEquals(expected, hash);
        }
        catch
        {
            return false;
        }
    }
}
