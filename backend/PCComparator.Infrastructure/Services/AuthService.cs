using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Interfaces;
using PCComparator.Domain.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace PCComparator.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly string _usersFilePath;

    public AuthService(IConfiguration configuration)
    {
        _configuration = configuration;
        _usersFilePath = Path.Combine(AppContext.BaseDirectory, "users.json");
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // Load users from JSON file
        var users = await LoadUsersAsync();

        // Find user by email and password
        var user = users.FirstOrDefault(u =>
            u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase) &&
            u.Password == request.Password);

        if (user == null)
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        // Generate JWT token
        var token = GenerateJwtToken(user);
        var expiresAt = DateTime.UtcNow.AddMinutes(15);

        return new LoginResponse(
            Token: token,
            User: new UserResponse(user.Id, user.Email, user.Role, user.Name),
            ExpiresAt: expiresAt
        );
    }

    private async Task<List<MockUser>> LoadUsersAsync()
    {
        if (!File.Exists(_usersFilePath))
        {
            throw new FileNotFoundException($"Users file not found at: {_usersFilePath}");
        }

        var json = await File.ReadAllTextAsync(_usersFilePath);
        var users = JsonSerializer.Deserialize<List<MockUser>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return users ?? new List<MockUser>();
    }

    private string GenerateJwtToken(MockUser user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured.");
        var issuer = jwtSettings["Issuer"] ?? "PCComparator";
        var audience = jwtSettings["Audience"] ?? "PCComparator";

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("name", user.Name),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private class MockUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
