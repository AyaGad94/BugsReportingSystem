using BRS.BLL.DTOs.Users;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Users;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    /// <summary>
    /// Project's Roles endpoints. 1_Admin, 2_Developer, 3_Tester
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : BaseController
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _roleService = roleService;
        }

        // GET: api/roles
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return LocalizedSuccess("RolesRetrievedSuccess", roles);
        }

        // GET: api/roles/{id}
        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Get(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null)
                return LocalizedFailure("RoleNotFound"); 

            return LocalizedSuccess("RoleRetrievedSuccess", role);
        }

        // POST: api/roles
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] RoleDto roleDto)
        {
            if (!ModelState.IsValid)
                return LocalizedFailure("InvalidRoleData");

            var createdRole = await _roleService.CreateRoleAsync(roleDto);
            return LocalizedSuccess("RoleCreatedSuccess", createdRole);
        }

        // PUT: api/roles/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] RoleDto roleDto)
        {
            if (!ModelState.IsValid)
                return LocalizedFailure("InvalidRoleData");

            if (id != roleDto.RoleId)
                return LocalizedFailure("RoleIdMismatch");

            var updated = await _roleService.UpdateRoleAsync(roleDto);
            if (!updated)
                return LocalizedFailure("RoleNotFound"); 

            return LocalizedSuccess("RoleUpdatedSuccess");
        }

        // DELETE: api/roles/{id}
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _roleService.DeleteRoleAsync(id);
            if (!deleted)
                return LocalizedFailure("RoleNotFound"); 

            return LocalizedSuccess("RoleDeletedSuccess");
        }
    }
}
