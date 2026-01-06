using ClinicManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IAppointmentAuditService
    {
        Task<IEnumerable<AppointmentAuditDto>> GetAppointmentAuditsAsync(int? appointmentId = null, DateTime? fromDate = null, DateTime? toDate = null, string? auditAction = null, int? skip = null, int? take = 50);
    }
}
