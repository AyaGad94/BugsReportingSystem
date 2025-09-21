using BRS.API.Controllers;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Services.Bugs;
using BRS.WebFramework;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.WebFramework.Resources;

namespace BRS.WebFramework.Controllers
{



    /// <summary>
    ///  BugsSeverities . Possible values: 1_Critical, 2_High, 3_Medium,4_Low
    ///
    ///  BugsStatuses . Possible values: 1_ToDo, 2_In Review, 3_Done
    ///  
    ///  Bug Priorities . Possible values: 1_High, 2_Medium, 3_Low
    /// </summary>



    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : BaseController
    {
        private readonly IBugService _bugService;
        private readonly PdfReportService _pdfReportService;

      
        public BugsController(IBugService bugService,PdfReportService pdfReportService,IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _bugService = bugService;
            _pdfReportService = pdfReportService;
        }

        // POST /api/projects/{projectId}/bugs
        [HttpPost("/api/projects/{projectId}/bugs")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> CreateBug(int projectId, [FromBody] BugCreateDto dto)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return LocalizedResponse<object?>(null, "UserNotAuthorized", "UserNotAuthorized");
            }

            var userId = int.Parse(userIdClaim.Value);
            var bug = await _bugService.CreateAsync(projectId, dto, userId);

            return LocalizedResponse(bug, "BugCreatedSuccess", "BugCreationFailed");
        }

        // PUT /api/bugs/{bugId}
        [HttpPut("{bugId}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> UpdateBug(int bugId, [FromBody] BugUpdateDto dto)
        {
            var bug = await _bugService.UpdateAsync(bugId, dto);
            return LocalizedResponse(bug, "BugUpdatedSuccess", "BugNotFound");
        }

        // GET /api/bugs/{bugId}
        [HttpGet("{bugId}")]
        public async Task<IActionResult> GetBug(int bugId)
        {
            var bug = await _bugService.GetByIdAsync(bugId);
            return LocalizedResponse(bug, "BugFetchedSuccess", "BugNotFound");
        }

        // GET /api/bugs
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAllBugs()
        {
            var bugs = await _bugService.GetAllAsync();
            return LocalizedResponse(bugs, "BugsFetchedSuccess", "BugsNotFound");
        }

        // GET /api/bugs/story/{storyId}
        [HttpGet("story/{storyId}")]
        public async Task<IActionResult> GetBugsByStoryId(int storyId)
        {
            try
            {
                var result = await _bugService.GetByStoryIdAsync(storyId);

                if (result == null || !result.Any())
                {
                    // Always return 200 with empty array
                    return Ok(new
                    {
                        data = Array.Empty<object>(),
                        message = _localizer["BugsNotFound"].Value
                    });
                }

                return Ok(new
                {
                    data = result,
                    message = _localizer["BugsFetchedSuccess"].Value
                });
            }
            catch (InvalidOperationException ex)
            {
                return Ok(new
                {
                    data = Array.Empty<object>(),
                    message = _localizer["InvalidOperation"].Value,
                    details = ex.Message
                });
            }
            catch (KeyNotFoundException)
            {
                return Ok(new
                {
                    data = Array.Empty<object>(),
                    message = _localizer["BugsNotFound"].Value
                });
            }
        }

        // DELETE /api/bugs/{bugId}
        [HttpDelete("{bugId}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> DeleteBug(int bugId)
        {
            var result = await _bugService.DeleteAsync(bugId);
            return LocalizedResponse(result, "BugDeletedSuccess", "BugNotFound");

        }
        [HttpGet("export/bugs")]
        public async Task<IActionResult> ExportBugsReport()
        {
            var bugs = await _bugService.GetAllAsync();
            var pdfBytes = _pdfReportService.GenerateBugsTablePdf(bugs.ToList());
            return File(pdfBytes, "application/pdf", "BugsReport.pdf");
        }


    }
}
