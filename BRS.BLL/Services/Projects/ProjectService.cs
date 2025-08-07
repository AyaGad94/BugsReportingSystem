    using AutoMapper;
    using BRS.BLL.DTOs.Project;
    using BRS.BLL.Interfaces.Projects;
    using BRS.DAL.Interfaces;
    using BRS.DAL.Models;

    namespace BRS.BLL.Services.Projects
    {
        public class ProjectService : IProjectService
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;

            public ProjectService(IUnitOfWork unitOfWork, IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }

            public async Task<IEnumerable<ProjectDto>> GetAllAsync()
            {
                var projects = await _unitOfWork.Projects.GetProjectsWithStatusAsync();
                return _mapper.Map<IEnumerable<ProjectDto>>(projects);
            }
        public async Task<ProjectDto> AddAsync(CreateProjectDto createDto)
        {
            var status = await _unitOfWork.ProjectStatuses
                .FindAsync(s => s.Name == createDto.ProjectStatusName);

            var statusEntity = status.FirstOrDefault();

            if (statusEntity == null)
                throw new Exception("Invalid Project Status");

            var project = _mapper.Map<Project>(createDto);
            project.ProjectStatusId = statusEntity.Id;

            var now = DateTime.UtcNow;
            project.CreatedBy = "system";
            project.CreatedDate = now;
            project.UpdatedBy = "system";
            project.UpdatedDate = now;

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProjectDto>(project);
        }

        public async Task<bool> UpdateAsync(ProjectDto projectDto)
            {
                var project = await _unitOfWork.Projects.GetByIdAsync(projectDto.Id);
                if (project == null)
                    return false;

                _mapper.Map(projectDto, project);

                project.UpdatedBy = "system";
                project.UpdatedDate = DateTime.UtcNow;

                _unitOfWork.Projects.Update(project);
                await _unitOfWork.CompleteAsync();

                return true;
            }
     
            public async Task<ProjectDto?> GetByIdAsync(int id)
            {
                var project = await _unitOfWork.Projects.GetByIdAsync(id);
                return _mapper.Map<ProjectDto>(project);
            }



            public async Task<bool> DeleteAsync(int id)
            {
                var project = await _unitOfWork.Projects.GetByIdAsync(id);
                if (project == null)
                    return false;

                _unitOfWork.Projects.Delete(project);
                await _unitOfWork.CompleteAsync();

                return true;
            }

        }
    }
