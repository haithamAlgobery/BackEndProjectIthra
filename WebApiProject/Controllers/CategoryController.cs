using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.Roles;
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
    [Route("api/category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppSettings _settings;

        public CategoryController(ICategoryServices categoryServices, IHostingEnvironment hosting, IOptions<AppSettings> options)
        {
            _categoryServices = categoryServices;
            _hosting = hosting;
            _settings = options.Value;
        }

        public ICategoryServices _categoryServices { get; }
        public IHostingEnvironment _hosting { get; }

        [HttpGet]
        public async Task<IActionResult> GetAllCategorys()
        {

            return Ok(await _categoryServices.GetAllCategoriesAsync());
        }
        [HttpPost]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> CreateNewCategory([FromForm]DtoCreatedNewCategory model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var reuslt = await _categoryServices.CreateNewCategoryAsync(model, userId, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadImageCategory));

            if (!reuslt.IsSccess)
                return BadRequest(reuslt.Message);

            return Ok(reuslt);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(string id)
        {
            var category = await _categoryServices.GetCategoryById(id);

            if (category == null)
                return NotFound("Is Not Id");
            else
                return Ok(category);

        }
        [HttpPut("{id}")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> UpdateCategory(string id,[FromForm] DtoCreatedNewCategory model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var reuslt = await _categoryServices.UpdateDataCategory(model, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadImageCategory), id);

            if (!reuslt.IsSccess)
                return BadRequest(reuslt.Message);

            return Ok(reuslt);
        }


        [HttpDelete("{id}")]
        [Authorize]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public async Task<IActionResult> DeletedCategory(string id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var reuslt = await _categoryServices.DeleteCategoryAsync(id, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadImageCategory));

            if (!reuslt)
                return BadRequest("Error: Invalid Category ID.");

            return NoContent();
        }
        [HttpGet("main")]
        public async Task<IActionResult> GetMainCategories()
        {
            return Ok(await _categoryServices.GetMainCategories());
        }

        [HttpGet("hierarchy")]
        public async Task<IActionResult> GetCategoryHierarchy()
        {
            Console.WriteLine("send---------------------");
            return Ok(await _categoryServices.GetCategoryHierarchy());
        }
        [HttpGet("{id}/Children")]
        public async Task<IActionResult> GetChildrenCategory(string id)
        {
            var category = await _categoryServices.GetCategoryById(id);

            if (category == null)
                return BadRequest("Error: Invalid Category ID.");
            else
                return Ok(await _categoryServices.GetChildrenCategory(id));
        }


    }
}
