using AutoMapper;
using BRS.BLL.DTOs.Notifications;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.WebSockets;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly WebSocketConnectionManager _ws;

        public NotificationService(IUnitOfWork uow, IMapper mapper, WebSocketConnectionManager ws)
        {
            _uow = uow;
            _mapper = mapper;
            _ws = ws;
        }

        public async Task AddAsync(int userId, string message, string? type = null, object? data = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Message = message,
                Type = type,
                DataJson = data != null ? JsonSerializer.Serialize(data) : null,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _uow.Notifications.AddAsync(notification);
            await _uow.CompleteAsync();

            await _ws.SendMessageAsync(message); 
        }

        public async Task<IEnumerable<NotificationDto>> GetForUserAsync(int userId, int page = 1, int pageSize = 20, bool? isRead = null)
        {
            var skip = (page - 1) * pageSize;
            var notifications = await _uow.Notifications.GetByUserIdAsync(userId, skip, pageSize, isRead);

            
            if (notifications == null)
                return Enumerable.Empty<NotificationDto>();

            var sorted = notifications.OrderByDescending(n => n.CreatedAt).ToList();
            return _mapper.Map<IEnumerable<NotificationDto>>(sorted);

        }


        public Task<int> GetUnreadCountAsync(int userId) => _uow.Notifications.GetUnreadCountAsync(userId);

        public async Task<bool> MarkAsReadAsync(int userId, int notificationId)
        {
            var notif = await _uow.Notifications.GetByIdAsync(notificationId);
            if (notif == null || notif.UserId != userId) return false;
            notif.IsRead = true;
            _uow.Notifications.UpdateAsync(notif);
            return await _uow.CompleteAsync() > 0;
        }

        public async Task<bool> MarkAllAsReadAsync(int userId)
        {
            var notifs = await _uow.Notifications.GetByUserIdAsync(userId, 0, int.MaxValue);
            var any = false;
            foreach (var n in notifs.Where(n => !n.IsRead))
            {
                n.IsRead = true;
                _uow.Notifications.UpdateAsync(n);
                any = true;
            }
            return any && await _uow.CompleteAsync() > 0;
        }
    }

}
