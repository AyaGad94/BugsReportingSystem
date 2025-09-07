using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Bugs;

using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Interfaces.Users;
using BRS.DAL.Repositories.Bugs;
using BRS.DAL.Repositories.NotificationRepo;
using BRS.DAL.Repositories.Projects;
using BRS.DAL.Repositories.Stories;
using BRS.DAL.Repositories.Tasks;
using BRS.DAL.Repositories.Users;
using Microsoft.EntityFrameworkCore.Storage;
using System;

using BRS.DAL.Interfaces.NotificationRepo;
using System.Threading.Tasks;

namespace BRS.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly BRSDbContext _context;
        private IDbContextTransaction? _currentTransaction;

        private IUserRepository? _userRepo;
        private IRoleRepository? _roleRepo;
        private IRefreshTokenRepository? _refreshTokenRepo;
        private IProjectRepository? _projectRepo;
        private IProjectStatusRepository? _projectStatusRepo;
        private IProjectMemberRepository? _projectMemberRepo;
        private IStoryRepository? _storyRepo;
        private ITaskRepository? _taskRepo;
        private ITaskHistoryRepository? _taskHistoryRepo;
        private IBugRepository? _bugRepo;
        private IBugHistoryRepository? _bugHistoryRepo;
        private IBugAttachmentRepository? _bugAttachmentRepo;
        private IBugStatusRepository? _bugStatusRepo;
        private IBugCommentRepository? _bugCommentRepo;
        private IBugCommentVoteRepository? _bugCommentVoteRepo;
        private INotificationRepository? _notificationRepo;

        public UnitOfWork(BRSDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users => _userRepo ??= new UserRepository(_context);
        public IRoleRepository Roles => _roleRepo ??= new RoleRepository(_context);
        public IRefreshTokenRepository RefreshTokens => _refreshTokenRepo ??= new RefreshTokenRepository(_context);
        public IProjectRepository Projects => _projectRepo ??= new ProjectRepository(_context);
        public IProjectStatusRepository ProjectStatuses => _projectStatusRepo ??= new ProjectStatusRepository(_context);
        public IProjectMemberRepository ProjectMembers => _projectMemberRepo ??= new ProjectMemberRepository(_context);
        public IStoryRepository Stories => _storyRepo ??= new StoryRepository(_context);
        public ITaskRepository Tasks => _taskRepo ??= new TaskRepository(_context);
        public ITaskHistoryRepository TaskHistories => _taskHistoryRepo ??= new TaskHistoryRepository(_context);
        public IBugRepository Bugs => _bugRepo ??= new BugRepository(_context);
        public IBugHistoryRepository BugHistories => _bugHistoryRepo ??= new BugHistoryRepository(_context);
        public IBugAttachmentRepository BugAttachments => _bugAttachmentRepo ??= new BugAttachmentRepository(_context);
        public IBugStatusRepository BugStatuses => _bugStatusRepo ??= new BugStatusRepository(_context);
        public IBugCommentRepository BugComments => _bugCommentRepo ??= new BugCommentRepository(_context);
        public IBugCommentVoteRepository BugCommentVotes => _bugCommentVoteRepo ??= new BugCommentVoteRepository(_context);
        public INotificationRepository Notifications => _notificationRepo ??= new NotificationRepository(_context);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        //public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task BeginTransactionAsync()
        {
            if (_currentTransaction == null)
                _currentTransaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.CommitAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public Task<bool> HasActiveTransactionAsync() => Task.FromResult(_currentTransaction != null);

        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _context.Dispose();
        }
    }
}
