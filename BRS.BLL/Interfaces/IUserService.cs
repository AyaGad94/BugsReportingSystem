using BRS.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task CreateAsync(UserDto dto);
        Task UpdateAsync(int id, UserDto dto);
        Task DeleteAsync(int id);
    }
}
