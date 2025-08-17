using BRS.DAL.Models;
using BRS.DAL.Repositories.Implements;
using BRS.DAL.Repositories.Interfaces;
using BRS.DAL.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BRS.DAL.UnitOfWork.Implements
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BRSDbContext _context;
        private IDbContextTransaction? _currentTransaction;
        private bool _disposed = false;

        // Repository properties
        private IUserRepository? _userRepository;
        private IRefreshTokenRepository? _refreshTokenRepository;
        private IGenericRepository<Role>? _roleRepository;

        public UnitOfWork(BRSDbContext context)
        {
            _context = context;
        }

        // Repository properties with lazy initialization
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);
        public IRefreshTokenRepository RefreshTokens => _refreshTokenRepository ??= new RefreshTokenRepository(_context);
        public IGenericRepository<Role> Roles => _roleRepository ??= new GenericRepository<Role>(_context);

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
