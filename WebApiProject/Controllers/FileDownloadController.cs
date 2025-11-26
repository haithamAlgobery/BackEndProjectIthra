using Infrastructure.DtoModels.DtoFileDownload;
using Infrastructure.Helpers;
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
    [Route("api/filedownload")]
    [ApiController]
    public class FileDownloadController : ControllerBase
    {
        private readonly AppSettings _settings;

        public FileDownloadController(IFileServices fileServices, IHostingEnvironment hosting, IWebHostEnvironment env, IFileDownloadServices fileDownloadServices, IOptions<AppSettings> options)
        {
            _fileServices = fileServices;
            _hosting = hosting;
            _env = env;
            _fileDownloadServices = fileDownloadServices;
            _settings = options.Value;
        }

        public IFileServices _fileServices { get; }

        public IHostingEnvironment _hosting { get; }
        public IWebHostEnvironment _env { get; }
        public IFileDownloadServices _fileDownloadServices { get; }

        [HttpGet("{fileId}/download-file")]
        [Authorize]
        public async Task<IActionResult> DownloadFile(string fileId)
        {
            var getfile = await _fileServices.GetFileById(fileId);
            if (getfile == null)
                return BadRequest("Error : Not File Id");


            var fullPath = Path.Combine(_env.WebRootPath, _settings.Paths.UploadFileDawnilod + "/" + getfile.Path);

            if (!System.IO.File.Exists(fullPath))
                return BadRequest("File is Deleted");

            //Create New Download File

            await _fileDownloadServices.CreateNewFileDownload(
            new DtoCreateNewDownloadFile
            { UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!, FileId = getfile.Id }
            );


            var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);


            return File(fileBytes, "application/octet-stream", getfile.Path);

        }


    }
}
