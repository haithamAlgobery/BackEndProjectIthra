using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApiProject.Controllers
{
    [Route("api/resource")]
    [ApiController]
    public class ResourceController : ControllerBase
    {
        public ResourceController(IResourceServives resourceServives)
        {
            _resourceServives = resourceServives;
        }

        public IResourceServives _resourceServives { get; }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateNewResource(DtoOperationsResource model)
        {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result=await _resourceServives.CreateNewResource(model,userId!);
           
            if (!result.IsSccess) 
                return BadRequest(result.Message);

            return Ok(result.Data);
        }


        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateResource(string id, [FromBody] DtoOperationsResource model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _resourceServives.UpdateResource(id,model, userId!);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetResourceById(string id)
        {
            var result=await _resourceServives.GetResourceById(id);
            if (result == null)
                return BadRequest("Error : Id not Found");
            return Ok(result);
        }



        [HttpGet("by-contentid")]
        public async Task<IActionResult> GetResourceByIdContent(string contentId)
        {
            var result=await _resourceServives.GetResourceToContent(contentId);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteResouce(string id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            string result=  await _resourceServives.DeleteResource(id,userId!);

            if(!string.IsNullOrEmpty(result))
                return BadRequest(result);

            return NoContent();


        }
    }
}
