using Infrastructure.DtoModels.DtoReport;
using Infrastructure.Helpers;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.Services.ManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApiProject.Controllers
{
    [Route("api/report")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        public ReportController(IReportServices reportServices)
        {
            _reportServices = reportServices;
        }

        public IReportServices _reportServices { get; }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateNewReport(DtoCreateNewReport model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            model.UserId= User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            
            var result = await _reportServices.ProcessingCreateNewReport(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }
       

        [HttpPost("browse")]
        [Authorize(Roles = $"{RoleName.Admin}")]

        public async Task<IActionResult> GetDataBrowsingReport(DtoModelBrowsingReport model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result=await _reportServices.ProcessingGetBrowsingReport(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);

        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{RoleName.Admin}")]

        public async Task<IActionResult> GetReportById(string id)
        {
            var result= await _reportServices.ProcessingGetReportById(id);
            if (result is null)
                return BadRequest("Report Id Is Not Found");
            return Ok(result);
        }

        [HttpPut]
        [Authorize(Roles = $"{RoleName.Admin}")]

        public async Task<IActionResult> SwitchActiveReport(DtoModelSwitchActive model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _reportServices.ProcessingSwitchActive(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = $"{RoleName.Admin}")]

        public async Task<IActionResult> DeleteReport(string id)
        {
            var result=await _reportServices.ProcessingDeleteReport(id);
            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);

            return NoContent();
            
        }



    }
}
