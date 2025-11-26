using Infrastructure.DtoModels.DtoTypeReport;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers
{
    [Route("api/report-type")]
    [ApiController]
    public class ReportTypeController : ControllerBase
    {
        public ReportTypeController(IReportTypeServices reportTypeServices)
        {
            _reportTypeServices = reportTypeServices;
        }

        public IReportTypeServices _reportTypeServices { get; }


        [HttpPost]
      [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> CreateNewReportType(DtoCreateAndUpdateTypeReport model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result =await _reportTypeServices.CreateNewReportType(model);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _reportTypeServices.GetAllReportTypes());
        }

        [HttpGet("{id}")]
     
        public async Task<IActionResult> GetDataById(string id)
        {
         var result=await _reportTypeServices.GetReportTypeById(id);
            if (result == null)
                return BadRequest("Id Report Type Not Found");
            else
                return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> UpdateData(string id,[FromBody]DtoCreateAndUpdateTypeReport model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            model.Id=id;

            var result = await _reportTypeServices.UpdateReportType(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);
            else
                return Ok(result.Data);


        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> DeletedReportType(string id)
        {
            var result =await _reportTypeServices.DeletedReportType(id);
            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);
            else
                return NoContent();

        }
    }
}
