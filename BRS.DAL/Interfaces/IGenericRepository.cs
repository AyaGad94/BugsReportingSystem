////using BRS.DAL.Models;
////using System;
////using System.Collections.Generic;
////using System.Linq.Expressions;
////using System.Threading.Tasks;

////namespace BRS.DAL.Interfaces
////{
////    public interface IGenericRepository<T> where T : BaseEntity
////    {
////        Task<IEnumerable<T>> GetAllAsync();
////        Task<T> GetByIdAsync(int id);
////        Task AddAsync(T entity);
////        void Update(T entity);
////        void Delete(T entity);
////        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

////        //Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
////    }
////}

//using BRS.DAL.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using System.Threading.Tasks;

//namespace BRS.DAL.Interfaces
//{
//    public interface IGenericRepository<T> where T : BaseEntity
//    {
//        Task<IEnumerable<T>> GetAllAsync();
//        Task<T> GetByIdAsync(int id);
//        Task AddAsync(T entity);
//        void Update(T entity);
//        void Delete(T entity);
//        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate); // Add this
//    }
//}

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    }
}
