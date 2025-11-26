using Infrastructure.DtoModels.DtoRegistry;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using System.Security.Claims;
using System.Threading;

namespace WebApiProject.Controllers
{
    [Route("api/user-notifications")]
    [ApiController]
    public class UserNotificationsController : ControllerBase
    {
        private readonly IRegistryServices _registeredServices;

        public UserNotificationsController(IRegistryServices registeredServices)     
        {
           _registeredServices = registeredServices;
        }


        [HttpPost]
       [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> CreartNewRegistr(CreateNewRegistryDto model)
        {

            if (!ModelState.IsValid)
           return BadRequest(ModelState);

            var result = await _registeredServices.ProcessingCreateNewRegistrUser(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);

        }

        [HttpGet()]
        [Authorize]
        public async Task<IActionResult> GetAllDataRegistr(bool? isRead)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result=await _registeredServices.ProcessingGetAllRegistrsByUserId(userId!,isRead);
            if(!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpGet("{userId}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetAllDataRegistrByAdmin(string userId, bool? isRead)
        {
            
            var result = await _registeredServices.ProcessingGetAllRegistrsByUserId(userId!, isRead);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpPatch("{id}/read")]
        [Authorize]
        public async Task<IActionResult> MarkMessageAsReadById(string id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        string? result=  await _registeredServices.ProcessingMarkMessageAsReadByIdAsync(id, userId!);

            if(!string.IsNullOrEmpty(result))
                return BadRequest(result);  

            return Ok();
        }

        [HttpPatch("read-all")]
        [Authorize]
        public async Task<IActionResult> MarkMessageAsRead()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            await _registeredServices.MarkMessagesAsReadAsync(userId!);

            return Ok();
        }



    }
}
