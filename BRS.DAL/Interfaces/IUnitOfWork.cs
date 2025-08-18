using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Interfaces.Users;
using BRS.DAL.Models;
using BRS.DAL.Interfaces.Stories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        //IGenericRepository<Role> UserRoles { get; }
        IRoleRepository Roles { get; }
        IUserRepository Users { get; } 
        IRefreshTokenRepository RefreshTokens { get; }
        IProjectRepository Projects { get; }
        IProjectStatusRepository ProjectStatuses { get; }
        IProjectMemberRepository ProjectMembers { get; }
        IStoryRepository Stories { get; }
        ITaskRepository Tasks { get; }

        // Transaction management
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<bool> HasActiveTransactionAsync();
        Task<int> CompleteAsync();
    }
}