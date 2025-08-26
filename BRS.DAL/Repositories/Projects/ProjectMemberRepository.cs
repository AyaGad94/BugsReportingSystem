using BRS.DAL.Data;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Projects
{
    public class ProjectMemberRepository : GenericRepository<ProjectMember>, IProjectMemberRepository
    {
        private readonly Data.BRSDbContext _ctx;
        public async Task<ProjectMember?> GetByIdWithNamesAsync(int id)
        {
            return await _ctx.ProjectMembers
                   .Include(pm => pm.Project)
                  .Include(pm => pm.User)
                  .FirstOrDefaultAsync(pm => pm.Id == id);
        }

        public async Task<ProjectMember> GetWithDetailsAsync(int id)
        {
            return await _context.ProjectMembers
                .Include(pm => pm.Project)
                .Include(pm => pm.User)
                .FirstOrDefaultAsync(pm => pm.Id == id);
        }


        public ProjectMemberRepository(Data.BRSDbContext ctx) : base(ctx) => _ctx = ctx;

        public Task<bool> ExistsAsync(int projectId, int userId)
            => _ctx.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

        public Task<ProjectMember?> GetByProjectAndUserAsync(int projectId, int userId)
            => _ctx.ProjectMembers.FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

        public async Task<List<User>> GetUsersByProjectAsync(int projectId)
        {
            return await _ctx.ProjectMembers
                             .Where(pm => pm.ProjectId == projectId)
                             .Select(pm => pm.User)
                             .AsNoTracking()
                             .ToListAsync();
        }
        public async Task<ProjectMember?> GetAsync(int id)
        {
            return await _ctx.ProjectMembers.FindAsync(id);
        }
        public async Task<List<Project>> GetProjectsByUserAsync(int userId)
        {
            return await _ctx.ProjectMembers
                             .Where(pm => pm.UserId == userId)
                             .Select(pm => pm.Project)
                             .AsNoTracking()
                             .ToListAsync();
        }
        //public async Task<IEnumerable<User>> GetUsersByProjectIdAsync(int projectId)
        //{
        //    return await _ctx.ProjectMembers
        //        .Where(pm => pm.ProjectId == projectId)
        //        .Select(pm => pm.User)   // navigation property
        //        .Include(u => u.Role)    // include Role if you have Role navigation
        //        .ToListAsync();
        //}
        public async Task<IEnumerable<User>> GetUsersByProjectIdAsync(int projectId)
        {
            return await _ctx.ProjectMembers
                .Where(pm => pm.ProjectId == projectId)
                .Include(pm => pm.User)                // include User
                    .ThenInclude(u => u.Role)          // include User.Role
                .Select(pm => pm.User)                 // now safe to select User
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
