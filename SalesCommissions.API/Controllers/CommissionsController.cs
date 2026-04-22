using Microsoft.AspNetCore.Mvc;
using SalesCommissions.Application.DTOs;
using SalesCommissions.Application.Interfaces;

namespace SalesCommissions.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommissionsController : ControllerBase
    {
        private readonly ICommissionService _service;

        public CommissionsController(ICommissionService service)
        {
            _service = service;
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] CommissionRequest request)
        {
            try
            {
                var result = await _service.CalculateAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}