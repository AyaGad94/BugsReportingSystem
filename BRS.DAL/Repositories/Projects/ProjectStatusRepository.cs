using BRS.DAL.Data;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Models;
using BRS.DAL.Repositories; 
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Projects
{
    public class ProjectStatusRepository : GenericRepository<ProjectStatus>, IProjectStatusRepository
    {
        public ProjectStatusRepository(Data.BRSDbContext context) : base(context) { }
   
    }
}
