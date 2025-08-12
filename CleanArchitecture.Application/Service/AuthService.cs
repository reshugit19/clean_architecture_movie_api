using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.IService;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public async Task<AuthResponse> LoginAsync(LoginDto dto)
    {
        using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        var user = await con.QueryFirstOrDefaultAsync<(int Id, string Username, string PasswordHash)>(
            "SELECT Id, Username, PasswordHash FROM Users WHERE Username = @Username AND PasswordHash = @Password",
            new { dto.Username, Password = dto.Password });

        if (user.Username == null)
            return null;

        string accessToken = GenerateJwtToken(user.Id, user.Username);
        string refreshToken = Guid.NewGuid().ToString(); 

        // Save refresh token in DB (with expiry)
        await con.ExecuteAsync("UPDATE Users SET RefreshToken = @RefreshToken, RefreshTokenExpiry = DATEADD(day, 7, GETDATE()) WHERE Id = @Id",
            new { RefreshToken = refreshToken, Id = user.Id });
        await con.ExecuteAsync("UPDATE Users SET LastLogin = GETDATE() WHERE Id = @Id", new { Id = user.Id });
        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }

    public string GenerateJwtToken(int userId, string username)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username)
        }),
            //Expires = DateTime.UtcNow.AddHours(1), // 1 hour token
            Expires = DateTime.UtcNow.AddMinutes(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    public (int Id, string Username)? GetUsernameFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = _config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = _config["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        try
        {
            var pr = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

            string username = pr.FindFirst(ClaimTypes.Name)?.Value;
            string idString = pr.FindFirst("UserId")?.Value;

            if (int.TryParse(idString, out int id) && !string.IsNullOrEmpty(username))
            {
                return (id, username);
            }

            return null;
        }
        catch
        {
            return null; // Invalid token
        }

    }
}
