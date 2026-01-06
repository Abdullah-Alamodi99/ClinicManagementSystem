using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ClinicManagement.Services.Implementations
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppointmentService _appointmentService;
        private readonly ILogger<MedicalRecordService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly INotificationService _notificationService;
        public MedicalRecordService(IUnitOfWork unitOfWork, IAppointmentService appointmentService,
            ILogger<MedicalRecordService> logger,
            IHttpContextAccessor httpContextAccessor,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _appointmentService = appointmentService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _notificationService = notificationService;
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateMedicalRecordAsync(MedicalRecord medicalRecord, string createdByUserId)
        {
            // Ensure appointment exists before adding a medical record
            var appointment = await _appointmentService.GetAppointmentByIdAsync(medicalRecord.AppointmentId, asNoTracking: false);
            if (appointment is null)
                return (false, "Error_AppointmentNotFound");
            if (!await _unitOfWork.MedicalRecords.CanCreateMedicalRecordAsync(medicalRecord.AppointmentId))
                return (false, "Error_CannotCreateMedicalRecord");

            await using IDbContextTransaction tx = await _unitOfWork.BeginTransactionAsync();
            try
            {
                medicalRecord.CreatedByUserId = createdByUserId;
                medicalRecord.CreatedAt = DateTime.UtcNow;
                medicalRecord.VisitDateTime = DateTime.UtcNow;

                await _unitOfWork.MedicalRecords.AddAsync(medicalRecord);
                if (!await _unitOfWork.SaveAsync())
                {
                    await tx.RollbackAsync();
                    _logger.LogError("Failed to save medical record.");
                    return (false, "Error_AddRecord");
                }

                await SetAppointmentCompletedIfDoctorAsync(medicalRecord, appointment);


                // Send notification to relevant users
                var fullMedicalRecord = await _unitOfWork.MedicalRecords.GetAsync(
                    filter: mr => mr.Id == medicalRecord.Id,
                    includeProperties: "Appointment.Patient,Appointment.Doctor",
                    asNoTracking: true);

                if (fullMedicalRecord != null)
                {
                    await BuildNotification(fullMedicalRecord, actionName: SD.Create_Action);
                }

                await tx.CommitAsync();
                _logger.LogInformation("Medical record added successfully.");
                return (true, null);
            }
            catch (Exception)
            {
                await tx.RollbackAsync();
                _logger.LogError("Error occurred while adding medical record.");
                return (false, "SaveFaild");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> SoftDeleteMedicalRecordAsync(MedicalRecord medicalRecord, string performedByUserId, string reason)
        {
            if (medicalRecord == null)
                return (false, "Error_MedicalRecordNotFound");

            if (medicalRecord.IsDeleted)
                return (false, "Error_MedicalRecordAlreadyDeleted");

            if (string.IsNullOrWhiteSpace(reason))
                return (false, "Error_DeletionReasonRequired");

            medicalRecord.IsDeleted = true;
            medicalRecord.DeleteReason = reason;

            var result = await UpdateMedicalRecordAsync(medicalRecord, performedByUserId, actionName: "soft delete");
            if (!result.Success)
                return (true, result.ErrorMessage);

            return (true, null);
        }

        public Task<IEnumerable<MedicalRecordDto>> GetAllMedicalRecordsAsync()
        {
            return _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new MedicalRecordDto
                {
                    Id = mr.Id,
                    VisitDateTime = mr.VisitDateTime,
                    Diagnosis = mr.Diagnosis,
                    VisitDescription = mr.VisitDescription,
                    AppointmentId = mr.AppointmentId,
                    PatientName = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Name
                                    : string.Empty,
                    DoctorName = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Name
                                    : string.Empty,
                    DoctorId = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Id
                                    : 0,
                    PatientId = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Id
                                    : 0
                },
                asNoTracking: true
                );
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetDoctorMedicalRecordsByDoctorIdAsync(int doctorId)
        {
            return await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new MedicalRecordDto
                {
                    Id = mr.Id,
                    VisitDateTime = mr.VisitDateTime,
                    Diagnosis = mr.Diagnosis,
                    VisitDescription = mr.VisitDescription,
                    AppointmentId = mr.AppointmentId,
                    PatientName = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Name
                                    : "غير متوفر",
                    DoctorId = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Id
                                    : 0,
                    PatientId = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Id
                                    : 0,
                },
                asNoTracking: true,
                filter: mr => mr.Appointment.DoctorId == doctorId
                );
        }

        public Task<MedicalRecord> GetMedicalRecordByIdAsync(int id, bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false)
        {
            return _unitOfWork.MedicalRecords.GetAsync(
                filter: mr => mr.Id == id,
                asNoTracking: asNoTracking,
                ignoreQueryFilters: ignoreQueryFilters,
                includeProperties: includeProperties
                );
        }

        public async Task<MedicalRecordCardDto> GetMedicalRecordCardInfoByIdAsync(int medicalRecordId, bool ignoreQueryFilters = false)
        {
            var existingVitalSign = await GetVitalSignByIdAsync(medicalRecordId);
            return await _unitOfWork.MedicalRecords.GetAsync(
                selector: mr => new MedicalRecordCardDto
                {
                    Id = mr.Id,
                    VisitDateTime = mr.VisitDateTime,
                    Diagnosis = mr.Diagnosis ?? string.Empty,
                    DoctorName = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Name
                                    : string.Empty,
                    Specailization = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Specialization
                                    : string.Empty,
                    AdditionalNotes = mr.VisitDescription ?? string.Empty,
                    PatientId = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Id
                                    : 0,
                    PatientName = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Name : string.Empty,
                    PatientImageUrl = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.ImageUrl : null,

                    PatientDateOfBirth = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.DateOfBirth : null,
                    PatientGender = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Gender : default(char),
                    IsDeleted = mr.IsDeleted,
                    DoctorId = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Id
                                    : 0,
                    VitalSign = existingVitalSign
                },
                filter: mr => mr.Id == medicalRecordId,
                asNoTracking: true,
                ignoreQueryFilters: ignoreQueryFilters
                );
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetMedicalRecordsByDoctorAndPatientAsync(int doctorId, int patientId)
        {
            return await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new MedicalRecordDto
                {
                    Id = mr.Id,
                    VisitDateTime = mr.VisitDateTime,
                    Diagnosis = mr.Diagnosis,
                    VisitDescription = mr.VisitDescription,
                    AppointmentId = mr.AppointmentId,
                    PatientName = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Name
                                    : "غير متوفر"
                },
                asNoTracking: true,
                filter: mr => mr.Appointment.DoctorId == doctorId && mr.Appointment.PatientId == patientId
                );
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetPatientMedcialRecordsByIdAsync(int patientId)
        {
            return await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new MedicalRecordDto
                {
                    Id = mr.Id,
                    VisitDateTime = mr.VisitDateTime,
                    Diagnosis = mr.Diagnosis,
                    VisitDescription = mr.VisitDescription,
                    AppointmentId = mr.AppointmentId,
                    PatientName = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Name
                                    : string.Empty,
                    DoctorId = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Id
                                    : 0,
                    PatientId = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Id
                                    : 0,
                    DoctorName = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Name
                                    : string.Empty,
                },
                asNoTracking: true,
                filter: mr => mr.Appointment.PatientId == patientId
                );
        }

        public async Task<bool> IsMedicalRecordExistByIdAsync(int medicalRecordId)
        {
            return await _unitOfWork.MedicalRecords.IsMedicalRecordExistsAsync(medicalRecordId);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateMedicalRecordAsync(MedicalRecord medicalRecord, string UpdatedByUserId, string actionName = "update")
        {
            // Ensure appointment exists before adding a medical record
            var appointment = await _appointmentService.GetAppointmentByIdAsync(medicalRecord.AppointmentId, asNoTracking: false);
            if (appointment is null)
                return (false, "Error_AppointmentNotFound");

            medicalRecord.UpdatedByUserId = UpdatedByUserId;
            medicalRecord.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.MedicalRecords.Update(medicalRecord);

            string errorMessage = GetErrorMessageByActionName(actionName);

            bool save = await _unitOfWork.SaveAsync();
            if (!save)
            {
                _logger.LogError("Failed to update medical record.");
                return (false, errorMessage);
            }

            // method to set appointment completed if the current user is doctor 
            await SetAppointmentCompletedIfDoctorAsync(medicalRecord, appointment);

            // Send notification to relevant users
            var fullMedicalRecord = await _unitOfWork.Context.MedicalRecords
                .IgnoreQueryFilters() // ignore soft delete on Medical Record
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a.Patient)
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a.Doctor)
                .AsNoTracking()
                .FirstOrDefaultAsync(mr => mr.Id == medicalRecord.Id);

            if (fullMedicalRecord != null)
            {
                await BuildNotification(fullMedicalRecord, actionName, medicalRecord);
            }

            return (true, null);
        }


        // private helper methods
        private ClaimsPrincipal? CurrentUser => _httpContextAccessor.HttpContext?.User;


        public async Task<IEnumerable<VitalSignDto?>> GetVitalSignsByNurseIdAsync(int nurseId, int? take = null)
        {
            return await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new VitalSignDto
                {
                    BloodPressure = mr.BloodPressure,
                    Temperature = mr.Temperature,
                    HeartRate = mr.HeartRate,
                    Weight = mr.Weight,
                    NurseNotes = mr.NurseNotes,
                    AppointmentId = mr.AppointmentId,
                    MedicalRecordId = mr.Id
                },
                filter: mr => mr.NurseId == nurseId,
                take: take,
                asNoTracking: true
                );
        }

        public async Task<IEnumerable<VitalSignDto?>> GetPatientVitalSignsAsync(int nurseId, int patientId, int? take = null)
        {
            return await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new VitalSignDto
                {
                    BloodPressure = mr.BloodPressure,
                    Temperature = mr.Temperature,
                    HeartRate = mr.HeartRate,
                    Weight = mr.Weight,
                    NurseNotes = mr.NurseNotes,
                    AppointmentId = mr.AppointmentId,
                    MedicalRecordId = mr.Id
                },
                filter: mr => mr.NurseId == nurseId && mr.Appointment.PatientId == patientId,
                take: take,
                asNoTracking: true
                );
        }
        public Task<int> CountAsync()
        {
            return _unitOfWork.MedicalRecords.CountAsync();
        }

        // Private helper methods for creating notification

        private async Task BuildNotification(MedicalRecord fullMedicalRecord, string actionName, MedicalRecord? newMedicalRecord = null)
        {
            string urlForAdmin = actionName != SD.UpdateVitalSign_Action
                ? $"/Admin/MedicalRecord/Details/{fullMedicalRecord.Id}"
                : $"/Admin/VitalSign/Details?medcialRecordId={fullMedicalRecord.Id}";

            var entries = new Dictionary<int, (string Url, bool NotifyAdmin)>
                {
                    // Patient
                    { fullMedicalRecord.Appointment.PatientId, ($"/PatientArea/MedicalRecord/Details/{fullMedicalRecord.Id}", false) },

                    // Doctor
                    { fullMedicalRecord.Appointment.DoctorId, ($"/DoctorArea/MedicalRecord/Details/{fullMedicalRecord.Id}", false) },

                    // Admin ? notifyAdmins = true
                    { 0, (urlForAdmin, true) },
                };

            if(fullMedicalRecord.NurseId.HasValue && newMedicalRecord != null && actionName == SD.UpdateVitalSign_Action)
            {
                entries[fullMedicalRecord.NurseId.Value] = ($"/NurseArea/VitalSign/Details?medcialRecordId={fullMedicalRecord.Id}", false);
            }

            await SendMedicalRecordNotificationAsync(
                entries,
                GetNotificationTitle(actionName),
                GetNotificationMessage(actionName),
                actionName,
                fullMedicalRecord);
        }

        private async Task SendMedicalRecordNotificationAsync(
            Dictionary<int, (string Url, bool NotifyAdmin)> userEntries,
            string title,
            string message,
            string actionName,
            MedicalRecord medicalRecord)
        {
            foreach (var kv in userEntries)
            {
                int userId = kv.Key;
                string url = kv.Value.Url;
                bool notifyAdmin = kv.Value.NotifyAdmin;

                var htmlContent = BuildNotificationHtml(
                    medicalRecord,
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
            SD.Create_Action => "تم إنشاء سجل طبي جديد",
            SD.Cancel_Action => "تم إلغاء سجل طبي",
            SD.SoftDelete_Action => "تم حذف سجل طبي",
            SD.UpdateVitalSign_Action => "تم تحديث العلامة الحيوية في السجل الطبي",
            _ => "تم تحديث السجل الطبي"
        };

        private string GetNotificationMessage(string actionName) => actionName switch
        {
            SD.Create_Action => "تم أضافة سجل طبي جديد.",
            SD.Cancel_Action => "تم إلغاء السجل الطبي بواسطة أحد الأطراف.",
            SD.SoftDelete_Action => "تم حذف السجل الطبي من النظام.",
            SD.UpdateVitalSign_Action => "تم تحديث العلامة الحيوية في السجل الطبي.",
            _ => "تم تحديث تفاصيل السجل الطبي."
        };

        private string BuildNotificationHtml(MedicalRecord medicalRecord, string? reason, string actionName, string url)
        {
            var doctorName = medicalRecord?.Appointment?.Doctor?.Name ?? "غير محدد";
            var patientName = medicalRecord?.Appointment?.Patient?.Name ?? "غير محدد";

            return $@"
                <h2>{GetNotificationTitle(actionName)}</h2>
                <p>تاريخ أنشاء السجل الطبي: <strong>{medicalRecord!.VisitDateTime:dd/MM/yyyy HH:mm}</strong></p>
                <p>الطبيب: <strong>{doctorName}</strong></p>
                <p>المريض: <strong>{patientName}</strong></p>
                {(string.IsNullOrWhiteSpace(reason) ? "" : $"<p>السبب: {reason}</p>")}
                <p><a href='${url}'>عرض التفاصيل</a></p>
                ";
        }

        private string GetErrorMessageByActionName(string actionName) => actionName switch
        {
            SD.Cancel_Action => "Error_CancelMedicalRecord",
            SD.SoftDelete_Action => "Error_DeleteMedicalRecord",
            SD.UpdateVitalSign_Action => "Error_UpdateVitalSign",
            _ => "Error_UpdateRecord"

        };

        public async Task<VitalSignDto?> GetVitalSignForNurseByIdAsync(int? medicalRecordId, int nurseId)
        {
            return await _unitOfWork.MedicalRecords.GetAsync(
                selector: mr => new VitalSignDto
                {
                    BloodPressure = mr.BloodPressure,
                    Temperature = mr.Temperature,
                    HeartRate = mr.HeartRate,
                    Weight = mr.Weight,
                    NurseNotes = mr.NurseNotes,
                    AppointmentId = mr.AppointmentId,
                    MedicalRecordId = mr.Id,
                    NurseId = mr.NurseId
                },
                filter: mr => mr.Id == medicalRecordId && mr.NurseId == nurseId,
                asNoTracking: true
                );
        }
        public async Task<VitalSignDto?> GetVitalSignByIdAsync(int medicalRecordId)
        {
            return await _unitOfWork.MedicalRecords.GetAsync(
                selector: mr => new VitalSignDto
                {
                    BloodPressure = mr.BloodPressure,
                    Temperature = mr.Temperature,
                    HeartRate = mr.HeartRate,
                    Weight = mr.Weight,
                    NurseNotes = mr.NurseNotes,
                    AppointmentId = mr.AppointmentId,
                    MedicalRecordId = mr.Id,
                    DoctorId = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Id
                                    : 0,
                    PatientId = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Id
                                    : 0,
                    NurseId = mr.NurseId,
                    

                },
                filter: mr => mr.Id == medicalRecordId,
                asNoTracking: true
                );
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateVitalSignByNurseAsync(VitalSignDto vitalSignDto, int nurseId, string performedByUserId)
        {
            var medicalRecord = new MedicalRecord
            {
                AppointmentId = vitalSignDto.AppointmentId,
                NurseId = nurseId,
                BloodPressure = vitalSignDto.BloodPressure,
                Temperature = vitalSignDto.Temperature,
                HeartRate = vitalSignDto.HeartRate,
                Weight = vitalSignDto.Weight,
                NurseNotes = vitalSignDto.NurseNotes,
            };
            return await CreateMedicalRecordAsync(medicalRecord, performedByUserId);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateVitalSignByNurseAsync(VitalSignDto vitalSignDto, int nurseId, string performedByUserId)
        {
            var medicalRecord = await GetMedicalRecordByIdAsync(vitalSignDto.MedicalRecordId, asNoTracking: false);
            if (medicalRecord == null || medicalRecord.NurseId != nurseId)
                return (false, "Error_MedicalRecordNotFound");
            medicalRecord.BloodPressure = vitalSignDto.BloodPressure;
            medicalRecord.Temperature = vitalSignDto.Temperature;
            medicalRecord.HeartRate = vitalSignDto.HeartRate;
            medicalRecord.Weight = vitalSignDto.Weight;
            medicalRecord.NurseNotes = vitalSignDto.NurseNotes;
            return await UpdateMedicalRecordAsync(medicalRecord, performedByUserId, actionName: SD.UpdateVitalSign_Action);
        }
        public async Task<(bool Success, string? ErrorMessage)> UpdateVitalSignAsync(VitalSignDto vitalSignDto, string performedByUserId)
        {
            var medicalRecord = await GetMedicalRecordByIdAsync(vitalSignDto.MedicalRecordId, asNoTracking: false);
            if (medicalRecord == null)
                return (false, "Error_MedicalRecordNotFound");

            medicalRecord.BloodPressure = vitalSignDto.BloodPressure;
            medicalRecord.Temperature = vitalSignDto.Temperature;
            medicalRecord.HeartRate = vitalSignDto.HeartRate;
            medicalRecord.Weight = vitalSignDto.Weight;
            medicalRecord.NurseNotes = vitalSignDto.NurseNotes;
            return await UpdateMedicalRecordAsync(medicalRecord, performedByUserId, actionName: SD.UpdateVitalSign_Action);
        }

        private async Task<bool> SetAppointmentCompletedIfDoctorAsync(
            MedicalRecord medicalRecord,
            Appointment appointment)
        {
            bool isDoctor = CurrentUser?.IsInRole(SD.Role_Doctor) == true;

            if (!isDoctor)
                return true;

            bool hasRequiredFields =
                !string.IsNullOrWhiteSpace(medicalRecord.Diagnosis) ||
                !string.IsNullOrWhiteSpace(medicalRecord.VisitDescription);

            if (!hasRequiredFields)
                return true; // doctor didn't provide enough data; that's fine

            // Pass the already-loaded Appointment entity
            return await _appointmentService.SetCompletedAsync(appointment);
        }

        public bool HasVitalSignChanges(VitalSignDto oldVitalSign, VitalSignDto newVitalSign)
        {
            return oldVitalSign.BloodPressure != newVitalSign.BloodPressure ||
           oldVitalSign.Temperature != newVitalSign.Temperature ||
           oldVitalSign.HeartRate != newVitalSign.HeartRate ||
           oldVitalSign.Weight != newVitalSign.Weight ||
           oldVitalSign.NurseNotes != newVitalSign.NurseNotes;
        }
    }
}
