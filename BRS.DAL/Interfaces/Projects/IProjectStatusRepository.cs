//using BRS.DAL.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using System.Threading.Tasks;

//public interface IProjectStatusRepository
//{
//    Task<IEnumerable<ProjectStatus>> GetAllAsync();
//    Task<ProjectStatus?> GetByIdAsync(int id);
//    Task AddAsync(ProjectStatus projectStatus);
//    void Update(ProjectStatus projectStatus);
//    void Delete(ProjectStatus projectStatus);
//    Task<IEnumerable<ProjectStatus>> FindAsync(Expression<Func<ProjectStatus, bool>> predicate);

//}
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Projects
{
    public interface IProjectStatusRepository : IGenericRepository<ProjectStatus>
    {
        Task<IEnumerable<ProjectStatus>> FindAsync(Expression<Func<ProjectStatus, bool>> predicate);
    }
}
