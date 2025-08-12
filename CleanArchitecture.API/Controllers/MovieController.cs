using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.IService;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Application.Services;
using System.Threading.Tasks;

namespace MovieApi.Controllers
{
   [ApiController]
[Route("api/[controller]")]
public class MovieController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MovieController(IMovieService movieService)
    {
        _movieService = movieService;
    }

        //[HttpPost("Add")]
        //public async Task<IActionResult> Add([FromBody] MovieDto dto)
        //{
        //    var (statusCode, statusMessage) = await _movieService.SaveMovieAsync(dto);

        //    if (statusCode == "Y")
        //    {
        //        return Ok(new { Success = true, Message = statusMessage });
        //    }
        //    else
        //    {
        //        return BadRequest(new { Success = false, Message = statusMessage });
        //    }
        //}

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] MovieDto dto)
        {
            if (dto == null)
            {
                return BadRequest(ApiResponse<string>.FailureResponse("Movie data is required"));
            }

            try
            {
                // var (statusCode, statusMessage) = await _movieService.SaveMovieAsync(dto);//XML
                var (statusCode, statusMessage) = await _movieService.SaveMovieJsonAsync( dto); //JSON
                if (statusCode == "Y")
                {
                    return Ok(ApiResponse<string>.SuccessResponse(null, statusMessage));
                }
                else
                {
                    return BadRequest(ApiResponse<string>.FailureResponse(statusMessage));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Add: {ex.Message}"); // Or use ILogger
                return StatusCode(500, ApiResponse<string>.FailureResponse("An unexpected error occurred."));
            }
        }

    }

}