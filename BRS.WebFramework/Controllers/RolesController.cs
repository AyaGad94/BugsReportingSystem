using BRS.BLL.DTOs;
using BRS.BLL.Interfaces;
using BRS.DAL.Models;
using BRS.DAL.UnitOfWork;
using Microsoft.AspNetCore.Mvc;


namespace BRS.WebFramework.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController: ControllerBase
    {

        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // GET: api/roles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll()
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles);
        }

        // GET: api/roles/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<RoleDto>> GetById(int id)
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role == null)
                return NotFound();

            return Ok(role);
        }

        // POST: api/roles
        [HttpPost]
        public async Task<ActionResult> Create(RoleDto dto)
        {
            await _roleService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = dto.RoleId }, dto);
        }

        // PUT: api/roles/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, RoleDto dto)
        {
            var existing = await _roleService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _roleService.UpdateAsync(id, dto);
            return NoContent();
        }

        // DELETE: api/roles/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existing = await _roleService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _roleService.DeleteAsync(id);
            return NoContent();
        }
    }
}
