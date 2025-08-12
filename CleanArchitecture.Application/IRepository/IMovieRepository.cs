using CleanArchitecture.Domain.Entities.MovieApi.Domain.Entities;
using CleanArchitecture.Domain.Entities;
using System.Collections.Generic;
using CleanArchitecture.Application.Dto;

namespace CleanArchitecture.Application.IRepository
{
    public interface IMovieRepository
    {
        Task<(string StatusCode, string StatusMessage)> SaveMovieAsync(MovieDto movie);
        Task<(string StatusCode, string StatusMessage)> SaveMovieJsonAsync(MovieDto movies);
    }
}