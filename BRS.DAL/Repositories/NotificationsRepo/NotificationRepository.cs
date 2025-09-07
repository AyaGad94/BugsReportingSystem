using BRS.DAL.Data;
using BRS.DAL.Interfaces.NotificationRepo;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BRS.DAL.Repositories.NotificationRepo
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(BRSDbContext context) : base(context) { }

        public async Task<IEnumerable<Notification>> GetByUserIdAsync(int userId, int skip = 0, int take = 50, bool? isRead = null)
        {
            var query = _context.Set<Notification>()
                .Where(n => n.UserId == userId);

            if (isRead.HasValue)
                query = query.Where(n => n.IsRead == isRead.Value);

            return await query
                .OrderByDescending(n => n.CreatedAt)
                .Skip(skip)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.Set<Notification>()

                .Where(n => n.UserId == userId && !n.IsRead)
                .CountAsync();
        }
    }
}
