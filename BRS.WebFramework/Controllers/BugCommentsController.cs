using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    /// <summary>
    /// ParentCommentId Value = Null means this comment is Parent Comment not a reply
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BugCommentsController : BaseController
    {
        private readonly IBugCommentService _service;

        public BugCommentsController(IBugCommentService service, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _service = service;
        }
        [HttpPost("upvote")]
        public async Task<IActionResult> Upvote([FromBody] VoteRequestDto request)
        {
            var success = await _service.VoteAsync(request.Id, request.UserId, true);

            if (!success)
                return LocalizedFailure("CommentNotFound");

            return LocalizedSuccess("CommentUpvotedSuccess");
        }

        [HttpPost("downvote")]
        public async Task<IActionResult> Downvote([FromBody] VoteRequestDto request)
        {
            var success = await _service.VoteAsync(request.Id, request.UserId, false);

            if (!success)
                return LocalizedFailure("CommentNotFound");

            return LocalizedSuccess("CommentDownvotedSuccess");
        }

        [HttpGet("bug/{bugId}/threaded")]
        public async Task<IActionResult> GetThreadedByBugId(int bugId)
        {
            var comments = await _service.GetThreadedCommentsByBugIdAsync(bugId);

            if (comments == null || !comments.Any())
            {
                return Ok(new
                {
                    data = Array.Empty<object>(),
                    message = _localizer["CommentsNotFound"].Value
                });
            }

            return Ok(new
            {
                data = comments,
                message = _localizer["CommentsFetchedSuccess"].Value
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var comment = await _service.GetByIdAsync(id);
            return LocalizedResponse(comment, "CommentFetchedSuccess", "CommentNotFound");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBugCommentDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return LocalizedResponse(created, "CommentAddedSuccess", "CommentCreationFailed");
        }

        [HttpPost("{parentId}/replies")]
        public async Task<IActionResult> Reply(int parentId, [FromBody] CreateBugCommentDto dto)
        {
            dto.ParentCommentId = parentId;
            var created = await _service.CreateAsync(dto);
            return LocalizedResponse(created, "ReplyAddedSuccess", "ReplyCreationFailed");
        }

        [HttpPut("{id}")]
         public async Task<IActionResult> Update(int id, [FromBody] CreateBugCommentDto dto)
          {
            try
            {
                var updated = await _service.UpdateAsync(id, dto);

                if (!updated)
                    return LocalizedResponse<object>(null, "CommentNotFound", "CommentNotFound");

                return LocalizedResponse<bool>(true, "CommentUpdatedSuccess", "CommentUpdatedFailed");
            }
            catch (ArgumentException)
            {
                return LocalizedResponse<object>(null, "ParentCommentNotFound", "ParentCommentNotFound");
            }
            catch (InvalidOperationException)
            {
                return LocalizedResponse<object>(null, "ReplyDepthNotAllowed", "ReplyDepthNotAllowed");
            }
          }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return LocalizedFailure("CommentNotFound");

            return LocalizedSuccess("CommentDeletedSuccess");
        }
    }
}
