using System;
using System.Threading.Tasks;
using BRS.DAL.Interfaces.Projects;

namespace BRS.DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProjectRepository Projects { get; }
        IProjectStatusRepository ProjectStatuses { get; }
        Task<int> CompleteAsync();
    }
}
