using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Interfaces.Users;
using System;
using System.Threading.Tasks;
using BRS.DAL.Interfaces.Projects;

namespace BRS.DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProjectRepository Projects { get; }
        IProjectStatusRepository ProjectStatuses { get; }
        IStoryRepository StoryRepository { get; }
        IRoleRepository Roles { get; }
        IUserRepository Users { get; }
        ITaskRepository Tasks { get; }
        IProjectMemberRepository ProjectMembers { get; }
        IProjectRepository ProjectRepository { get; }
        Task<int> CompleteAsync();
     
    }
}
