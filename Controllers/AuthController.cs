using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketSystem.Models;

namespace TicketSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private const string SecretAdminCode = "TicketSystemAdmin2026!";
    private readonly TicketDbContext _context;

    public AuthController(TicketDbContext context)
    {
        _context = context;
    }

    private static string NormalizeCredential(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] User registerModel)
    {
        var username = NormalizeCredential(registerModel.Username);
        var password = NormalizeCredential(registerModel.Password);

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return BadRequest("Kullanici adi ve sifre bos olamaz.");
        }

        if (string.Equals(registerModel.Role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Admin hesabi olusturmak icin admin kodu gereklidir.");
        }

        var exists = _context.Users.Any(u => u.Username.Trim() == username);
        if (exists)
        {
            return BadRequest("Bu kullanici adi zaten alinmis!");
        }

        var newUser = new User
        {
            Username = username,
            Password = password,
            Role = "User"
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        return Ok(new { message = "Kayit islemi basariyla tamamlandi!" });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User loginModel)
    {
        var username = NormalizeCredential(loginModel.Username);
        var password = NormalizeCredential(loginModel.Password);

        var user = _context.Users.FirstOrDefault(u => u.Username.Trim() == username && u.Password.Trim() == password);
        if (user == null)
        {
            return Unauthorized("Kullanici adi veya sifre hatali!");
        }

        var role = NormalizeCredential(user.Role);
        if (string.IsNullOrWhiteSpace(role))
        {
            role = "User";
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("Bu_Cok_Gizli_Ve_Uzun_Bir_Sifre_Anahtaridir_123456!");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, role)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return Ok(new { Token = tokenString, Username = user.Username.Trim(), Role = role });
    }

    [HttpPost("register-admin")]
    public IActionResult RegisterAdmin([FromBody] AdminRegisterDto model)
    {
        var username = NormalizeCredential(model.Username);
        var password = NormalizeCredential(model.Password);
        var adminCode = NormalizeCredential(model.AdminCode);

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return BadRequest(new { message = "Kullanici adi ve sifre bos olamaz." });
        }

        if (adminCode != SecretAdminCode)
        {
            return BadRequest(new { message = "Gecersiz admin kodu! Admin hesabi olusturamazsiniz." });
        }

        if (_context.Users.Any(u => u.Username.Trim() == username))
        {
            return BadRequest(new { message = "Bu kullanici adi zaten alinmis." });
        }

        var adminUser = new User
        {
            Username = username,
            Password = password,
            Role = "Admin"
        };

        _context.Users.Add(adminUser);
        _context.SaveChanges();

        return Ok(new { message = "Admin hesabi basariyla olusturuldu!" });
    }

    public class AdminRegisterDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AdminCode { get; set; } = string.Empty;
    }
}
