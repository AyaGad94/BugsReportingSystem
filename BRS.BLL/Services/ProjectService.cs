using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.ProjectStatus;
using BRS.DAL.Data;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BRS.BLL.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ProjectService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
       
        public async Task<IEnumerable<ProjectStatusReadDto>> GetAllStatusesWithProjectsAsync()
        {
            var statuses = await _context.ProjectStatuses
                .Include(ps => ps.Projects)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProjectStatusReadDto>>(statuses);
        }
        public async Task<IEnumerable<ProjectStatusReadDto>> GetAllStatusesAsync()
        {
            var statuses = await _context.ProjectStatuses.ToListAsync();
            return _mapper.Map<IEnumerable<ProjectStatusReadDto>>(statuses);
        }

        public async Task<IEnumerable<ProjectReadDto>> GetAllAsync()
        {
            var projects = await _context.Projects
                .Include(p => p.ProjectStatus)
                .ToListAsync();

            return projects.Select(p => new ProjectReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                ProjectStatusName = p.ProjectStatus != null ? p.ProjectStatus.Name : null
            });
        }

        public async Task<ProjectReadDto?> GetById(int id)
        {
            var project = await _context.Projects
                .Include(p => p.ProjectStatus)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
                return null;

            var projectReadDto = _mapper.Map<ProjectReadDto>(project);
            projectReadDto.ProjectStatusName = project.ProjectStatus?.Name;

            return projectReadDto;
        }


      
        public async Task<ProjectReadDto> Create(ProjectCreateDto dto)
        {
            var status = await _context.ProjectStatuses
                .FirstOrDefaultAsync(s => s.Name == dto.ProjectStatusName);

            if (status == null)
                throw new Exception($"ProjectStatus '{dto.ProjectStatusName}' not found.");

            var project = _mapper.Map<Project>(dto);
            project.ProjectStatusId = status.Id;
            project.CreatedDate = DateTime.UtcNow;
            project.CreatedBy = dto.CreatedBy ?? "System";
            project.UpdatedDate = DateTime.UtcNow;
            project.UpdatedBy = dto.CreatedBy ?? "System";

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            // Map to ReadDto (without CreatedBy/UpdatedBy)
            return _mapper.Map<ProjectReadDto>(project);
        }
        public async Task<bool> Update(int id, ProjectUpdateDto dto)
        {
            var existing = await _context.Projects.FindAsync(id);
            if (existing == null)
                return false;

            _mapper.Map(dto, existing);
            existing.UpdatedDate = DateTime.UtcNow;
            existing.UpdatedBy = "Aya"; 

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var existing = await _context.Projects.FindAsync(id);
            if (existing == null)
                return false;

            _context.Projects.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
