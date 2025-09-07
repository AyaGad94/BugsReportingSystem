using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BugAttachmentsController : BaseController
    {
        private readonly IBugAttachmentService _service;

        public BugAttachmentsController(
            IBugAttachmentService service,
            IStringLocalizer<SharedResource> localizer
        ) : base(localizer)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var attachments = await _service.GetAllAsync();
            return LocalizedResponse(attachments, "BugAttachmentsFetchedSuccess", "BugAttachmentsNotFound");
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetById(int id)
        {
            var attachment = await _service.GetByIdAsync(id);
            if (attachment == null)
                return LocalizedResponse<BugAttachmentDto?>(null, "BugAttachmentNotFound", "BugAttachmentNotFound");

            return LocalizedResponse(attachment, "BugAttachmentFetchedSuccess", "BugAttachmentNotFound");
        }

        [HttpGet("bug/{bugId}")]
        public async Task<IActionResult> GetByBugId(int bugId)
        {
            var attachments = await _service.GetByBugIdAsync(bugId);
            return LocalizedResponse(attachments, "BugAttachmentsFetchedSuccess", "BugAttachmentsNotFound");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BugAttachmentDto dto)
        {
            var created = await _service.AddAsync(dto);
            return LocalizedResponse(created, "BugAttachmentCreatedSuccess", "BugAttachmentCreationFailed");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BugAttachmentDto dto)
        {
            if (id != dto.Id)
                return LocalizedFailure("InvalidAttachmentId");

            var updated = await _service.UpdateAsync(dto);
            if (updated == null)
                return LocalizedResponse<BugAttachmentDto?>(null, "BugAttachmentNotFound", "BugAttachmentNotFound");

            return LocalizedResponse(updated, "BugAttachmentUpdatedSuccess", "BugAttachmentUpdateFailed");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return LocalizedResponse<bool>(false, "BugAttachmentNotFound", "BugAttachmentDeleteFailed");

            return LocalizedResponse(true, "BugAttachmentDeletedSuccess", "BugAttachmentDeleteFailed");
        }
    }
}
