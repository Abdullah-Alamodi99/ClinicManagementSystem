using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class PatientService: IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IApplicationUserService _applicationUserService;
        public PatientService(IUnitOfWork unitOfWork, 
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            IApplicationUserService applicationUserService)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _applicationUserService = applicationUserService;
        }

        private bool UserIsAdmin =>
                _httpContextAccessor.HttpContext!.User.IsInRole(SD.Role_Admin);

        public async Task<(bool Success, string? ErrorMessage)> DeletePatientImageAsync(int patientId)
        {
            var patientFromDb = await GetPatientByIdAsync(patientId, asNoTracking: false);
            if (patientFromDb == null)
                return (false, "Patient_NotFound");

            if (!string.IsNullOrEmpty(patientFromDb.ImageUrl))
            {
                string OldImgPath = Path.Combine(_webHostEnvironment.WebRootPath, @"images/Patients/", patientFromDb.ImageUrl);
                UploadImgHelper.DeleteFile(OldImgPath);
                DeleteImage(patientFromDb);

                bool isDeleted = await _unitOfWork.SaveAsync();
                if (isDeleted)
                    return (true, null);

                return (false, "Error_DeleteImage");
            }
            return (false, "NoImageToDelete");
        }

        public void DeleteImage(Patient patient)
        {
            patient.ImageUrl = null;
            _unitOfWork.Patients.Update(patient);
        }

        public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync()
        {
            return await _unitOfWork.Patients.GetAllAsync(
                selector: p => new PatientDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    NationalNo = p.NationalNo,
                    DateOfBirth = p.DateOfBirth,
                    PhoneNumber = p.PhoneNumber,
                    MedicalHistory = p.MedicalHistory ?? string.Empty,
                    Gender = p.Gender,
                    IsActive = p.IsActive,
                },
                asNoTracking:true,
                orderBy: q => q.OrderBy(p => p.Name)
            );
        }
        public async Task<(bool Success, string? ErrorMessage)> ToggleActiveAsync(Patient patient, string UpdatedByUserId)
        {
            patient.IsActive = !patient.IsActive;
            patient.UpdatedAt = DateTime.Now;
            patient.UpdatedByUserId = UpdatedByUserId;

            _unitOfWork.Patients.Update(patient);
            return await _unitOfWork.SaveAsync()
                    ? (true, null)
                    : (false, "Error_ToggleActive");
        }
        public async Task<Patient> GetPatientByIdAsync(int patientId, bool asNoTracking = true)
        {
            return await _unitOfWork.Patients.GetAsync(p => p.Id == patientId, asNoTracking);
        }

        public Task<bool> IsPatientExistsAsync(string nationalNo)
        {
            return _unitOfWork.People.IsPersonExistsByNationalNoAsync(nationalNo);
        }
        public Task<bool> IsPatientExistsAsync(int patientId)
        {
            return _unitOfWork.Patients.AnyAsync(p => p.Id == patientId);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdatePatientAsync(Patient patient, IFormFile? file)
        {
            // Update Patient
            var patientFromDb = await GetPatientByIdAsync(patient.Id);
            if (patientFromDb == null)
                return (false, "Error_UpdatePatient");

            // prevent editing national number by none admin users
            if (patientFromDb != null && patientFromDb.NationalNo != patient.NationalNo && !UserIsAdmin)
                return (false, "CannotEditNationalNo");

            // check if national number exists
            if (await IsPatientExistsAsync(patientFromDb!.NationalNo) && patientFromDb.NationalNo != patientFromDb.NationalNo)
                return (false, "Error_NationalNoExists");

            if(patientFromDb.MedicalHistory != patient.MedicalHistory)
                return(false, "Error_OnlyDoctorsCanEditMedicalHistory");

            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string doctorImgPath = "images/Patients";
            string fullPath = Path.Combine(wwwRootPath, doctorImgPath);

            if (file != null)
            {
                patient.ImageUrl = await UploadImgHelper.UploadFileAsync(file, fullPath);
            }

            // delete old image
            if (!string.IsNullOrEmpty(patientFromDb.ImageUrl) && file != null)
            {
                string OldImgPath = Path.Combine(fullPath, patientFromDb.ImageUrl);
                UploadImgHelper.DeleteFile(OldImgPath);
            }
            _unitOfWork.Patients.Update(patient);
            if (await _unitOfWork.SaveAsync())
                return (true, null);
            else
                return (false, "Error_UpdatePatient");
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateMedicalHistoryAsync(Patient patient, string medicalHistory, string UpdatedByUserId)
        {
            patient.MedicalHistory = medicalHistory;
            patient.UpdatedByUserId = UpdatedByUserId;
            patient.UpdatedAt = DateTime.Now;

            _unitOfWork.Patients.Update(patient);
            var saved = await _unitOfWork.SaveAsync();

            return saved ? (true, null) : (false, "Error_UpdatingMedicalHistory");
        }

        public async Task<PatientDashboardVM> GetPatientDashboardAsync(int patientId, string patientName)
        {
            var now = DateTime.UtcNow;

            var upcomingCount = await _unitOfWork.Appointments.CountAsync(a => a.PatientId == patientId && a.DateTime >= now);

            var recordsCount = await _unitOfWork.MedicalRecords.CountAsync(mr => mr.Appointment.PatientId == patientId);

            var prescriptionsCount = await _unitOfWork.Prescriptions.CountAsync(p => p.MedicalRecord.Appointment.PatientId == patientId);

            var completedCount = await _unitOfWork.Appointments.CountAsync(
                a => a.PatientId == patientId && a.Status == (byte)Appointment.eAppointmentStatus.Completed);

            var lastAppointments = (await _unitOfWork.Appointments.GetAllAsync(
                
                selector: a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    DoctorSpecialization = a.Doctor != null ? a.Doctor.Specialization : string.Empty,
                    DateTime = a.DateTime,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt
                },
                distinct: false,
                filter: a => a.PatientId == patientId,
                orderBy: q => q.OrderByDescending(a => a.CreatedAt),
                take:3,
                asNoTracking: true)).ToList();

            var prescriptions = (await _unitOfWork.Prescriptions.GetAllAsync(
                selector: p => new PrescriptionDto
                {
                    Id = p.Id,
                    MedicationName = p.MedicationName,
                    Dosage = p.Dosage,
                    Frequency = p.Frequency,
                    PrescripedStartDate = p.StartDate,
                    PrescripedEndDate = p.EndDate,
                    DoctorName = p.MedicalRecord != null && p.MedicalRecord.Appointment != null && p.MedicalRecord.Appointment.Doctor != null ? p.MedicalRecord.Appointment.Doctor.Name : string.Empty
                },
                distinct: false,
                filter: p => p.MedicalRecord.Appointment.PatientId == patientId,
                orderBy: q => q.OrderByDescending(p => p.StartDate),
                take:3,
                asNoTracking: true)).ToList();

            var medicalRecords = (await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new MedicalRecordDto
                {
                    Id = mr.Id,
                    VisitDescription = mr.VisitDescription,
                    Diagnosis = mr.Diagnosis,
                    AdditionalNotes = mr.AdditionalNotes ?? string.Empty,
                    DoctorName = mr.Appointment != null && mr.Appointment.Doctor != null ? mr.Appointment.Doctor.Name : string.Empty,
                    VisitDateTime = mr.VisitDateTime
                },
                distinct: false,
                filter: mr => mr.Appointment.PatientId == patientId,
                orderBy: q => q.OrderByDescending(mr => mr.VisitDateTime),
                take:3,
                asNoTracking: true)).ToList();

            return new PatientDashboardVM
            {
                Id = patientId,
                Name = patientName,
                UpcomingAppointmentsCount = upcomingCount,
                MedicalRecordsCount = recordsCount,
                PrescriptionsCount = prescriptionsCount,
                CompletedAppointmentsCount = completedCount,
                LastAppointments = lastAppointments,
                Prescriptions = prescriptions,
                MedicalRecords = medicalRecords
            };
        }

        public async Task<PatientDetailsDto?> GetPatientDetailsByIdAsync(int patientId, int? doctorId = null, bool ignoreQueryFilters = false)
        {
            var now = DateTime.Now;

            var appointments = _unitOfWork.Appointments.AsQueryable()
                .Where(a => a.PatientId == patientId);

            if(ignoreQueryFilters)
            {
                appointments = appointments.IgnoreQueryFilters();
            }

            // filter by doctor if doctorId is provided
            if (doctorId.HasValue)
            {
                appointments = appointments.Where(a => a.DoctorId == doctorId.Value);
            }

            var groupedCounts = await appointments
                .GroupBy(a => 1)
                .Select(g => new
                {
                    Total = g.Count(),
                    Upcoming = g.Count(a => a.DateTime >= now),
                    Completed = g.Count(a => a.Status == (byte)Appointment.eAppointmentStatus.Completed)
                })
                .FirstOrDefaultAsync();

            var userId = await _applicationUserService.GetUserIdByPersonIdAsync(patientId);

            return await _unitOfWork.Patients.GetAsync(
                selector: d => new PatientDetailsDto
                {
                    Id = d.Id,
                    NationalNo = d.NationalNo,
                    Name = d.Name,
                    DateOfBirth = d.DateOfBirth,
                    PhoneNumber = d.PhoneNumber,
                    Address = d.Address ?? string.Empty,
                    Gender = d.Gender,
                    ImageUrl = d.ImageUrl,
                    Email = d.Email ?? string.Empty,
                    IsActive = d.IsActive,
                    UserId = userId,
                    MedicalHistory = d.MedicalHistory ?? string.Empty,
                    AppointmentsCount = groupedCounts != null ? groupedCounts.Total : 0,
                    UpcomingAppointmentsCount = groupedCounts != null ? groupedCounts.Upcoming : 0,
                    CompletedAppointmentsCount = groupedCounts != null ? groupedCounts.Completed :0
                }
                , filter: d => d.Id == patientId
                );
        }
        public Task<int> CountAsync()
        {
            return _unitOfWork.Patients.CountAsync();
        }
    }
}
