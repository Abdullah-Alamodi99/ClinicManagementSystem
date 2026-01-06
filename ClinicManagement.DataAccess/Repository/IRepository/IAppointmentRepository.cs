using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository.IRepository
{
    public interface IAppointmentRepository:IRepository<Appointment>
    {
        void Update(Appointment appointment);

        Task<bool> IsAppointmentExistsAsync(int appointmentId);
        Task<bool> IsSlotTakenAsync(int doctorId, DateTime dateTime);
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
        Task<IEnumerable<DateTime>> GetBookedAppointmentsDateTimeAsync(int doctorId);
        Task<IEnumerable<AppointmentDto>> GetDoctorAppointmentsByIdAsync(int doctorId, Appointment.eAppointmentList listFilter = Appointment.eAppointmentList.All);
        Task<IEnumerable<DateCountDto>> GetAppointmentCountsByDateRangeAsync(DateTime fromDateInclusive, DateTime toDateExclusive, int? doctorId = null, bool confirmedOnly = false);
        Task<IEnumerable<AppointmentAuditDto>> GetAppointmentAuditsAsync(int? appointmentId = null, DateTime? from = null, DateTime? to = null, string? action = null, int? skip = null, int? take = null);
    }
}
