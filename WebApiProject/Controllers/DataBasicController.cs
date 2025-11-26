using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.Helpers;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.Services.ManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
namespace WebApiProject.Controllers
{
    [Route("api/databasic")]
    [ApiController]
    public class DataBasicController : ControllerBase
    {
        private readonly IDataBasicServices _dataBasicServices;
        private readonly IHostingEnvironment _hosting;
        private readonly AppSettings _settings;
        public DataBasicController(IDataBasicServices dataBasicServices, IHostingEnvironment hosting,IOptions<AppSettings> options)
        {
            _dataBasicServices = dataBasicServices;
            _hosting = hosting;
            _settings = options.Value;
        }
        [HttpGet]
        public async Task<IActionResult> GetDataBasic()
        {
            return Ok(await _dataBasicServices.GetDataBasicWeb());
        }
        [HttpPut]
       [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> UpdateDataBasic([FromForm]DtoUpdateDataBasic model)
        {
            if (!ModelState.IsValid)
               return BadRequest(ModelState);

            model.PathRoot = Path.Combine(_hosting.WebRootPath,_settings.Paths.UploadFileDataBasic);

            var reuslt = await _dataBasicServices.UpdateDataBasic(model);

            if (!reuslt.IsSccess)
                return BadRequest(reuslt.Message);

            return Ok(reuslt.Data);
        }
    }
}
