using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GetDataController : ControllerBase
    {
        private readonly GetDataService _getDataService;

        public GetDataController(GetDataService getDataService)
        {
            _getDataService = getDataService;
        }

        //    [HttpGet]
        //    public async Task<ActionResult<IEnumerable<GetDataDto>>> Get()
        //    {
        //        var data = await _getDataService.GetDataAsync();
        //        return Ok(data);
        //    }
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetDataDto>>> Get()
        {
            try
            {
                var data = await _getDataService.GetDataAsync();

                if (data == null)
                {
                    return NotFound(); 
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in GetDataController: {ex.Message}");

                return StatusCode(500, "Internal server error occurred");
            }
        }
    }
}