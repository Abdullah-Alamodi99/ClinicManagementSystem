using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers.AppointmentDateTimeService;
using ClinicManagement.Utility.StaticData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AppointmentService> _logger;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly INotificationService _notificationService;
        public AppointmentService(IUnitOfWork unitOfWork,
            IPatientService patientService,
            IDoctorService doctorService,
            ILogger<AppointmentService> logger,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _patientService = patientService;
            _doctorService = doctorService;
            _logger = logger;
            _notificationService = notificationService;
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null)
        {
            if (await IsSlotTakenAsync(appointment.DoctorId, appointment.DateTime))
                return (false, "Error_AppointmentSlotTaken");

            await using IDbContextTransaction tx = await _unitOfWork.BeginTransactionAsync();
            try
            {
                if (!string.IsNullOrWhiteSpace(reason)) appointment.ActionReason = reason;
                await AddWithAuditAsync(appointment, performedByUserId);
                if (!await _unitOfWork.SaveAsync())
                {
                    await tx.RollbackAsync();
                    _logger?.LogWarning("CreateAppointmentAsync: SaveAsync returned false when adding appointment for DoctorId={DoctorId}, PatientId={PatientId}", appointment.DoctorId, appointment.PatientId);
                    return (false, "Error_SaveFailed");
                }

                var audit = new AppointmentAudit
                {
                    AppointmentId = appointment.Id,
                    Action = SD.Create_Action,
                    PerformedByUserId = performedByUserId,
                    Reason = reason,
                    PerformedAt = DateTime.UtcNow
                };
                await _unitOfWork.AppointmentAudits.AddAsync(audit);
                if (!await _unitOfWork.SaveAsync())
                {
                    await tx.RollbackAsync();
                    _logger?.LogWarning("CreateAppointmentAsync: SaveAsync returned false when adding audit for AppointmentId={AppointmentId}", appointment.Id);
                    return (false, "Error_SaveFailed");
                }

                // send notifications
                var fullAppointment =  await GetAppointmentByIdAsync(appointment.Id, includeProperties: "Doctor,Patient", ignoreQueryFilters:true);
                
                if(fullAppointment != null)
                {
                    await BuildNotificationAsync(fullAppointment, SD.Create_Action, null);
                }

                await tx.CommitAsync();
                _logger?.LogInformation("AppointmentId={AppointmentId} created successfully", appointment.Id);
                return (true, null);
            }
            catch (Exception ex)
            {
                try { await tx.RollbackAsync(); } catch { }
                _logger?.LogError(ex, "CreateAppointmentAsync failed for DoctorId={DoctorId}, PatientId={PatientId}", appointment?.DoctorId, appointment?.PatientId);
                return (false, "Error_SaveFailed");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null, string actionName = SD.Update_Action)
        {
            if(appointment == null)
                return (false, "Error_AppointmentNotFound");

            if(appointment.Status == (byte)Appointment.eAppointmentStatus.Cancelled && actionName == SD.Update_Action)
                return (false, "Error_AppointmentCancelled");

            if(appointment.Status == (byte)Appointment.eAppointmentStatus.Completed && actionName == SD.Update_Action)
                return (false, "Error_AppointmentCompleted");


            await using IDbContextTransaction tx = await _unitOfWork.BeginTransactionAsync();
            try
            {
                await UpdateWithAuditAsync(appointment, performedByUserId, reason);
                if (!await _unitOfWork.SaveAsync())
                {
                    await tx.RollbackAsync();
                    _logger?.LogWarning("UpdateAppointmentAsync: SaveAsync returned false when updating AppointmentId={AppointmentId}", appointment.Id);
                    return (false, "Error_SaveFailed");
                }

                var audit = new AppointmentAudit
                {
                    AppointmentId = appointment.Id,
                    Action = string.IsNullOrWhiteSpace(actionName) ? "update" : actionName,
                    PerformedByUserId = performedByUserId,
                    Reason = reason,
                    PerformedAt = DateTime.UtcNow
                };
                await _unitOfWork.AppointmentAudits.AddAsync(audit);
                if (!await _unitOfWork.SaveAsync())
                {
                    await tx.RollbackAsync();
                    _logger?.LogWarning("UpdateAppointmentAsync: SaveAsync returned false when adding audit for AppointmentId={AppointmentId}", appointment.Id);
                    return (false, "Error_SaveFailed");
                }

                // send notifications  

                var fullAppointment = await GetAppointmentByIdAsync(appointment.Id, includeProperties: "Doctor,Patient", ignoreQueryFilters:true);
                
                if(fullAppointment != null)
                {
                    await BuildNotificationAsync(fullAppointment, string.IsNullOrWhiteSpace(actionName) ? SD.Update_Action : actionName, reason);
                }

                await tx.CommitAsync();
                _logger?.LogInformation("AppointmentId={AppointmentId} updated successfully", appointment.Id);
                return (true, null);
            }
            catch (Exception ex)
            {
                try { await tx.RollbackAsync(); } catch { }
                _logger?.LogError(ex, "UpdateAppointmentAsync failed for AppointmentId={AppointmentId}", appointment?.Id);
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> SoftDeleteAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null)
        {
            if(appointment == null)
                return (false, "Error_AppointmentNotFound");

            if(appointment.IsDeleted)
                return (false, "Error_AppointmentAlreadyDeleted");

            appointment.IsDeleted = true;
            return await UpdateAppointmentAsync(appointment, performedByUserId, reason, SD.SoftDelete_Action);
        }

        public async Task<(bool Success, string? ErrorMessage)> HardDeleteAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null)
        {
            await using IDbContextTransaction tx = await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Prevent hard delete if related domain data exists
                var medicalCount = await _unitOfWork.MedicalRecords.CountAsync(mr => mr.AppointmentId == appointment.Id);
                if (medicalCount > 0)
                {
                    _logger?.LogWarning("HardDelete blocked: AppointmentId={AppointmentId} has related medical records", appointment.Id);
                    return (false, "Error_AppointmentHasRelatedData");
                }
                var prescriptionCount = await _unitOfWork.Prescriptions.CountAsync(p => p.MedicalRecord.AppointmentId == appointment.Id);
                if (prescriptionCount > 0)
                {
                    _logger?.LogWarning("HardDelete blocked: AppointmentId={AppointmentId} has related prescriptions", appointment.Id);
                    return (false, "Error_AppointmentHasRelatedData");
                }

                // record audit first
                var audit = new AppointmentAudit
                {
                    AppointmentId = appointment.Id,
                    Action = SD.HardDelete_Action,
                    PerformedByUserId = performedByUserId,
                    Reason = reason,
                    PerformedAt = DateTime.UtcNow
                };
                await _unitOfWork.AppointmentAudits.AddAsync(audit);
                if (!await _unitOfWork.SaveAsync())
                {
                    await tx.RollbackAsync();
                    _logger?.LogWarning("HardDeleteAppointmentAsync: SaveAsync returned false when adding audit for AppointmentId={AppointmentId}", appointment.Id);
                    return (false, "SaveFailed");
                }

                // then remove appointment
                _unitOfWork.Appointments.Remove(appointment);
                if (!await _unitOfWork.SaveAsync())
                {
                    await tx.RollbackAsync();
                    _logger?.LogWarning("HardDeleteAppointmentAsync: SaveAsync returned false when removing AppointmentId={AppointmentId}", appointment.Id);
                    return (false, "SaveFailed");
                }

                await tx.CommitAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                try { await tx.RollbackAsync(); } catch { }
                _logger?.LogError(ex, "HardDeleteAppointmentAsync failed for AppointmentId={AppointmentId}", appointment?.Id);
                return (false, ex.Message);
            }
        }

        public async Task<Dictionary<string, List<string>>> GetDoctorAvailabilityCalendarAsync(int doctorId)
        {
            var result = new Dictionary<string, List<string>>();

            var startDate = DateTime.Today;
            var daysToCheck = SD.DaysToCheck;
            var slotDuration = TimeSpan.FromMinutes(SD.SlotDurationMinutes);
            var now = DateTime.Now;

            var bookedAll = await _unitOfWork.Appointments.GetBookedAppointmentsDateTimeAsync(doctorId);
            var rangeEnd = startDate.AddDays(daysToCheck);
            var bookedSet = new HashSet<DateTime>(bookedAll.Where(dt => dt >= startDate && dt < rangeEnd));

            var scheduleByDay = DoctorSchedule.schedule().ToDictionary(s => s.Day);

            for (int i = 0; i < daysToCheck; i++)
            {
                var day = startDate.AddDays(i);

                if (!scheduleByDay.TryGetValue(day.DayOfWeek, out var scheduleForDay))
                    continue;

                var current = day.Date + scheduleForDay.Start;
                var end = day.Date + scheduleForDay.End;

                if (end <= current)
                    continue; 

                var estimatedSlots = Math.Max(0, (int)Math.Ceiling((end - current).TotalMinutes / SD.SlotDurationMinutes));
                var slots = new List<string>(Math.Min(estimatedSlots, 64));

                for (; current < end; current = current + slotDuration)
                {
                    if (current <= now)
                        continue;

                    if (!bookedSet.Contains(current))
                        slots.Add(current.ToString("HH:mm"));
                }

                if (slots.Count > 0)
                    result.Add(day.ToString("yyyy-MM-dd"), slots);
            }

            return result;
        }

        public bool IsReschedulingAllowed(Appointment appointment)
        {
            return appointment.Status == (byte)Appointment.eAppointmentStatus.Confirmed && 
                   (appointment.DateTime - DateTime.Now).TotalHours >= SD.hoursBeforeReschedulingAllowed;
        }

        public bool CanCancelAppointment(DateTime appointmentDateTime)
        {
            var diff = appointmentDateTime - DateTime.Now;
            return diff.TotalHours >= SD.hoursBeforeCancellationAllowed;
        }
        public async Task<bool> SetCompletedAsync(Appointment appointment)
        {
            if (appointment == null)
                return false;

            // Only appointments that were confirmed/CheckedIn can be completed
            if (appointment.Status != (byte)Appointment.eAppointmentStatus.Confirmed &&
                appointment.Status != (byte)Appointment.eAppointmentStatus.CheckedIn)
            {
                return false;
            }

            appointment.Status = (byte)Appointment.eAppointmentStatus.Completed;
            _unitOfWork.Appointments.Update(appointment);

            return await _unitOfWork.SaveAsync();
        }

        public async Task<(bool Success, string? ErrorMessage)> SetCheckedInAsync(Appointment appointment, string performedByUserId, string actionName)
        {
            if (appointment == null 
                || appointment.Status != (byte)Appointment.eAppointmentStatus.Confirmed)
                return (false, "Error_AppointmentStatusCheckinOrCompleted");

            appointment.Status = (byte)Appointment.eAppointmentStatus.CheckedIn;
            var result = await UpdateAppointmentAsync(appointment, performedByUserId,null, actionName);

            if(result.Success)
            {
                _logger?.LogInformation("AppointmentId={AppointmentId} marked as CheckedIn successfully", appointment.Id);
                return (true, null);
            }
            _logger?.LogWarning("SetCheckedInAsync failed for AppointmentId={AppointmentId}", appointment.Id);
            return result;
        }
        public async Task<bool> ConfirmAsync(Appointment appointment)
        {
            appointment.Status = (byte)Appointment.eAppointmentStatus.Confirmed;
            _unitOfWork.Appointments.Update(appointment);
            return await _unitOfWork.SaveAsync();
        }
        public async Task<(bool Success, string? ErrorMessage)> CancelAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null)
        {
            if (!CanCancelAppointment(appointment.DateTime))
                return (false, "Error_CannotCancelAppointment");

            if(appointment.Status == (byte)Appointment.eAppointmentStatus.Cancelled)
                return (false, "Error_AppointmentCancelledBefore");

            if(appointment.Status == (byte)Appointment.eAppointmentStatus.Completed)
                return (false, "Error_AppointmentCompleted");

            appointment.Status = (byte)Appointment.eAppointmentStatus.Cancelled;
            var result = await UpdateAppointmentAsync(appointment, performedByUserId, reason, SD.Cancel_Action);
            if(result.Success)
            {
                _logger?.LogInformation("AppointmentId={AppointmentId} cancelled successfully", appointment.Id);
                return (true, null);
            }
            _logger?.LogWarning("CancelAppointmentAsync failed for AppointmentId={AppointmentId}", appointment.Id);
            return result;
        }

        public Task<bool> IsAppointmentExistsAsync(int appointmentId)
        {
            return _unitOfWork.Appointments.IsAppointmentExistsAsync(appointmentId);
        }

        public Task<bool> IsSlotTakenAsync(int doctorId, DateTime dateTime)
        {
            return _unitOfWork.Appointments.IsSlotTakenAsync(doctorId, dateTime);
        }

        public Task<IEnumerable<DateTime>> GetBookedAppointmentsDateTimeAsync(int doctorId)
        {
            return _unitOfWork.Appointments.GetBookedAppointmentsDateTimeAsync(doctorId);
        }

        public Task<IEnumerable<AppointmentDto>> GetDoctorAppointmentsByIdAsync(int doctorId, Appointment.eAppointmentList listFilter = Appointment.eAppointmentList.All)
        {
            return _unitOfWork.Appointments.GetDoctorAppointmentsByIdAsync(doctorId, listFilter);
        }

        public Task<IEnumerable<DateCountDto>> GetAppointmentCountsByDateRangeAsync(DateTime fromDateInclusive, DateTime toDateExclusive, int? doctorId = null, bool confirmedOnly = false)
        {
            return _unitOfWork.Appointments.GetAppointmentCountsByDateRangeAsync(fromDateInclusive, toDateExclusive, doctorId, confirmedOnly);
        }

        public Task<IEnumerable<AppointmentAuditDto>> GetAppointmentAuditsAsync(int? appointmentId = null, DateTime? from = null, DateTime? to = null, string? action = null, int? skip = null, int? take = null)
        {
            return _unitOfWork.Appointments.GetAppointmentAuditsAsync(appointmentId, from, to, action, skip, take);
        }

        public async Task<Appointment> GetAppointmentByIdAsync(int appointmentId, bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false)
        {
            return await _unitOfWork.Appointments.GetAsync(a => a.Id == appointmentId, asNoTracking, includeProperties, ignoreQueryFilters);
        }

        public Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            return _unitOfWork.Appointments.GetAllAppointmentsAsync();
        }


        public async Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsByPatientIdAsync(int patientId, Appointment.eAppointmentList list = Appointment.eAppointmentList.All)
        {
            var now = DateTime.UtcNow;


            Expression<Func<Appointment, bool>> filter = list switch
            {
                Appointment.eAppointmentList.Upcoming =>
                    a => a.DateTime > now && a.PatientId == patientId,

                Appointment.eAppointmentList.Past =>
                    a => a.DateTime <= now && a.PatientId == patientId,

                _ =>
                    a => a.PatientId == patientId
            };

            return await _unitOfWork.Appointments.GetAllAsync(
                selector:a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    DateTime = a.DateTime,
                    Status = a.Status
                },
                asNoTracking:true,
                filter: filter
                );
        }

        public async Task<AppointmentDetailsDto?> GetAppointmentDetailsByIdAsync(int appointmentId, bool ignoreQueryFilters = false)
        {
            var existingAppointment = await GetAppointmentByIdAsync(appointmentId, ignoreQueryFilters:ignoreQueryFilters);

            if (existingAppointment == null)
                return null;

            var patientDetails = await _patientService.GetPatientDetailsByIdAsync(existingAppointment.PatientId);
            var doctorDetails = await _doctorService.GetDoctorDetailsByIdAsync(existingAppointment.DoctorId);

            if (patientDetails == null || doctorDetails == null)
                return null;

            return new AppointmentDetailsDto
            {
                Id = existingAppointment.Id,
                DateTime = existingAppointment.DateTime,
                Status = existingAppointment.Status,
                CreatedByUserId = existingAppointment.CreatedByUserId,
                CreatedAt = existingAppointment.CreatedAt,
                UpdatedByUserId = existingAppointment.UpdatedByUserId,
                ModifiedAt = existingAppointment.UpdatedAt,
                ActionReason = existingAppointment.ActionReason,
                Patient = patientDetails,
                Doctor = doctorDetails,
                IsDeleted = existingAppointment.IsDeleted,
                MedicalRecordId = _unitOfWork.Context.MedicalRecords
                                        .Where(m => m.AppointmentId == existingAppointment.Id)
                                        .Select(m => (int?)m.Id)
                                        .FirstOrDefault() ?? 0
            };
        }


        // Private helper methods for adding/updating with audit info
        private async Task AddWithAuditAsync(Appointment appointment, string performedByUserId)
        {
            appointment.CreatedByUserId = performedByUserId;
            appointment.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.Appointments.AddAsync(appointment);
        }
        private async Task UpdateWithAuditAsync(Appointment appointment, string performedByUserId, string? reason = null)
        {
            appointment.UpdatedByUserId = performedByUserId;
            appointment.UpdatedAt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(reason)) appointment.ActionReason = reason;
            _unitOfWork.Appointments.Update(appointment);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<AppointmentDto>> GetTodayAppointmentsAsync()
        {
            var today = DateTime.UtcNow;
            var tomorrow = today.AddDays(1);
            return await _unitOfWork.Appointments.GetAllAsync(
                selector: a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    DateTime = a.DateTime,
                    Status = a.Status
                },
                asNoTracking: true,
                filter: a => a.DateTime.Date >= today && a.DateTime.Date < tomorrow
            );
        }

        public async Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsWithDoctorAsync(int doctorId, int patientId)
        {
            return await _unitOfWork.Appointments.GetAllAsync(
                selector: a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DateTime = a.DateTime,
                    Status = a.Status
                },
                filter: a => a.DoctorId == doctorId && a.PatientId == patientId
                );
        }

        // nurse related
        public async Task<IEnumerable<AppointmentDto?>> GetAppointmentsForNurseAsync(Nurse nurse, int? take = null)
        {
             // Placeholder since MedicalRecordId is not fetched in this context
            if (nurse == null)
                return Enumerable.Empty<AppointmentDto?>();

            return await _unitOfWork.Appointments.GetAllAsync(
                selector: a => new AppointmentDto
                {
                    Id = a.Id,
                    DateTime = a.DateTime,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    Status = a.Status,
                    DoctorId = a.DoctorId,
                    PatientId = a.PatientId,
                    MedicalRecordId = _unitOfWork.Context.MedicalRecords
                                        .Where(m => m.AppointmentId == a.Id)
                                        .Select(m => (int?)m.Id)
                                        .FirstOrDefault() ?? 0
                },
                filter: a => a.Doctor != null &&
                              a.Doctor.DepartmentId == nurse.DepartmentId,
                orderBy: q => q.OrderByDescending(a => a.DateTime),
                take: take ?? 3
            );
        }

        public async Task<IEnumerable<PatientDto?>> GetPatientsForNurseAsync(Nurse nurse, int? take = null)
        {
            if (nurse == null)
                return Enumerable.Empty<PatientDto?>();
            return await _unitOfWork.Context.Appointments
                .Where(a => a.Doctor.DepartmentId == nurse.DepartmentId)
                .OrderByDescending(a => a.DateTime)
                .Select(a => new
                {
                    a.PatientId,
                    a.Patient.Name,
                    a.Patient.DateOfBirth,
                    a.Patient.MedicalHistory,
                    a.Patient.PhoneNumber,
                    a.Patient.Email,
                    a.Patient.ImageUrl,
                    a.CreatedAt,
                    a.Patient.Gender,
                    a.Id,
                    MedicalRecordId = _unitOfWork.Context.MedicalRecords
                                        .Where(m => m.AppointmentId == a.Id)
                                        .Select(m => (int?)m.Id)
                                        .FirstOrDefault() ?? 0
                })
                .GroupBy(x => x.PatientId)
                .Select(g => new PatientDto
                {
                    Id = g.Key,
                    Name = g.First().Name,
                    DateOfBirth = g.First().DateOfBirth,
                    MedicalHistory = g.First().MedicalHistory!,
                    PhoneNumber = g.First().PhoneNumber,
                    Email = g.First().Email!,
                    ImageUrl = g.First().ImageUrl, 
                    CreatedAt = g.First().CreatedAt,
                    Gender = g.First().Gender,
                    appointmentId = g.First().Id,
                    MedicalRecordId = g.First().MedicalRecordId

                })
                .Take(take ?? 50)
                .ToListAsync();
        }
        public Task<int> CountAsync()
        {
            return _unitOfWork.Appointments.CountAsync();
        }
        public async Task<IEnumerable<AppointmentDto?>> GetPatientAppointmentsForNurseAsync(Nurse nurse, int patientId, int? take = null)
        {
            if (nurse == null)
                return Enumerable.Empty<AppointmentDto?>();

            return await _unitOfWork.Appointments.GetAllAsync(
                selector: a => new AppointmentDto
                {
                    Id = a.Id,
                    DateTime = a.DateTime,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    Status = a.Status
                },
                filter: a => a.PatientId == patientId &&
                              a.Doctor != null &&
                              a.Doctor.DepartmentId == nurse.DepartmentId,
                orderBy: q => q.OrderByDescending(a => a.DateTime),
                take: take ?? 50
            );
        }

        public async Task<IEnumerable<AppointmentDto?>> GetDoctorAppointmentsForNurseAsync(Nurse nurse, int doctorId, int? take = null)
        {
            if (nurse == null)
                return Enumerable.Empty<AppointmentDto?>();
            return await _unitOfWork.Appointments.GetAllAsync(
                selector: a => new AppointmentDto
                {
                    Id = a.Id,
                    DateTime = a.DateTime,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    Status = a.Status
                },
                filter: a => a.DoctorId == doctorId &&
                              a.Doctor != null &&
                              a.Doctor.DepartmentId == nurse.DepartmentId,
                orderBy: q => q.OrderByDescending(a => a.DateTime),
                take: take ?? 50
            );
        }


        public async Task<List<int>> GetPatientDepartmentsAsync(int patientId)
        {
            return (await _unitOfWork.Appointments.GetAllAsync(
                selector: a => a.Doctor!.DepartmentId,
                filter: a => a.PatientId == patientId,
                distinct: true
            )).ToList();
        }

        // Private helper methods for creating notification

        public async Task BuildNotificationAsync(Appointment appointment, string actionName, string? reason = null)
        {
            var entries = new Dictionary<int, (string Url, bool NotifyAdmin)>
                    {
                        // Patient
                        { appointment.PatientId, ($"/PatientArea/Appointment/Details/{appointment.Id}", false) },

                        // Doctor
                        { appointment.DoctorId, ($"/DoctorArea/Appointment/Details/{appointment.Id}", false) },

                        // Admin ? notifyAdmins = true
                        { 0, ($"/Admin/Appointment/Details/{appointment.Id}", true) },
                    };

            await AddDepartmentNursesAsync(entries, appointment);

            await SendAppointmentNotificationAsync(
            entries,
            GetNotificationTitle(actionName),
            GetNotificationMessage(actionName),
            actionName,
            appointment);
        }
        private async Task SendAppointmentNotificationAsync(
            Dictionary<int, (string Url, bool NotifyAdmin)> userEntries,
            string title,
            string message,
            string actionName,
            Appointment appointment)
        {
            foreach (var kv in userEntries)
            {
                int userId = kv.Key;
                string url = kv.Value.Url;
                bool notifyAdmin = kv.Value.NotifyAdmin;

                var htmlContent = BuildNotificationHtml(
                    appointment,
                    null,
                    actionName,
                    url);

                await _notificationService.CreateForUsersAsync(
                    notifyAdmin ? Enumerable.Empty<int>() : new[] { userId },
                    title,
                    message,
                    url,
                    notifyAdmins: notifyAdmin,
                    htmlContent: htmlContent);
            }
        }


        private string GetNotificationTitle(string actionName) => actionName switch
        {
            SD.Create_Action => " „ ≈‰‘«¡ „Ê⁄œ ÃœÌœ",
            SD.Cancel_Action => " „ ≈·€«¡ „Ê⁄œ",
            SD.Completed_Action => " „ ≈‰Â«¡ „Ê⁄œ",
            SD.SoftDelete_Action => " „ Õ–› „Ê⁄œ",
            SD.HardDelete_Action => " „ Õ–› „Ê⁄œ ‰Â«∆Ì«",
            _ => " „  ÕœÌÀ „Ê⁄œ"
        };

        private string GetNotificationMessage(string actionName) => actionName switch
        {
            SD.Create_Action => " „ √÷«›… „Ê⁄œ ÃœÌœ.",
            SD.Cancel_Action => " „ ≈·€«¡ «·„Ê⁄œ »Ê«”ÿ… √Õœ «·√ÿ—«›.",
            SD.Completed_Action => " „ ≈‰Â«¡ «·„Ê⁄œ »‰Ã«Õ.",
            SD.SoftDelete_Action => " „ Õ–› «·„Ê⁄œ „‰ «·‰Ÿ«„.",
            SD.HardDelete_Action => " „ Õ–› «·„Ê⁄œ ‰Â«∆Ì« „‰ «·‰Ÿ«„.",
            _ => " „  ÕœÌÀ  ›«’Ì· «·„Ê⁄œ."
        };

        private string BuildNotificationHtml(Appointment appointment, string? reason, string actionName, string url)
        {
            var doctorName = appointment.Doctor?.Name ?? "€Ì— „Õœœ";
            var patientName = appointment.Patient?.Name ?? "€Ì— „Õœœ";

            return $@"
                <h2>{GetNotificationTitle(actionName)}</h2>
                <p> «—ÌŒ ÊÊﬁ  «·„Ê⁄œ: <strong>{appointment.DateTime:dd/MM/yyyy HH:mm}</strong></p>
                <p>«·ÿ»Ì»: <strong>{doctorName}</strong></p>
                <p>«·„—Ì÷: <strong>{patientName}</strong></p>
                {(string.IsNullOrWhiteSpace(reason) ? "" : $"<p>«·”»»: {reason}</p>")}
                <p><a href='${url}'>⁄—÷ «· ›«’Ì·</a></p>
                ";
        }

        private async Task AddDepartmentNursesAsync(
            Dictionary<int, (string Url, bool NotifyAdmin)> entries,
            Appointment appointment)
        {
            var doctorDepartmentId = appointment.Doctor?.DepartmentId;

            if (doctorDepartmentId == null)
                return;

            var nurses = await _unitOfWork.Nurses.GetAllAsync(
                filter:n => n.DepartmentId == doctorDepartmentId
            );

            foreach (var nurse in nurses)
            {
                // Avoid duplicates
                if (!entries.ContainsKey(nurse.Id))
                {
                    entries.Add(nurse.Id,
                        ($"/NurseArea/Appointment/Details/{appointment.Id}", false));
                }
            }
        }

        
    }
}
