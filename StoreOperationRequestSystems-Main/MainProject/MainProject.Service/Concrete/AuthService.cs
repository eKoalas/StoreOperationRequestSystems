using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MainProject.Repository;
using MainProject.Repository.Entities;
using MainProject.Repository.Enums;
using MainProject.Service.Abstract;
using MainProject.Service.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MainProject.Service.Concrete;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public string? Login(string username, string password)
    {
        var user = _context.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
        if (user == null)
            return null;

        var key = _configuration["JwtSettings:SecretKey"] ?? "";
        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            },
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public bool Register(string username, string password)
    {
        if (_context.Users.Any(x => x.Username == username))
            return false;

        _context.Users.Add(new User
        {
            Username = username,
            Password = password,
            Role = UserRole.StoreUser
        });
        _context.SaveChanges();
        return true;
    }

    public List<UserResponseDto> GetAllUsers()
    {
        return _context.Users
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                Username = u.Username,
                Role = u.Role.ToString()
            })
            .ToList();
    }
}
