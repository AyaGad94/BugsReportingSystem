using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Interfaces.NotificationRepo;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Interfaces.Users;
using System;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        IRefreshTokenRepository RefreshTokens { get; }
        IProjectRepository Projects { get; }
        IProjectStatusRepository ProjectStatuses { get; }
        IProjectMemberRepository ProjectMembers { get; }
        IStoryRepository Stories { get; }
        ITaskRepository Tasks { get; }
        ITaskHistoryRepository TaskHistories { get; }
        IBugRepository Bugs { get; }
        IBugHistoryRepository BugHistories { get; }
        IBugAttachmentRepository BugAttachments { get; }
        IBugStatusRepository BugStatuses { get; }
        IBugCommentRepository BugComments { get; }
        IBugCommentVoteRepository BugCommentVotes { get; }
        INotificationRepository Notifications { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<bool> HasActiveTransactionAsync();
        Task<int> CompleteAsync();
    }
}
