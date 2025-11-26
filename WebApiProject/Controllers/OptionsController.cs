using Infrastructure.Helpers;
using Infrastructure.SettingsClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Infrastructure.SettingsClass.ValidationSettings;

namespace WebApiProject.Controllers
{
    [Route("api/options")]
    [ApiController]
    public class OptionsController : ControllerBase
    {
        private readonly AppSettings _settings;
        private readonly ValidationSettings _validationSettings;
        public OptionsController(IOptions<AppSettings> options, IOptions<ValidationSettings> optionsValidion)
        {
            _settings = options.Value;
            _validationSettings = optionsValidion.Value;
        }

       
        [HttpGet("sort")]
        public IActionResult GetSort()
        {
            return Ok(SortData.GetSortOptions());
        }
        [HttpGet("Limits")]
        public IActionResult GetLimits()
        {
            return Ok(_settings.Limits);
        }

        [HttpGet("Validation")]
        public IActionResult GetValidation()
        {
            
            return Ok(_validationSettings);
        }
    }
}
