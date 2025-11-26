using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers
{
    [Route("api/roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleServices _roleServices;

        public RolesController(IRoleServices roleServices)
        {
            _roleServices = roleServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            return Ok(await _roleServices.GetAllRoleAsync());
        }


        [HttpGet("GetRolesIsUserActive/{userId}")]
        public async Task<IActionResult> GetUserRolesIsActive(string userId)
        {

            var result = await _roleServices.ProcessingGetUserRolesAsync(userId);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

    }
}
