using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicManagementSystem.Controllers
{
    [Authorize]
    [Route("Notification")]
    public class NotificationController : Controller
    {
        protected readonly INotificationService _notificationService;
        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var (personId, isAdmin) = GetPersonIdAndIsAdmin();

            // If user is not logged in and not admin, challenge
            if (!personId.HasValue && !isAdmin) return Challenge();

            var notifications = await _notificationService.GetForUserAsync(personId, isAdmin);

            return View("_NotificationsListPartial", model: notifications);
        }

        [HttpGet("Fragment")]
        public IActionResult Fragment()
        {
            return PartialView("_NotificationsPartial");
        }

        [HttpGet("UnreadCount")]
        public async Task<IActionResult> UnreadCount()
        {
            var (personId, isAdmin) = GetPersonIdAndIsAdmin();
            if (!personId.HasValue && !isAdmin) return Ok(new { count = 0 });

            var count = await _notificationService.GetUnreadCountAsync(personId, isAdmin);
            return Ok(new { count });
        }

        // Mark a notification as read 
        [HttpPost("MarkAsRead")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var (personId, isAdmin) = GetPersonIdAndIsAdmin();
            if (!personId.HasValue && !isAdmin) return Forbid();

            await _notificationService.MarkAsReadAsync(id, personId, isAdmin);
            return Json(Ok(new { success = true }));
        }

        // Mark all notifications as read 
        [HttpPost("MarkAllAsRead")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var (personId, isAdmin) = GetPersonIdAndIsAdmin();
            if (!personId.HasValue && !isAdmin) return Forbid();
            await _notificationService.MarkAllAsReadAsync(personId, isAdmin);
            return Json(Ok(new { success = true }));
        }

        private (int? personId, bool isAdmin) GetPersonIdAndIsAdmin()
        {
            var claimVal = User?.FindFirst("PersonId")?.Value ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int? personId = null;
            if (int.TryParse(claimVal, out var p)) personId = p;
            var isAdmin = User?.IsInRole(SD.Role_Admin) ?? false;
            return (personId, isAdmin);
        }
    }
}
