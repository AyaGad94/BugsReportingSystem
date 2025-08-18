using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Interfaces.Users;
using BRS.DAL.Models;
using BRS.DAL.Repositories;
using BRS.DAL.Repositories.Projects;
using BRS.DAL.Repositories.Stories;
using BRS.DAL.Repositories.Tasks;
using BRS.DAL.Repositories.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading.Tasks;

namespace BRS.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly BRSDbContext _context;
        private IDbContextTransaction? _currentTransaction;
        private bool _disposed = false;

        // Repository properties

        //private IGenericRepository<Role>? _roleRepository;
        private IUserRepository? _userRepository;
        private IRefreshTokenRepository? _refreshTokenRepository;
        private IRoleRepository? _roleRepository;
        private IProjectRepository? _projectRepository;
        private IProjectStatusRepository? _projectStatusRepository;
        private IProjectMemberRepository? _projectMemberRepository;
        private IStoryRepository? _storyRepository;
        private ITaskRepository? _taskRepository;
        public UnitOfWork(BRSDbContext context)
        {
            _context = context;
        }

        // Repository properties with lazy initialization
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);
        public IRefreshTokenRepository RefreshTokens => _refreshTokenRepository ??= new RefreshTokenRepository(_context);
        //public IGenericRepository<Role> Roles => _roleRepository ??= new GenericRepository<Role>(_context);
        public IRoleRepository Roles => _roleRepository ??= new RoleRepository(_context);
        public IProjectRepository Projects => _projectRepository ??= new ProjectRepository(_context);
        public IProjectStatusRepository ProjectStatuses => _projectStatusRepository ??= new ProjectStatusRepository(_context);
        public IProjectMemberRepository ProjectMembers => _projectMemberRepository ??= new ProjectMemberRepository(_context);
        public IStoryRepository Stories => _storyRepository ??= new StoryRepository(_context);
        public ITaskRepository Tasks => _taskRepository ??= new TaskRepository(_context);

        // Transaction management
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public async Task BeginTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                return;
            }

            _currentTransaction = await _context.Database.BeginTransactionAsync();
        }
        public async Task CommitTransactionAsync()
        {
            try
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.CommitAsync();
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
        }
        public async Task RollbackTransactionAsync()
        {
            try
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.RollbackAsync();
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
            catch
            {
                // Log the rollback error if needed
                throw;
            }
        }
        public Task<bool> HasActiveTransactionAsync()
        {
            return Task.FromResult(_currentTransaction != null);
        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        // Dispose pattern
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _currentTransaction?.Dispose();
                _context.Dispose();
                _disposed = true;
            }
        }

    }
}