using System.Data;
using Dapper;
using CleanArchitecture.Application.IRepository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public class AuthRepository : IAuthRepository
{
    private readonly IConfiguration _config;
    public AuthRepository(IConfiguration config)
    {
        _config = config;
    }

    public async Task<bool> ValidateUserAsync(string username, string password)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
        var count = await conn.ExecuteScalarAsync<int>(sql, new { Username = username, Password = password });
        return count > 0;
    }
}
