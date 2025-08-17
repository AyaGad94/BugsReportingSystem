using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Interfaces.Users;
using BRS.DAL.Repositories.Projects;
using BRS.DAL.Repositories.Stories;
using BRS.DAL.Repositories.Tasks;
using BRS.DAL.Repositories.Users;
using BRS.DAL.Repositories;
using BRS.DAL.Interfaces.Users;
using System;
using System.Threading.Tasks;


namespace BRS.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public IRoleRepository Roles { get; }
        public IProjectRepository Projects { get; }
        public IProjectStatusRepository ProjectStatuses { get; }
        public IStoryRepository StoryRepository { get; }
        
        public ITaskRepository Tasks { get; private set; }
        public IProjectMemberRepository ProjectMembers { get; }
        public IProjectRepository ProjectRepository { get; 

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Roles = new RoleRepository(_context);
            Projects = new ProjectRepository(_context);
            ProjectStatuses = new ProjectStatusRepository(_context);
            StoryRepository = new StoryRepository(_context);
           
            Tasks = new TaskRepository(_context);
            ProjectMembers = new ProjectMemberRepository(_context);
            ProjectRepository = new ProjectRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }


        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
