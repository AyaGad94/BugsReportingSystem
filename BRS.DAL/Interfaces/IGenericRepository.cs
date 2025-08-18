using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using BRS.DAL.Models;

namespace BRS.DAL.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        // Read operations
        IQueryable<T> GetQueryable();
        Task<T?> GetByIdAsync(object id);
        //Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

        // Create operations
        Task<T> AddAsync(T entity);
        //Task AddAsync(T entity);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);

        // Update operations
        Task<bool> UpdateAsync(T entity);
        //void UpdateAsync(T entity);
        Task<bool> UpdateRangeAsync(IEnumerable<T> entities);

        // Delete operations
        Task<bool> DeleteAsync(T entity);
        //void DeleteAsync(T entity);
        Task<bool> DeleteAsync(object id);
        Task<bool> DeleteRangeAsync(IEnumerable<T> entities);

        // Save changes
        Task<int> SaveChangesAsync();
    }
}
