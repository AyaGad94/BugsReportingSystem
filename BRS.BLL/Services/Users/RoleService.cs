using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.BLL.Interfaces;


namespace BRS.BLL.Services.Users
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RoleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _unitOfWork.Roles.GetAllAsync();
            return _mapper.Map<IEnumerable<RoleDto>>(roles);
        }

        public async Task<RoleDto> GetRoleByIdAsync(int id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);
            return _mapper.Map<RoleDto>(role);
        }

        public async Task<RoleDto> CreateRoleAsync(RoleDto roleDto)
        {
            var role = _mapper.Map<Role>(roleDto);
            await _unitOfWork.Roles.AddAsync(role);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<RoleDto>(role);
        }

        public async Task<bool> UpdateRoleAsync(RoleDto roleDto)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(roleDto.RoleId);
            if (role == null) return false;

            _mapper.Map(roleDto, role);
            _unitOfWork.Roles.UpdateAsync(role);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);
            if (role == null) return false;

            _unitOfWork.Roles.DeleteAsync(role);
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}
