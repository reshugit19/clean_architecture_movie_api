using CleanArchitecture.Application.Dto;
using CleanArchitecture.Domain;
using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CleanArchitecture.Application.IService
{
    public interface IMovieService
    {
        Task<(string StatusCode, string StatusMessage)> SaveMovieAsync(MovieDto movie);
        Task<(string StatusCode, string StatusMessage)> SaveMovieJsonAsync(MovieDto movie);

    }

}