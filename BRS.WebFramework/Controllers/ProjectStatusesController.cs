//using Microsoft.AspNetCore.Mvc;
//using BRS.BLL.DTOs.ProjectStatus;
//using BRS.BLL.Interfaces;
//using Microsoft.AspNetCore.Authorization;

//namespace BRS.WebFramework.Controllers
//{
//    [Authorize]
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ProjectStatusesController : ControllerBase
//    {
//        private readonly IProjectStatusService _projectStatusService;

//        public ProjectStatusesController(IProjectStatusService projectStatusService)
//        {
//            _projectStatusService = projectStatusService;
//        }

//        [HttpGet]
//        [Authorize(Policy = "AdminOnly")]
//        public async Task<IActionResult> GetAll()
//        {
//            var statuses = await _projectStatusService.GetAllAsync();
//            return Ok(statuses);
//        }

//        [HttpGet("{id}")]
//        //[Authorize(Policy = "AdminOnly")]
//        public async Task<IActionResult> GetById(int id)
//        {
//            var status = await _projectStatusService.GetByIdAsync(id);
//            if (status == null)
//                return NotFound();
//            return Ok(status);
//        }

//        [HttpPost]
//        [Authorize(Policy = "AdminOnly")]
//        public async Task<IActionResult> Create(ProjectStatusDto dto)
//        {
//            var created = await _projectStatusService.AddAsync(dto);
//            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
//        }

//        [HttpPut("{id}")]
//        [Authorize(Policy = "AdminOnly")]
//        public async Task<IActionResult> Update(int id, ProjectStatusDto dto)
//        {
//            dto.Id = id;
//            var updated = await _projectStatusService.UpdateAsync(dto);
//            if (updated == null)
//                return NotFound();
//            return Ok(updated);
//        }

//        [HttpDelete("{id}")]
//        [Authorize(Policy = "AdminOnly")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var success = await _projectStatusService.DeleteAsync(id);
//            if (!success)
//                return NotFound();
//            return Ok();
//        }
//    }
//}


using Microsoft.AspNetCore.Mvc;
using BRS.BLL.DTOs.ProjectStatus;
using BRS.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace BRS.WebFramework.Controllers
{
    /// <summary>
    /// Project Statuses endpoints. Possible values: 1_Delivered, 2_In Progress, 3_Canceled
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]

    public class ProjectStatusesController : ControllerBase
    {
        private readonly IProjectStatusService _projectStatusService;

        public ProjectStatusesController(IProjectStatusService projectStatusService)
        {
            _projectStatusService = projectStatusService;
        }

        /// <summary>
        /// Get all project statuses.
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var statuses = await _projectStatusService.GetAllAsync();
            return Ok(statuses);
        }

        /// <summary>
        /// Get a project status by its ID.
        /// </summary>
        [HttpGet("{id}")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetById(int id)
        {
            var status = await _projectStatusService.GetByIdAsync(id);
            if (status == null)
                return NotFound();
            return Ok(status);
        }

        /// <summary>
        /// Create a new project status.
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(ProjectStatusDto dto)
        {
            var created = await _projectStatusService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Update an existing project status.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, ProjectStatusDto dto)
        {
            dto.Id = id;
            var updated = await _projectStatusService.UpdateAsync(dto);
            if (updated == null)
                return NotFound();
            return Ok(updated);
        }

        /// <summary>
        /// Delete a project status by ID.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _projectStatusService.DeleteAsync(id);
            if (!success)
                return NotFound();
            return Ok();
        }
    }
}
