
using BRS.DAL.Data;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

public class ProjectStatusRepository : IProjectStatusRepository
{
    private readonly AppDbContext _context;

    public ProjectStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectStatus>> GetAllAsync()
        => await _context.ProjectStatuses.ToListAsync();

    public async Task<ProjectStatus?> GetByIdAsync(int id)
        => await _context.ProjectStatuses.FindAsync(id);

    public async Task AddAsync(ProjectStatus projectStatus)
        => await _context.ProjectStatuses.AddAsync(projectStatus);

    public void Update(ProjectStatus projectStatus)
        => _context.ProjectStatuses.Update(projectStatus);
    public async Task<IEnumerable<ProjectStatus>> FindAsync(Expression<Func<ProjectStatus, bool>> predicate)
    {
        return await _context.ProjectStatuses.Where(predicate).ToListAsync();
    }
    public void Delete(ProjectStatus projectStatus)
        => _context.ProjectStatuses.Remove(projectStatus);
}
