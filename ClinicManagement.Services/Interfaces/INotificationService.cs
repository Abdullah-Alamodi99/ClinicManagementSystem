using ClinicManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface INotificationService
    {
        Task CreateForUsersAsync(IEnumerable<int> personIds, string title, string body, string? url = null, bool notifyAdmins = false, string? htmlContent = null);
        Task<List<Notification>> GetForUserAsync(int? personId, bool isAdmin, int? take = null);
        Task MarkAsReadAsync(int notificationId, int? personId, bool isAdmin = false);
        Task MarkAllAsReadAsync(int? personId, bool isAdmin = false);
        Task<int> GetUnreadCountAsync(int? personId, bool isAdmin = false);

    }
}
