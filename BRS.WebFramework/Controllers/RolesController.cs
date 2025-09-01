using BRS.BLL.DTOs.Users;
using BRS.BLL.Services.Users;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;


namespace BRS.WebFramework.Controllers
{


    /// <summary>
    /// Project's Roles endpoints. 1_Admin, 2_Developer, 3_Tester
    /// </summary>

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {

        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // GET: api/roles
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        // GET: api/roles/{id}
        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<RoleDto>> Get(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null) return NotFound();
            return Ok(role);
        }

        // POST: api/roles
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<RoleDto>> Create([FromBody] RoleDto roleDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdRole = await _roleService.CreateRoleAsync(roleDto);
            return CreatedAtAction(nameof(Get), new { id = createdRole.RoleId }, createdRole);

        }

        // PUT: api/roles/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] RoleDto roleDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (id != roleDto.RoleId) return BadRequest("ID mismatch");

            var updated = await _roleService.UpdateRoleAsync(roleDto);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/roles/{id}
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _roleService.DeleteRoleAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
