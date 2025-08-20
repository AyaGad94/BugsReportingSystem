using BRS.DAL.Data;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Bugs
{
    public class BugStatusRepository : GenericRepository<BugsStatus>, IBugStatusRepository
    {
        public BugStatusRepository(BRSDbContext context) : base(context) { }

        public async Task<BugsStatus> GetByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.Name == name);
        }
    }
}
