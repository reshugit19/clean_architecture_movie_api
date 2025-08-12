using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.IRepository;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Infrastructure.Repository
{
    public class GetDataRepository : IGetDataRepository
    {
        private readonly string _connectionString;

        public GetDataRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<IEnumerable<GetDataDto>> GetDataAsync()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var data = await connection.QueryAsync<GetDataDto>(
                        "GetMovies_Sp",
                        commandType: CommandType.StoredProcedure
                    );

                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                // Log the exception (replace Console.WriteLine with ILogger in real apps)
                Console.WriteLine($"Error in GetDataAsync: {ex.Message}");

                // Rethrow with a user-friendly message
                throw new ApplicationException("An error occurred while retrieving movie data.", ex);
            }
        }
    }
}
