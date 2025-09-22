using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Users
{
    public interface IUserRepository : IGenericRepository<User>
    {
        void Update(User user);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<bool> IsEmailExistsAsync(string email);
        Task<IEnumerable<User>> GetUsersByRoleAsync(int roleid);
        Task<bool> ChangePasswordAsync(int id, string newPassword);
    }
}
   