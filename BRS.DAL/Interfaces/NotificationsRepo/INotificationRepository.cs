using BRS.DAL.Models;
using BRS.DAL.Interfaces;


namespace BRS.DAL.Interfaces.NotificationRepo
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetByUserIdAsync(int userId, int skip = 0, int take = 50, bool? isRead = null);

        Task<int> GetUnreadCountAsync(int userId);
    }
}
