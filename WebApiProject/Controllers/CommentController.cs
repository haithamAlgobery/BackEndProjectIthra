
using Infrastructure.DtoModels.DtoComment;
using Infrastructure.Services.IManagerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApiProject.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        public CommentController(ICommentServices commentServices)
        {
            _commentServices = commentServices;
        }

        private ICommentServices _commentServices { get; }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateNewComment(DtoOperationsComment model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            model.UserId = userId;
            var result = await _commentServices.ProcessingCreateNewComment(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }
       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(string id)
        {
            var result=await _commentServices.ProcessingGetCommentByIdDto(id);

            if (result == null)
                return BadRequest("Error : Id not Found");
            return Ok(result);
        }

        [HttpGet("by-contentid")]
        public async Task<IActionResult> GetCommentByIdConetnt(string contentId)
        {
            var result= await _commentServices.ProcessingDataCommentsByIdContent(contentId);
            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateDataComment(string id,[FromBody]DtoUpdateComment model)
        {
            model.CommentId = id;
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            model.UserId = userId;
            var result = await _commentServices.ProcessingUpdateDateComment(model);

            if (!result.IsSccess)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeletedComment(string id)
        {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            string result = await _commentServices.ProcessingDeletedCommentById(id, userId!);

            if (string.IsNullOrEmpty(result))
            return NoContent();
            else
                return BadRequest(result);
        }


    }
}
