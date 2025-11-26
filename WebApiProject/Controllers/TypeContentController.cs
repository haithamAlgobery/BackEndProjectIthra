using Infrastructure.DtoModels.DtoTypeContent;
using Infrastructure.Roles;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers
{
    [Route("api/typecontent")]
    [ApiController]
    public class TypeContentController : ControllerBase
    {
        public TypeContentController(ITypeContentServices typeContent)
        {
            _typeContent = typeContent;
        }

        public ITypeContentServices _typeContent { get; }

        [HttpPost]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> CreateNewType(DtoGetTypeContent model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _typeContent.CreateNewTypeContent(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);
            else
                return Ok(result);

        }

        [HttpGet("{code}")]
        public async Task<IActionResult> GetTypeByCode(string code)
        {
            DtoGetTypeContent type = await _typeContent.GetTypeContentByCode(code);
            if (type == null)
                return BadRequest("error from code");
            else
                return Ok(type);

        }
        [HttpGet]
        public async Task<IActionResult> GetAllContentType()
        {
            return Ok(await _typeContent.GetAllTypesContentAsync());
        }
        [HttpDelete("{code}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> DeletedContentType(string code)
        {

            bool result = await _typeContent.DeletedTypeContent(code);
            if (!result)
                return BadRequest("error from code");
            else
                return NoContent();

        }


    }
}
