using Infrastructure.DtoModels.DtoEmail;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers
{
    [Route("api/email")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailIntegrationService _emailIntegrationService;

        public EmailController(IEmailIntegrationService emailIntegrationService)
        {
            _emailIntegrationService = emailIntegrationService;
        }

        [HttpPost("send")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> SendCustomEmail([FromForm] EmailIntegrationDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _emailIntegrationService.ProcessingSendEmail(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

    }
}
