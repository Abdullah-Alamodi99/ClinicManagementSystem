using ClinicManagement.DataAccess.Data;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Utility.StaticData;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace ClinicManagement.DataAccess.Repository
{
    public class AppointmentRepository:Repository<Appointment>, IAppointmentRepository
    {
        private readonly ApplicationDbContext _db;

        public AppointmentRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Appointment appointment)
        {
             _db.Appointments.Update(appointment);
        }

        public async Task<IEnumerable<DateTime>> GetBookedAppointmentsDateTimeAsync(int doctorId)
        {
            if (doctorId <= 0)
                return new List<DateTime>();

            var start = DateTime.Today;
  
            var end = start.AddDays(SD.DaysToCheck);

            return await _db.Appointments
                .AsNoTracking() // read-only query — avoid change tracking overhead
                .Where(a =>
                    a.DoctorId == doctorId &&
                    a.DateTime >= start &&
                    a.DateTime < end &&
                    a.Status == (byte)Appointment.eAppointmentStatus.Confirmed)
                .Select(a => a.DateTime)
                .ToListAsync();
        }

        public async Task<bool> IsAppointmentExistsAsync(int appointmentId)
        {
            if (appointmentId <= 0) return false;
            return await _db.Appointments.AnyAsync(a => a.Id == appointmentId);
        }
        public Task<bool> IsSlotTakenAsync(int doctorId, DateTime dateTime)
        {
            var endDateTime = dateTime.AddMinutes(SD.AppointmentDurationMinutes);
            return _db.Appointments.AnyAsync(
                a => a.Status != (byte)Appointment.eAppointmentStatus.Cancelled
                     && a.DoctorId == doctorId
                     && (
                         (dateTime >= a.DateTime && dateTime < a.DateTime.AddMinutes(SD.AppointmentDurationMinutes))
                         || (endDateTime > a.DateTime && endDateTime <= a.DateTime.AddMinutes(SD.AppointmentDurationMinutes))
                     )
            );
        }

        public async Task<IEnumerable<AppointmentDto>> GetDoctorAppointmentsByIdAsync(int doctorId, Appointment.eAppointmentList listFilter = Appointment.eAppointmentList.All)
        {
            var now = DateTime.UtcNow;


            Expression<Func<Appointment, bool>> filter = listFilter switch
            {
                Appointment.eAppointmentList.Upcoming =>
                    a => a.DateTime > now && a.DoctorId == doctorId,

                Appointment.eAppointmentList.Past =>
                    a => a.DateTime <= now && a.DoctorId == doctorId,

                _ =>
                    a => a.DoctorId == doctorId
            };

            return  await _db.Appointments
                .AsNoTracking()
                .Where(a => a.DoctorId == doctorId && !a.IsDeleted)
                .OrderByDescending(a => a.DateTime)
                .Select(a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    DoctorSpecialization = a.Doctor != null ? a.Doctor.Specialization : string.Empty,
                    DoctorId = a.DoctorId,
                    DateTime = a.DateTime,
                    Status = a.Status
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<DateCountDto>> GetAppointmentCountsByDateRangeAsync(DateTime fromDateInclusive, DateTime toDateExclusive, int? doctorId = null, bool confirmedOnly = false)
        {
            var query = _db.Appointments.AsQueryable();

            if (doctorId.HasValue)
                query = query.Where(a => a.DoctorId == doctorId.Value);

            query = query.Where(a => a.DateTime >= fromDateInclusive && a.DateTime < toDateExclusive);

            if (confirmedOnly)
                query = query.Where(a => a.Status == (byte)Appointment.eAppointmentStatus.Confirmed);

            var grouped = await query
                .AsNoTracking()
                .GroupBy(a => a.DateTime.Date)
                .Select(g => new DateCountDto { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            // Order by date ascending for consumers
            return grouped.OrderBy(g => g.Date).ToList();
        }

        public async Task<IEnumerable<AppointmentAuditDto>> GetAppointmentAuditsAsync(int? appointmentId = null, DateTime? from = null, DateTime? to = null, string? action = null, int? skip = null, int? take = null)
        {
            var query = _db.AppointmentAudits.AsQueryable().AsNoTracking();

            if (appointmentId.HasValue)
                query = query.Where(a => a.AppointmentId == appointmentId.Value);

            if (from.HasValue)
                query = query.Where(a => a.PerformedAt >= from.Value);
            if (to.HasValue)
                query = query.Where(a => a.PerformedAt < to.Value);
            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(a => a.Action == action);

            query = query.OrderByDescending(a => a.PerformedAt);

            if (skip.HasValue)
                query = query.Skip(skip.Value);
            if (take.HasValue)
                query = query.Take(take.Value);

            var auditList = await query.Select(a => new
            {
                a.Id,
                a.AppointmentId,
                a.Action,
                a.PerformedByUserId,
                a.PerformedByRole,
                a.Reason,
                a.PerformedAt
            }).ToListAsync();

            // Fetch user display names for the unique PerformedByUserIds in the result
            var userIds = auditList.Select(x => x.PerformedByUserId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
            var userMap = new Dictionary<string, string?>();
            if (userIds.Count >0)
            {
                // Prefer Person.Name when available, otherwise fall back to UserName
                userMap = await _db.ApplicationUsers
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, DisplayName = u.Person != null ? u.Person.Name : u.UserName })
                .ToDictionaryAsync(k => k.Id, v => v.DisplayName);
            }

            return auditList.Select(a => new AppointmentAuditDto
            {
                Id = a.Id,
                AppointmentId = a.AppointmentId,
                Action = a.Action,
                PerformedByUserId = a.PerformedByUserId,
                PerformedByRole = a.PerformedByRole,
                PerformedByName = a.PerformedByUserId != null && userMap.ContainsKey(a.PerformedByUserId) ? userMap[a.PerformedByUserId] : null,
                Reason = a.Reason,
                PerformedAt = a.PerformedAt
            }).ToList();
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            return await _db.Appointments
                .AsNoTracking()
                .OrderByDescending(a => a.DateTime)
                .Where(a => !a.IsDeleted)
                .Select(
                a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    DoctorSpecialization = a.Doctor != null ? a.Doctor.Specialization : string.Empty,
                    DateTime = a.DateTime,
                    Status = a.Status
                })
                .ToListAsync();
        }
    }
}
