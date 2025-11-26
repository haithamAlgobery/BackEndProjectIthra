using Infrastructure.DtoModels.DtoView;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace WebApiProject.Controllers
{
    [Route("api/view")]
    [ApiController]
    public class ViewController : ControllerBase
    {
        private readonly IViewService _viewService;
        public ViewController(IViewService viewService) => _viewService = viewService;

        // Bulk endpoint
        [HttpPost("bulk")]
        public async Task<IActionResult> RegisterViewsBulk([FromBody] RegisterViewsRequest request)
        {
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var result = await _viewService.RegisterViewsAsync(request.ContentIds, userId, ip);
            return Ok(result);
        }

        // Single endpoint
        [HttpPost("{contentId}")]
        public async Task<IActionResult> RegisterSingleView([FromRoute] string contentId)
        {
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var inserted = await _viewService.RegisterSingleViewAsync(contentId, userId, ip);
            if (inserted) return Ok(new { inserted = true });
            return NoContent();
        }

    }
}
