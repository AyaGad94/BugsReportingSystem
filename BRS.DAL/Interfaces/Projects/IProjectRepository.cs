using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Projects
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<IEnumerable<Project>> GetProjectsWithStatusAsync();
    }
}
