using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.IRepository;
using CleanArchitecture.Domain.Entities.MovieApi.Domain.Entities;
using Dapper;
using Microsoft.Extensions.Configuration;
using MovieApi.Application.Services;
using MovieApi.Infrastructure.Data;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;

namespace MovieApi.Infrastructure.Data.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly IDbConnection _db;

        public MovieRepository(IConfiguration config)
        {
            _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
        }
     // XML SAVING  
        public async Task<(string StatusCode, string StatusMessage)> SaveMovieAsync(MovieDto movie)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", movie.Id);
            parameters.Add("@XmlData", movie.Xml, DbType.Xml);

            try
            {
                var result = await _db.QueryFirstOrDefaultAsync<(string StatusCode, string StatusMessage)>(
                    "SaveMovieXml_Sp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                // Log error (use ILogger in production)
                Console.WriteLine($"Error Occured : {ex.Message}");
                return ("N", $"Error while saving movie: {ex.Message}");
            }
        }
        //JSON SAVING
        public async Task<(string StatusCode, string StatusMessage)> SaveMovieJsonAsync(MovieDto movies)
        {
            try
            {
                // Convert XML to XDocument
                var xdoc = XDocument.Parse(movies.Xml);

                // Extract values
                var id =    (int)xdoc.Root.Element("ID");
                var title = (string)xdoc.Root.Element("Title");
                var genre = (string)xdoc.Root.Element("Genre");
                var year = (string)xdoc.Root.Element("Year");

                // Create JSON string
                string movieJson = JsonConvert.SerializeObject(new
                {
                    Title = title,
                    Genre = genre,
                    Year = year
                });


                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);
                parameters.Add("@JsonData", movieJson, DbType.String);

                var result = await _db.QueryFirstOrDefaultAsync<(string StatusCode, string StatusMessage)>(
                    "SaveMovieJson_Sp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Occurred: {ex.Message}");
                return ("N", $"Error while saving movie: {ex.Message}");
            }
        }

    }

}