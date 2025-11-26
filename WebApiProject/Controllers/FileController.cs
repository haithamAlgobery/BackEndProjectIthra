using Infrastructure.DtoModels.DtoFile;
using Infrastructure.Helpers;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace WebApiProject.Controllers
{
    [Route("api/file")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly AppSettings _settings;

        public FileController(IFileServices fileServices, IHostingEnvironment hosting,IOptions<AppSettings> options)
        {
            _fileServices = fileServices;
            _hosting = hosting;
            _settings = options.Value;
           
        }

        public IFileServices _fileServices { get; }

        public IHostingEnvironment _hosting { get; }
      

        [HttpPost]
        [Authorize]
       public async Task<IActionResult> CreateNewFile([FromForm]DtoOperationsFile model)
        {
           if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _fileServices.CreateNewFile(model, userId, Path.Combine(_hosting.WebRootPath, _settings.Paths.UploadFileDawnilod));
       
        if(!result.IsSccess)
                return BadRequest(result.Message);

        return Ok(result.Data);
        
        }


        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateDataFile([FromForm]DtoUpdateFile Model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _fileServices.UpdateDataFile(Model, userId!, Path.Combine(_hosting.WebRootPath,_settings.Paths.UploadFileDawnilod));

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result);

        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteFile(string id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            string result = await _fileServices.DeleteFile(id, userId!, Path.Combine(_hosting.WebRootPath, _settings.Paths.UploadFileDawnilod));

            if (!string.IsNullOrEmpty(result))
            {
                return BadRequest(result);
            }
             return NoContent();
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetFileById(string id)
        {

            var result= await _fileServices.GetFileById(id);
            if (result == null)
                return BadRequest("Error : Not File Id");
            return Ok(result);
        }

        [HttpGet("by-contentid")]
        public async Task<IActionResult> GetFilesByContentId(string contentId)
        {
            var result=await _fileServices.GetFilesByIdContent(contentId);
            if (!result.IsSccess)
                return BadRequest(result.Message);
            else 
                return Ok(result.Data);
        }
       
        
    
    }
}
