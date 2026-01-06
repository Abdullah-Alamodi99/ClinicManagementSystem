using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    
    public class AppointmentAuditService : IAppointmentAuditService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AppointmentAuditService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<AppointmentAuditDto>> GetAppointmentAuditsAsync(int? appointmentId = null, DateTime? fromDate = null, DateTime? toDate = null, string? auditAction = null, int? skip = null, int? take = 50)
        {
            return await _unitOfWork.Appointments.GetAppointmentAuditsAsync(appointmentId, fromDate, toDate, auditAction, skip, take);
        }
    }
}
