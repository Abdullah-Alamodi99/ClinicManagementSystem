using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMedicalRecordService _medicalRecordService;
        private readonly INotificationService _notificationService;
        public PrescriptionService(IUnitOfWork unitOfWork, 
            IMedicalRecordService medicalRecordService,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _medicalRecordService = medicalRecordService;
            _notificationService = notificationService;
        }

        public async Task<(bool Success, string? ErrorMessage)> CreatePrescriptionAsync(Prescription prescription, string createdByUserId)
        {
            var record = await _unitOfWork.MedicalRecords.GetAsync(
                filter: r => r.Id == prescription.MedicalRecordID
            );

            if (record == null)
                return (false, "Error_RecordNotFound");

            prescription.CreatedByUserId = createdByUserId;
            prescription.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Prescriptions.AddAsync(prescription);
            var saved = await _unitOfWork.SaveAsync();
            if(saved)
            {
                var fullPrescription = await _unitOfWork.Prescriptions.GetAsync(
                    filter: p => p.Id == prescription.Id,
                    includeProperties: "MedicalRecord.Appointment.Doctor,MedicalRecord.Appointment.Patient",
                    asNoTracking: true
                );
                if(fullPrescription != null)
                {
                    var entries = new Dictionary<int, (string Url, bool NotifyAdmin)>
                    {
                        // Patient
                        { fullPrescription.MedicalRecord.Appointment.PatientId, ($"/PatientArea/Prescription/Details/{prescription.Id}", false) },

                        // Doctor
                        { fullPrescription.MedicalRecord.Appointment.DoctorId, ($"/DoctorArea/Prescription/Details/{prescription.Id}", false) },

                        // Admin → notifyAdmins = true
                        { 0, ($"/Admin/Prescription/Details/{fullPrescription.Id}", true) },
                    };

                    await SendPrescriptionNotificationAsync(
                        entries,
                        GetNotificationTitle("create"),
                        GetNotificationMessage("create"),
                        "create",
                        fullPrescription);
                    return (true, null);
                }
            }

            return(false, "Error_AddPrescription");
        }

        public async Task<(bool Success, string? ErrorMessage)> SoftDeletePrescriptionAsync(Prescription prescription, string performedByUserId, string reason)
        {
            if(prescription == null)
                return (false, "Error_PrescriptionNotFound");

            if(prescription.IsDeleted)
                return (false, "Error_PrescriptionAlreadyDeleted");

            if(string.IsNullOrWhiteSpace(reason))
                return (false, "Error_DeletionReasonRequired");

            prescription.IsDeleted = true;
            prescription.DeleteReason = reason.Trim();

            var result = await UpdatePrescriptionAsync(prescription, performedByUserId, "soft delete");
            if(!result.Success)
                return (false,result.ErrorMessage);

            return (true, null);
        }

        public async Task<IEnumerable<PrescriptionDto>> GetAllPrescriptionsAsync()
        {
            return await _unitOfWork.Prescriptions.GetAllAsync(
                selector: p => new PrescriptionDto
                {
                    Id = p.Id,
                    MedicalRecordID = p.MedicalRecordID,
                    MedicationName = p.MedicationName,
                    Dosage = p.Dosage,
                    Frequency = p.Frequency,
                    PrescripedStartDate = p.StartDate,
                    PrescripedEndDate = p.EndDate,
                    DoctorName = p.MedicalRecord != null &&
                                 p.MedicalRecord.Appointment != null &&
                                 p.MedicalRecord.Appointment.Doctor != null
                                 ? p.MedicalRecord.Appointment.Doctor.Name : string.Empty,
                    PatientName = p.MedicalRecord != null &&
                                  p.MedicalRecord.Appointment != null &&
                                  p.MedicalRecord.Appointment.Patient != null
                                  ? p.MedicalRecord.Appointment.Patient.Name : string.Empty,
                    DoctorId = p.MedicalRecord != null &&
                               p.MedicalRecord.Appointment != null
                               ? p.MedicalRecord.Appointment.DoctorId : 0,
                    PatientId = p.MedicalRecord != null &&
                                p.MedicalRecord.Appointment != null
                                ? p.MedicalRecord.Appointment.PatientId : 0,
                    Status = p.PrescriptionStatus,
                    StatusString = p.PrescriptionStatusString
                },
                asNoTracking: true
                );
        }

        public async Task<IEnumerable<PrescriptionDto>> GetDoctorPatientPrescriptionsAsync(int doctorId, int patientId)
        {
            return await _unitOfWork.Prescriptions.GetAllAsync(
                selector: p => new PrescriptionDto
                {
                    Id = p.Id,
                    MedicalRecordID = p.MedicalRecordID,
                    MedicationName = p.MedicationName,
                    Dosage = p.Dosage,
                    Frequency = p.Frequency,
                    PrescripedStartDate = p.StartDate,
                    PrescripedEndDate = p.EndDate
                },
                asNoTracking: true,
                filter: p => p.MedicalRecord.Appointment.DoctorId == doctorId 
                && p.MedicalRecord.Appointment.PatientId == patientId
                );
        }

        public async Task<IEnumerable<PrescriptionDto>> GetDoctorPrescriptionsByIdAsync(int doctorId)
        {
            return await _unitOfWork.Prescriptions.GetAllAsync(
                selector: p => new PrescriptionDto
                {
                    Id = p.Id,
                    MedicalRecordID = p.MedicalRecordID,
                    MedicationName = p.MedicationName,
                    Dosage = p.Dosage,
                    Frequency = p.Frequency,
                    PrescripedStartDate = p.StartDate,
                    PrescripedEndDate = p.EndDate,
                    PatientId = p.MedicalRecord != null &&
                                p.MedicalRecord.Appointment != null
                                ? p.MedicalRecord.Appointment.PatientId : 0,
                    Status = p.PrescriptionStatus,
                    StatusString = p.PrescriptionStatusString
                    
                },
                asNoTracking: true,
                filter: p => p.MedicalRecord.Appointment.DoctorId == doctorId
                );
        }

        public async Task<IEnumerable<PrescriptionDto>> GetPatientPrescriptionsByPatientIdAsync(int patientId)
        {
            return await _unitOfWork.Prescriptions.GetAllAsync(
                selector: p => new PrescriptionDto
            {
                Id = p.Id,
                MedicalRecordID = p.MedicalRecordID,
                MedicationName = p.MedicationName,
                Dosage = p.Dosage,
                Frequency = p.Frequency,
                PrescripedStartDate = p.StartDate,
                PrescripedEndDate = p.EndDate,
                DoctorId = p.MedicalRecord != null &&
                           p.MedicalRecord.Appointment != null
                           ? p.MedicalRecord.Appointment.DoctorId : 0,
                }, filter: p => p.MedicalRecord.Appointment.PatientId == patientId);
        }

        public async Task<Prescription> GetPrescriptionByIdAsync(int prescriptionId, bool asNoTracking = true, string? includePrperties = null, bool ignoreQueryFilters = false)
        {
            return await _unitOfWork.Prescriptions.GetAsync(
                asNoTracking: asNoTracking,
                includeProperties: includePrperties,
                ignoreQueryFilters: ignoreQueryFilters,
                filter: p => p.Id == prescriptionId
                );
        }

        public async Task<PrescriptionCardDto> GetPrescriptionCardInfoByIdAsync(int prescriptionId, bool ignoreQueryFilters = false)
        {
            return await _unitOfWork.Prescriptions.GetAsync(
                selector: p => new PrescriptionCardDto
                {
                    Id = p.Id,
                    MedicationName = p.MedicationName,
                    MedicalRecordId = p.MedicalRecordID,
                    Dosage = p.Dosage,
                    Frequency = p.Frequency,
                    PrescripedStartDate = p.StartDate,
                    PrescripedEndDate = p.EndDate,
                    SpecialInstructions = p.SpecialInstructions,
                    DoctorName = p.MedicalRecord != null &&
                                 p.MedicalRecord.Appointment != null &&
                                 p.MedicalRecord.Appointment.Doctor != null
                                 ? p.MedicalRecord.Appointment.Doctor.Name : string.Empty,
                    IsDeleted = p.IsDeleted,
                    DoctorId = p.MedicalRecord != null &&
                               p.MedicalRecord.Appointment != null
                               ? p.MedicalRecord.Appointment.DoctorId : 0,
                    Status = p.PrescriptionStatus
                },
                filter: p => p.Id == prescriptionId,
                asNoTracking: true,
                ignoreQueryFilters: ignoreQueryFilters
                );
        }

        public async Task<PrescriptionPdfDto> GetPrescriptionPdfInfoByIdAsync(int prescriptionId, bool ignoreQueryFilters = false)
        {
            return await _unitOfWork.Prescriptions.GetAsync(
                selector: p => new PrescriptionPdfDto
                {
                    PrescriptionId = p.Id,
                    MedicationName = p.MedicationName,
                    Dosage = p.Dosage,
                    Frequency = p.Frequency,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    SpecialInstructions = p.SpecialInstructions ?? string.Empty,
                    PatientName = p.MedicalRecord != null &&
                                  p.MedicalRecord.Appointment != null &&
                                  p.MedicalRecord.Appointment.Patient != null
                                  ? p.MedicalRecord.Appointment.Patient.Name
                                  : string.Empty,
                    PatientDateOfBirth = p.MedicalRecord != null &&
                                         p.MedicalRecord.Appointment != null &&
                                         p.MedicalRecord.Appointment.Patient != null
                                         ? p.MedicalRecord.Appointment.Patient.DateOfBirth
                                         : null,
                    DoctorName = p.MedicalRecord != null &&
                                  p.MedicalRecord.Appointment != null &&
                                  p.MedicalRecord.Appointment.Doctor != null
                                  ? p.MedicalRecord.Appointment.Doctor.Name
                                  : string.Empty,
                    MedicalRecordId = p.MedicalRecordID,
                    Diagnosis = p.MedicalRecord != null 
                                ? (p.MedicalRecord.Diagnosis ?? string.Empty) 
                                : string.Empty,
                    
                    DoctorId = p.MedicalRecord != null &&
                               p.MedicalRecord.Appointment != null
                               ? p.MedicalRecord.Appointment.DoctorId : 0,
                    PatientId = p.MedicalRecord != null &&
                                p.MedicalRecord.Appointment != null
                                ? p.MedicalRecord.Appointment.PatientId : 0,
                    IsDeleted = p.IsDeleted,
                    Status = p.PrescriptionStatus,
                    
                },
                asNoTracking: true,
                filter:p => p.Id == prescriptionId,
                ignoreQueryFilters: ignoreQueryFilters
                );
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdatePrescriptionAsync(Prescription prescription, string updatedByUserId, string actionName = "update")
        {
            var record = await _unitOfWork.MedicalRecords.GetAsync(
                filter: r => r.Id == prescription.MedicalRecordID
            );

            if (record == null)
                return (false, "Error_RecordNotFound");

            prescription.UpdatedByUserId = updatedByUserId;
            prescription.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Prescriptions.Update(prescription);

            var errorMessage = GetErrorMessageByActionName(actionName);

            var saved = await _unitOfWork.SaveAsync();
            if (!saved)
                return (false, errorMessage);

            var fullPrescription = await _unitOfWork.Context.Prescriptions
                .IgnoreQueryFilters() // ignore soft delete on Prescription
                .Include(p => p.MedicalRecord)
                    .ThenInclude(mr => mr.Appointment)
                        .ThenInclude(a => a.Doctor)
                .Include(p => p.MedicalRecord)
                    .ThenInclude(mr => mr.Appointment)
                        .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(p => p.Id == prescription.Id);

            if (fullPrescription != null)
            {
                var entries = new Dictionary<int, (string Url, bool NotifyAdmin)>
                {
                    // Patient
                    { fullPrescription.MedicalRecord.Appointment.PatientId, ($"/PatientArea/Prescription/Details/{prescription.Id}", false) },

                    // Doctor
                    { fullPrescription.MedicalRecord.Appointment.DoctorId, ($"/DoctorArea/Prescription/Details/{prescription.Id}", false) },

                    // Admin → notifyAdmins = true
                    { 0, ($"/Admin/Prescription/Details/{fullPrescription.Id}", true) },
                };


                await SendPrescriptionNotificationAsync(
                    entries,
                    GetNotificationTitle(actionName),
                    GetNotificationMessage(actionName),
                    actionName,
                    fullPrescription);
            }
            
            return (true, null);

        }

        public async Task<(bool Success, string? ErrorMessage)> CancelPrescriptionAsync(
            Prescription prescription,
            string performedByUserId,
            string reason)
        {
            if (prescription == null)
                return (false, "Error_PrescriptionNotFound");

            if (prescription.IsDeleted)
                return (false, "Error_CannotModifyDeletedPrescription");

            if (prescription.PrescriptionStatus == Prescription.enPrescriptionStatus.Cancelled)
                return (false, "Error_PrescriptionAlreadyCancelled");

            if (string.IsNullOrWhiteSpace(reason))
                return (false, "Error_CancellationReasonRequired");

            prescription.PrescriptionStatus = Prescription.enPrescriptionStatus.Cancelled;
            prescription.CancellationReason = reason.Trim();

            var result = await UpdatePrescriptionAsync(prescription, performedByUserId, "cancel");

            if(!result.Success)
                return(false,  result.ErrorMessage);

            return (true, null);
        }

        public Task<int> CountAsync()
        {
            return _unitOfWork.Prescriptions.CountAsync();
        }

        // private methods can be added here if needed
        private async Task SendPrescriptionNotificationAsync(
            Dictionary<int, (string Url, bool NotifyAdmin)> userEntries,
            string title,
            string message,
            string actionName,
            Prescription prescription)
        {
            foreach (var kv in userEntries)
            {
                int userId = kv.Key;
                string url = kv.Value.Url;
                bool notifyAdmin = kv.Value.NotifyAdmin;

                var htmlContent = BuildNotificationHtml(
                    prescription,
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
            "create" => "تم إنشاء وصفة طبية جديدة",
            "cancel" => "تم إلغاء وصفة طبية",
            "soft delete" => "تم حذف وصفة طبية",
            _ => "تم تحديث الوصفة الطبية"
        };

        private string GetNotificationMessage(string actionName) => actionName switch
        {
            "create" => "تم أضافة وصفة طبية جديدة.",
            "cancel" => "تم إلغاء وصفة طبية بواسطة أحد الأطراف.",
            "soft delete" => "تم حذف الوصفة الطبية من النظام.",
            _ => "تم تحديث تفاصيل الوصفة الطبية."
        };

        private string BuildNotificationHtml(Prescription prescription, string? reason, string actionName, string url)
        {
            var doctorName = prescription.MedicalRecord?.Appointment?.Doctor?.Name ?? "غير محدد";
            var patientName = prescription.MedicalRecord?.Appointment?.Patient?.Name ?? "غير محدد";

            return $@"
                <h2>{GetNotificationTitle(actionName)}</h2>
                <p>تاريخ أنشاء الوصفة الطبية: <strong>{prescription!.CreatedAt:dd/MM/yyyy HH:mm}</strong></p>
                <p>الطبيب: <strong>{doctorName}</strong></p>
                <p>المريض: <strong>{patientName}</strong></p>
                {(string.IsNullOrWhiteSpace(reason) ? "" : $"<p>السبب: {reason}</p>")}
                <p><a href='${url}'>عرض التفاصيل</a></p>
                ";
        }

        private string GetErrorMessageByActionName(string actionName) => actionName switch
        {
            "cancel" => "Error_CancelPrescription",
            "soft delete" => "Error_DeletePrescription",
            _ => "Error_UpdatePrescription"

        };
    }
}
