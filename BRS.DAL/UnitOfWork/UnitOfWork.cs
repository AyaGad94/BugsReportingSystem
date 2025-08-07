using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Repositories.Projects;
using System.Threading.Tasks;

namespace BRS.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IProjectRepository Projects { get; }
        public IProjectStatusRepository ProjectStatuses { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Projects = new ProjectRepository(_context);
            ProjectStatuses = new ProjectStatusRepository(_context);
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
