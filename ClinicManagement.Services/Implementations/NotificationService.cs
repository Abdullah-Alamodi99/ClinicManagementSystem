using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(IUnitOfWork unitOfWork,
            IEmailSender emailSender,
            ILogger<NotificationService> logger)
        {
            _unitOfWork = unitOfWork;
            _emailSender = emailSender;
            _logger = logger;
        }

        public async Task<List<Notification>> GetForUserAsync(int? personId, bool isAdmin = false, int? take = null)
        {
            return (await _unitOfWork.Notifications.GetAllAsync(
                filter: n =>
                    // personal notifications
                    (personId.HasValue && n.PersonId == personId && !n.IsForAdmin)
                    // admin notifications
                    || (isAdmin && n.IsForAdmin)
                    // system-wide notifications for everyone
                    || (n.PersonId == null && !n.IsForAdmin),
                orderBy: q => q.OrderByDescending(n => n.CreatedAt),
                take: take
            )).ToList();
        }

        public async Task MarkAsReadAsync(int notificationId, int? personId, bool isAdmin = false)
        {
            // Fetch notification based on person or admin/system
            var notification = await _unitOfWork.Notifications.GetAsync(
                filter: n =>
                    n.Id == notificationId &&
                    (
                        (personId.HasValue && n.PersonId == personId) || // personal notification
                        (isAdmin && n.IsForAdmin)                        // admin notification
                    ),
                asNoTracking: false
            );

            if (notification == null) return;

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task CreateForUsersAsync(
    IEnumerable<int>? personIds,
    string title,
    string body,
    string? url = null,
    bool notifyAdmins = false,
    string? htmlContent = null)
        {
            var now = DateTime.UtcNow;

            // 1. Create notifications for specific users (doctors/patients)
            var notifications = (personIds ?? Enumerable.Empty<int>()).Select(pid => new Notification
            {
                PersonId = pid,
                Title = title,
                Body = body,
                Url = url,
                IsRead = false,
                CreatedAt = now
            }).ToList();

            // 2. Optionally notify admins (personId = null, IsForAdmin = true)
            if (notifyAdmins)
            {
                notifications.Add(new Notification
                {
                    PersonId = null,
                    Title = title,
                    Body = body,
                    Url = url,
                    IsForAdmin = true,
                    CreatedAt = now
                });
            }

            // 3. Save all notifications
            if (notifications.Any())
            {
                await _unitOfWork.Notifications.AddRangeAsync(notifications);
                await _unitOfWork.SaveAsync();
            }

            // 4. Send emails (best-effort, role-agnostic)
            foreach (var pid in personIds ?? Enumerable.Empty<int>())
            {
                var person = await _unitOfWork.People.GetAsync(p => p.Id == pid);
                var email = person?.Email;
                if (string.IsNullOrWhiteSpace(email)) continue;

                var html = htmlContent ?? body;
                if (!string.IsNullOrWhiteSpace(url))
                {
                    html += $"<br/><br/><a href=\"{url}\">عرض التفاصيل</a>";
                }

                try
                {
                    await _emailSender.SendEmailAsync(email, title, html);
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Failed to send email to {Email}", email);
                }
            }
        }


        public async Task MarkAllAsReadAsync(int? personId, bool isAdmin = false)
        {
            var unreadNotifications = await _unitOfWork.Notifications.GetAllAsync(
                filter: n => ((personId.HasValue && n.PersonId == personId)
                || (isAdmin && n.IsForAdmin)) && (!n.IsRead), asNoTracking: false);

            if (!unreadNotifications.Any()) return;
            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;

            } 
            await _unitOfWork.SaveAsync(); 
        }

        public async Task<int> GetUnreadCountAsync(int? personId, bool isAdmin = false)
        {
            return await _unitOfWork.Notifications.CountAsync(
                filter: n => ((personId.HasValue && n.PersonId == personId)
                || (isAdmin && n.IsForAdmin)) && (!n.IsRead));
        }
    }
}
