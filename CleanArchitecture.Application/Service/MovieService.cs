using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.IRepository;
using CleanArchitecture.Application.IService;
using CleanArchitecture.Domain.Entities.MovieApi.Domain.Entities;
using MovieApi.Application.Services;

using System.Threading.Tasks;

namespace MovieApi.Application.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<(string StatusCode, string StatusMessage)> SaveMovieAsync(MovieDto movie)
        {
            return await _movieRepository.SaveMovieAsync(movie);
        }
        public async Task<(string StatusCode, string StatusMessage)> SaveMovieJsonAsync(MovieDto movie)
        {
            return await _movieRepository.SaveMovieJsonAsync(movie);
        }
    }

}
