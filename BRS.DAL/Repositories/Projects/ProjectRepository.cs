using BRS.DAL.Data;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Projects
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Project>> GetProjectsWithStatusAsync()
        {
            return await _dbSet.Include(p => p.ProjectStatus).ToListAsync();//Gets all projects Includes their related ProjectStatus (joined using foreign key Project.ProjectStatusId)
        }
        public async Task<Project> FirstOrDefaultAsync(Expression<Func<Project, bool>> predicate)
        {
            return await _context.Projects.FirstOrDefaultAsync(predicate);
        }
    }
}