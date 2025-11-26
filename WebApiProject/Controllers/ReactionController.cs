using Infrastructure.DtoModels.DtoReaction;
using Infrastructure.Helpers;
using Infrastructure.Services.IManagerServices;
using Infrastructure.Services.ManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApiProject.Controllers
{
    [Route("api/reaction")]
    [ApiController]
    public class ReactionController : ControllerBase
    {
        public ReactionController(IReactionServices reactionServices)
        {
            _reactionServices = reactionServices;
        }

        public IReactionServices _reactionServices { get; }


        [HttpPost("")]
       [Authorize]
        public async Task<IActionResult> ActionReaction( DtoOperationsReaction model)
        {
           
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
           model.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _reactionServices.ProcessingReactionNew(model);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result);
        }


    }
}
