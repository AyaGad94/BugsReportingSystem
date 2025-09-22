using BRS.BLL.Interfaces;
using BRS.DAL.Models;
using BRS.WebFramework.Resources; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public NotificationsController(INotificationService service, IStringLocalizer<SharedResource> localizer)
        {
            _service = service;
            _localizer = localizer;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId)) return userId;
            throw new UnauthorizedAccessException(_localizer["UnauthorizedUser"]);
        }

        //[HttpGet("mine")]
        //public async Task<IActionResult> GetMine([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] bool? isRead = null)
        //{
        //    try
        //    {
        //        var userId = GetCurrentUserId();
        //        var items = await _service.GetForUserAsync(userId, page, pageSize, isRead);
        //        return Ok(new
        //        {
        //            message = _localizer["NotificationsRetrieved"],
        //            data = items
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] bool? isRead = null)
        {
            try
            {
                var userId = GetCurrentUserId();
                var items = await _service.GetForUserAsync(userId, page, pageSize, isRead);

                return Ok(new
                {
                    message = _localizer["NotificationsRetrieved"],
                    data = items
                });
            }
            catch (Exception)
            {
                return BadRequest(new { message = _localizer["NotificationsRetrievedFailed"] });
            }
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = GetCurrentUserId();
            var count = await _service.GetUnreadCountAsync(userId);

            return Ok(new
            {
                message = _localizer["UnreadNotificationsCount"],
                count
            });
        }

        [HttpPatch("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = GetCurrentUserId();
            var ok = await _service.MarkAsReadAsync(userId, id);

            if (!ok)
            {
                return NotFound(new { message = _localizer["NotificationNotFound"] });
            }

            return Ok(new { message = _localizer["NotificationMarkedAsRead"] });
        }

        [HttpPatch("read-all")]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = GetCurrentUserId();
            var ok = await _service.MarkAllAsReadAsync(userId);

            return Ok(new
            {
                message = ok
                    ? _localizer["AllNotificationsMarkedAsRead"]
                    : _localizer["NoNotificationsToMarkAsRead"],
                updated = ok
            });
        }
    }
}
