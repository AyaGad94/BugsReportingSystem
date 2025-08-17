using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Projects
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<IEnumerable<Project>> GetProjectsWithStatusAsync();
        Task<Project> FirstOrDefaultAsync(Expression<Func<Project, bool>> predicate);
        Task<IEnumerable<Project>> GetProjectsForUserAsync(int userId);
    }
}
