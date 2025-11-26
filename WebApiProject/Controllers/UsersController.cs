using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.DtoModels.DtoRole;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Runtime;
using System.Security.Claims;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace WebApiProject.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserServices _userServices;
        private readonly IRoleServices _roleServices;
        private readonly AppSettings _settings;
        private  IHostingEnvironment _hosting { get; }
        public UsersController(IUserServices userServices, IHostingEnvironment hosting, IOptions<AppSettings> options, IRoleServices roleServices)
        {
           _userServices = userServices;
            _settings = options.Value;
            _hosting = hosting;
            _roleServices = roleServices;
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var getUser = await _userServices.ProcessingGetUserById(id);
            if (getUser == null)
                return BadRequest($"User Id Not Found ");

            return Ok(getUser);
        }

        [HttpGet("by-username")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetUserByUserName([FromQuery] string userName)
        {
            var getUser = await _userServices.ProcessingGetUserByUserName(userName);
            if (getUser == null)
                return BadRequest($"User Name Not Found ");

            return Ok(getUser);
        }

        [HttpGet("by-email")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetUserByEmail([FromQuery]string email)
        {
            var getUser = await _userServices.ProcessingGetUserByEmail(email);
            if (getUser == null)
                return BadRequest($"User Email Not Found ");

            return Ok(getUser);
        }
        [HttpPost("browse")]
      [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetUsersByBrowsing([FromBody] DtoModelBrowsingUser model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _userServices.ProcessingGetBrowsingUsers(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);

        }
        [HttpPut("reset-password")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> ChangePasswordUser([FromBody] DtoChangePasswordByAdmin model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _userServices.ProcessingChangePassword(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);

        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> ChangeActivedUser(string id,[FromBody] DtoChangeActiveUser model)
        {
          model.UserId = id;

            var result = await _userServices.ProcessingChangeActive(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result);

        }
        
        
        [HttpDelete("{userId}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> DeletedUser(string userId)
        {

            string result = await _userServices.ProcessingDeletedUserByUserId(userId, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadFile));

            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);

            return NoContent();

        }

        [Authorize]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateDataUser([FromBody] DtoUpdateDataUser model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            model.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userServices.UpdateDataUser(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);

        }
        [Authorize]
        [HttpPut("me/update-image")]
        public async Task<IActionResult> UpdateImage([FromForm] DtoUpdateImage model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            model.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            model.RootPath = Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadFile);
            var result = await _userServices.ProcessingUpdateImage(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }


        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Ok(await _userServices.GetMeData(userId!));
        }
        [HttpGet("me/roles")]
        [Authorize()]
        public async Task<IActionResult> GetMeRols()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _roleServices.GetRoleUserByUserId(userId!);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }
        [Authorize]
        [HttpPut("me/change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] DtoChangePassword model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var reuslt = await _userServices.ChangePasswordMe(model, userId!);

            if (reuslt != "")
                return BadRequest(reuslt);

            return Ok("Password changed successfully.");

        }


        [HttpPost("{id}/role/{roleName}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> AddNewRole(string id,string roleName)
        {
           
            var result = await _roleServices.ProcessingAddRoleNew(id,roleName);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);

        }
        [HttpDelete("{id}/role/{roleName}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> DeleteRole(string id, string roleName)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _roleServices.ProcessingDeleteRole(id, roleName);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return NoContent();

        }

        [HttpGet("{id}/roles")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetRolsUserByIdUser(string id)
        {
            var result = await _roleServices.GetRoleUserByUserId(id);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpGet("view/{userName}")]
        public async Task<IActionResult> ViewUser(string userName)
        {
            var result = await _userServices.ViewUser(userName);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

    }
}
