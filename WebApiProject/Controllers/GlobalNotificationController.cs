using Infrastructure.DtoModels.DtoGlobalNotifications;
using Infrastructure.Roles;
using Infrastructure.Services.GlobalNotificationServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers
{
    [Route("api/global-notification")]
    [ApiController]
    public class GlobalNotificationController : ControllerBase
    {
        private readonly IGlobalNotificationService _globalNotificationService;

        public GlobalNotificationController(IGlobalNotificationService globalNotificationService)
        {
            _globalNotificationService = globalNotificationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GlobalNotificationDto>>> GetGlobalNotifications()
        {
            var notifications = await _globalNotificationService.GetAllAsync();
            return Ok(notifications);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GlobalNotificationDto>> GetGlobalNotification(string id)
        {
            var notification = await _globalNotificationService.GetByIdAsync(id);

            if (notification == null)
                return NotFound();

            return Ok(notification);
        }

        [HttpPost]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<ActionResult<GlobalNotificationDto>> CreateGlobalNotification(CreateAndUpdateGlobalNotificationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var created = await _globalNotificationService.CreateAsync(dto);

            if (!created.IsSccess)
                return BadRequest(created.Message);
            return Ok(created.Data);
        }



        [HttpPut("{id}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> UpdateGlobalNotification(string id, CreateAndUpdateGlobalNotificationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _globalNotificationService.UpdateAsync(id, dto);

            if (!updated.IsSccess)
                return BadRequest(updated.Message);


            return Ok(updated.Data);
        }

        [HttpDelete("{id}")]
       [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> DeleteGlobalNotification(string id)
        {
            string? result = await _globalNotificationService.DeleteAsync(id);
            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);

            return NoContent();
        }


        [HttpPut("replays/{id}")]
       [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> ReplaysGlobalNotification(string id)
        {
            int Replayscount = await _globalNotificationService.ReplaysGlobalNotification(id);
            if (Replayscount == -1)
                return BadRequest("Is Id Global Notification Not Found");


            return Ok(Replayscount);
        }

    }
}
