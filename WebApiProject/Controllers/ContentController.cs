using Infrastructure.DtoModels.DtoContent;
using Infrastructure.Helpers;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.Services.ManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
namespace WebApiProject.Controllers
{
    [Route("api/content")]
    [ApiController]
    public class ContentController : ControllerBase
    {
        private readonly AppSettings _settings;
        private readonly IContentBrowserServices _contentBrowserServices;
        public ContentController(IContentServices contentServices, IHostingEnvironment hosting, IOptions<AppSettings> options, IContentBrowserServices contentBrowserServices)
        {
            _contentServices = contentServices;
            _hosting = hosting;
            _settings = options.Value;
            _contentBrowserServices = contentBrowserServices;
        }

        public IContentServices _contentServices { get; }

        public IHostingEnvironment _hosting { get; }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreatedNewContent([FromForm] DtoCreateNewContent model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _contentServices.CreateNewContent(model, userId, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadFileContent));

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);

        }


        [HttpGet("{Id}")]
        public async Task<IActionResult> GetContentById(string Id)
        {
            var result = await _contentServices.GetContentById(Id,false);
            if (result == null)
                return BadRequest("Error: Invalid Content ID.");

            return Ok(result);

        }

        [HttpGet("{Id}/Admin")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetContentByIdTheAdmin(string Id)
        {
            var result = await _contentServices.GetContentById(Id,true);
            if (result == null)
                return BadRequest("Error: Invalid Content ID.");

            return Ok(result);

        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateDataContent(string id,[FromForm]DtoUpdateContent model)
        {
            model.IdContent = id;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _contentServices.UpdateContent(model, userId!, Path.Combine(_hosting.WebRootPath,_settings.Paths.UpLoadFileContent));

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);

        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteContent(string id)
        {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            string result = await _contentServices.DeleteContent(id, userId!, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadFileContent), Path.Combine(_hosting.WebRootPath, _settings.Paths.UploadFileDawnilod),false);

            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);
            return NoContent();
        }

        [HttpGet("{id}/full")]
        public async Task<IActionResult> GetFullContent(string id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _contentBrowserServices.GetFullDataContent(id, userId!,false);

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }


        [HttpPost("browse")]
        public async Task<IActionResult> GetDataBrowsing([FromBody] DtoModelBrowsing model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _contentBrowserServices.ProcessingDataBrowsing(model, userId!);

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

        [HttpPost("suggestions")]
        public async Task<IActionResult> GetSuggestedContent([FromBody] DtoModelSuggestedContent model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            model.CurrentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _contentBrowserServices.ProcessingGetSuggestedContentsAsync(model);

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);

        }

        [HttpPost("admin/browse")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetDataBrowsingByAdmin([FromBody] DtoModelBrowsingByAdmin model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _contentBrowserServices.ProcessingDataBrowsingByAdmin(model);

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

        [HttpGet("{id}/admin/full")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> GetFullContentByAdmin(string id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _contentBrowserServices.GetFullDataContent(id, userId!, true);

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

        [HttpPatch("{id}/admin/switch-actived")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> SwitchActivedContent(string id,bool isActive)
        {
            string? result=await _contentServices.ProcessingSwitchActiveContent(id,isActive);
            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);
            return Ok();
        }

        [HttpDelete("{id}/admin")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> DeleteContentByAdmin(string id)
        {
            string result = await _contentServices.DeleteContent(id, "", Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadFileContent), Path.Combine(_hosting.WebRootPath, _settings.Paths.UploadFileDawnilod), true);

            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);
            return NoContent();
        }
        [HttpGet("seo/{id}")]
        public async Task<IActionResult> GetDataSEOByContentId(string id)
        {
            var contentSeo=await _contentServices.GetSEOById(id);
            if (contentSeo == null)
                return BadRequest("Content Id Not Found");
            return Ok(contentSeo);
        }


    }
}
