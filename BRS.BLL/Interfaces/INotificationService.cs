using BRS.BLL.DTOs.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface INotificationService
    {
        Task AddAsync(int userId, string message, string? type = null, object? data = null);
        Task<IEnumerable<NotificationDto>> GetForUserAsync(int userId, int page = 1, int pageSize = 20, bool? isRead = null);
        Task<int> GetUnreadCountAsync(int userId);
        Task<bool> MarkAsReadAsync(int userId, int notificationId);
        Task<bool> MarkAllAsReadAsync(int userId);
    }
}
