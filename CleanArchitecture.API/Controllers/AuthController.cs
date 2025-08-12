using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.IService;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using CleanArchitecture.Application.Service;
using Dapper;
using Microsoft.Extensions.Configuration;
namespace CleanArchitecture.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;

        public AuthController(IConfiguration config, ITokenService tokenService)
        {
            _config = config;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var user = await con.QueryFirstOrDefaultAsync<dynamic>(
                "SELECT * FROM Users WHERE Username = @Username AND PasswordHash = @Password",
                new { dto.Username, dto.Password });

            if (user == null)
                return Unauthorized("Invalid credentials");

            string newAccessToken = _tokenService.GenerateAccessToken(dto.Username);
            string newRefreshToken = _tokenService.GenerateRefreshToken();

            await con.ExecuteAsync(
                "UPDATE Users SET RefreshToken = @RefreshToken, RefreshTokenExpiry = @Expiry WHERE Username = @Username",
                new
                {
                    RefreshToken = newRefreshToken,
                    Expiry = DateTime.UtcNow.AddDays(1),
                    Username = dto.Username
                });

            return Ok(new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null)
                return BadRequest("Invalid access token");

            string username = principal.Identity.Name;

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var user = await con.QueryFirstOrDefaultAsync<dynamic>(
                "SELECT * FROM Users WHERE Username = @Username", new { Username = username });

            if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
                return Unauthorized("Invalid refresh token");

            string newAccessToken = _tokenService.GenerateAccessToken(username);
            string newRefreshToken = _tokenService.GenerateRefreshToken();

            await con.ExecuteAsync(
                "UPDATE Users SET RefreshToken = @RefreshToken, RefreshTokenExpiry = @Expiry WHERE Username = @Username",
                new
                {
                    RefreshToken = newRefreshToken,
                    Expiry = DateTime.UtcNow.AddDays(1),
                    Username = username
                });

            return Ok(new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }
    }

}
