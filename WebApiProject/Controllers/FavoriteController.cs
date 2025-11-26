using Infrastructure.DtoModels.DtoFavorite;
using Infrastructure.DtoModels.DtoReaction;
using Infrastructure.Services.IManagerServices;
using Infrastructure.Services.ManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApiProject.Controllers
{
    [Route("api/favorite")]
    [ApiController]
    public class FavoriteController : ControllerBase
    {
        public FavoriteController(IFavoriteServices favoriteServices)
        {
            _favoriteServices = favoriteServices;
        }

        public IFavoriteServices _favoriteServices { get; }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ActionFavorite(DtoRequestFavorite model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            model.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _favoriteServices.ProcessingRequstFavorite(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result);
        }
        [HttpPost("filter")]
        [Authorize]
        public async Task<IActionResult> GetFavoriteLasy(DtoRequsetGetDataFavorite model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            model.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _favoriteServices.ProcessingGetDataFavoriteLazy(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }
    }
}
