using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BRS.DAL.Repositories.Interfaces;

namespace BRS.DAL.UnitOfWork.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Repository properties
        IUserRepository Users { get; }
        IRefreshTokenRepository RefreshTokens { get; }
        IGenericRepository<Role> Roles { get; }

        // Transaction management
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<bool> HasActiveTransactionAsync();
    }
}
