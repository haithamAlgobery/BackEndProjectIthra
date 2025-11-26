using Infrastructure.DtoModels.DtoTag;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApiProject.Controllers
{
    [Route("api/tags")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        public TagsController(ITagServices tagServices)
        {
            _tagServices = tagServices;
        }

        public ITagServices _tagServices { get; }




        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateTagsContent(string id,[FromBody] TagsUpdateDto model)
        {
            model.ContentId = id;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            var result = await _tagServices.UpdateTagsTheContent(model, userId!);

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }




        [HttpGet("{id}")]
        public async Task<IActionResult> GetTagsByIdContent(string id)
        {
      

            var result = await _tagServices.GetTagsByIdContent(id);

            if (!result.IsSccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);

        }

    }
}
