using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {

        private readonly IAnalyticsService _service;
        public AnalyticsController(IAnalyticsService service) => _service = service;

        [HttpGet("general")]
        public async Task<IActionResult> General([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
        {
            if (from.HasValue && to.HasValue && from > to)
                return BadRequest("Invalid date range.");

            return Ok(await _service.GetGeneralStatsAsync(from, to, ct));
        }

        [HttpGet("top-contents")]
        public async Task<IActionResult> TopContents([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int top = 10, CancellationToken ct = default)
        {
            if (top <= 0 || top > 100) top = 10;
            return Ok(await _service.GetTopContentsAsync(from, to, top, ct));
        }

        [HttpGet("top-users")]
        public async Task<IActionResult> TopUsers([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int top = 10, CancellationToken ct = default)
        {
            if (top <= 0 || top > 100) top = 10;
            return Ok(await _service.GetTopUsersAsync(from, to, top, ct));
        }

        [HttpGet("daily-usage")]
        public async Task<IActionResult> DailyUsage([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
        {
            if (from.HasValue && to.HasValue && from > to)
                return BadRequest("Invalid date range.");

            return Ok(await _service.GetDailyUsageAsync(from, to, ct));
        }

        [HttpGet("user-activity/{userId}")]
        public async Task<IActionResult> UserActivity(string userId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest("User ID is required.");

            return Ok(await _service.GetUserActivityAsync(userId, from, to, ct));
        }
    }
}
