using BRS.DAL.Models;

namespace BRS.DAL.Interfaces.Bugs
{
    public interface IBugAttachmentRepository : IGenericRepository<BugAttachment>
    {
        Task<IEnumerable<BugAttachment>> GetByBugIdAsync(int bugId);
    }
}
