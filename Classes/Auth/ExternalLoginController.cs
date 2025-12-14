using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Configs;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CoracoesPeludos.Classes.Auth;

[Route("signin-google")]
public class ExternalLoginController : Controller
{
    private readonly CoracoesPeludosDbContext _context;
    private readonly IConfiguration _configuration;

    public ExternalLoginController(CoracoesPeludosDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> SignIn()
    {
        var result = await HttpContext.AuthenticateAsync("Google");

        if (!result.Succeeded)
        {
            return Unauthorized();
        }

        var email = result.Principal.FindFirstValue(ClaimTypes.Email);
        var name = result.Principal.FindFirstValue(ClaimTypes.Name);

        var user = _context.Users.FirstOrDefault(u => u.Email == email);

        if (user == null)
        {
            user = new UserClass
            {
                Email = email!,
                Name = name ?? "Usuário Google",
                Password = Guid.NewGuid().ToString()
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        var token = GenerateJwtToken(user);
        return Ok(new { Token = token });
    }

    private string GenerateJwtToken(UserClass user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? ""));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
