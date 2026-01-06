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
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class NurseService : INurseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public NurseService(IUnitOfWork unitOfWork,
            IAppointmentService appointmentService,
            IDoctorService doctorService,
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _appointmentService = appointmentService;
            _doctorService = doctorService;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

        private bool IsAdmin =>
                _httpContextAccessor.HttpContext!.User.IsInRole(SD.Role_Admin);

        public async Task<IEnumerable<NurseDto>> GetAllAsync()
        {
            return await _unitOfWork.Nurses.GetAllAsync(
                selector: n => new NurseDto
                {
                    Id = n.Id,
                    Name = n.Name,
                    LicenseNumber = n.LicenseNumber,
                    Specialty = n.Specialty ?? string.Empty,
                    Gender = n.Gender,
                    DateOfBirth = n.DateOfBirth,
                    ImageUrl = n.ImageUrl,

                    Email = n.Email ?? string.Empty,
                    IsActive = n.IsActive,
                },
                asNoTracking: true
                );
        }

        public async Task<Nurse> GetByIdAsync(int id, bool asNoTracking = true, string? includeProperties = null)
        {
            return await _unitOfWork.Nurses.GetAsync(n => n.Id == id, asNoTracking, includeProperties);
        }
        public async Task<bool> IsNurseExistsByNationalNoAsync(string nationalNo)
        {
            return await _unitOfWork.People.AnyAsync(p => p.NationalNo == nationalNo);
        }
        public Task<NurseCardDto> GetCardByIdAsync(int id)
        {
            return _unitOfWork.Nurses.GetAsync(
                selector: n => new NurseCardDto
                {
                    Id = n.Id,
                    LicenseNumber = n.LicenseNumber,
                    Name = n.Name,
                    Specialty = n.Specialty ?? string.Empty,
                    NationalNo = n.NationalNo,
                    DateOfBirth = n.DateOfBirth,
                    PhoneNumber = n.PhoneNumber ?? string.Empty,
                    Email = n.Email ?? string.Empty,
                    Address = n.Address ?? string.Empty,
                    ImageUrl = n.ImageUrl ?? string.Empty,
                    Gender = n.Gender,
                    About = n.About ?? string.Empty,

                }, filter:n => n.Id == id);
        }
        public async Task<(bool Success, string? ErrorMEssage)> UpdateNurseAsync(Nurse nurse, IFormFile? file)
        {

            var nurseFromDb = await GetByIdAsync(nurse.Id);
            if (nurseFromDb == null)
                return (false, "Error_UpdateNurse");

            // prevent editing for none admins users
            if (!IsAdmin && nurseFromDb != null)
            {
                var restrictedFields = new Dictionary<string, (string? oldValue, string? newValue)>
                {
                    { "NationalNo", (nurseFromDb.NationalNo, nurse.NationalNo) },
                    { "LicenseNo", (nurseFromDb.LicenseNumber, nurse.LicenseNumber) },
                    { "Specialty", (nurseFromDb.Specialty, nurse.Specialty) },
                    { "NurseAbout", (nurseFromDb.About, nurse.About) }
                };

                foreach (var field in restrictedFields)
                {
                    if (field.Value.oldValue != field.Value.newValue)
                    {
                        return (false, $"Error_CannotEdit{field.Key}");
                    }
                }
            }

            // check if national number exists
            if (await IsNurseExistsByNationalNoAsync(nurse.NationalNo) && nurseFromDb!.NationalNo != nurse.NationalNo)
                return (false, "Error_NationalNoExists");


            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string doctorImgPath = "images/Nurses";
            string fullPath = Path.Combine(wwwRootPath, doctorImgPath);

            if (file != null)
            {
                nurse.ImageUrl = await UploadImgHelper.UploadFileAsync(file, fullPath);
            }

            // delete old image
            if (!string.IsNullOrEmpty(nurseFromDb.ImageUrl) && file != null)
            {
                string OldImgPath = Path.Combine(fullPath, nurseFromDb.ImageUrl);
                UploadImgHelper.DeleteFile(OldImgPath);
            }
            _unitOfWork.Nurses.Update(nurse);
            if (await _unitOfWork.SaveAsync())
                return (true, null);
            else
                return (false, "Error_UpdateNurse");

        }
        public async Task<(bool Success, string? ErrorMessage)> DeleteNurseImageAsync(int nurseId)
        {
            var nurseFromDb = await GetByIdAsync (nurseId, asNoTracking: false);
            if (nurseFromDb == null)
                return (false, "Error_NurseNotFound");

            if (!string.IsNullOrEmpty(nurseFromDb.ImageUrl))
            {
                string OldImgPath = Path.Combine(_webHostEnvironment.WebRootPath, @"images/Nurses/", nurseFromDb.ImageUrl);
                UploadImgHelper.DeleteFile(OldImgPath);
                nurseFromDb.ImageUrl = null;

                bool isDeleted = await _unitOfWork.SaveAsync();
                if (isDeleted)
                    return (true, null);

                return (false, "Error_DeleteImage");
            }
            return (false, "NoImageToDelete");
        }
        public Task<int> CountAsync()
        {
            return _unitOfWork.Nurses.CountAsync();
        }
        public async Task<(bool Success, string? ErrorMessage)> ToggleActiveAsync(Nurse nurse, string UpdatedByUserId)
        {
            nurse.IsActive = !nurse.IsActive;
            nurse.UpdatedAt = DateTime.Now;
            nurse.UpdatedByUserId = UpdatedByUserId;

            _unitOfWork.Nurses.Update(nurse);
            return await _unitOfWork.SaveAsync()
                    ? (true, null)
                    : (false, "Error_ToggleActive");
        }
        public async Task<IEnumerable<NurseActivityDto>> GetNurseActivitiesAsync(int nurseId, bool today = false)
        {
            if (today)
                return await GetNurseActivitiesTodayAsync(nurseId);

            return await GetAllNurseActivitiesAsync(nurseId);
        }

        private async Task<IEnumerable<NurseActivityDto>> GetNurseActivitiesTodayAsync(int nurseId)
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            return await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new NurseActivityDto
                {
                    DoctorId = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Id
                                    : 0,
                    PatientId = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Id
                                    : 0,
                    MedicalRecordId = mr.Id,
                    NurseId = mr.NurseId,
                    NurseName = mr.Nurse != null ? mr.Nurse.Name : string.Empty,
                    DoctorName = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Name
                                    : string.Empty,
                    PatientName = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Name
                                    : string.Empty,
                    BloodPressure = mr.BloodPressure ?? string.Empty,
                    RecordedAt = mr.VisitDateTime,
                    Temperature = mr.Temperature,
                    HeartRate = mr.HeartRate,
                    Weight = mr.Weight,
                    NurseNotes = mr.NurseNotes ?? string.Empty,
                },
                filter:
                    mr => mr.NurseId == nurseId &&
                    mr.VisitDateTime >= today &&
                    mr.VisitDateTime < tomorrow,

                asNoTracking: true
                );
        }
        private async Task<IEnumerable<NurseActivityDto>> GetAllNurseActivitiesAsync(int nurseId)
        {
            return await _unitOfWork.MedicalRecords.GetAllAsync(
                selector: mr => new NurseActivityDto
                {
                    DoctorId = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Id
                                    : 0,
                    PatientId = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Id
                                    : 0,
                    MedicalRecordId = mr.Id,
                    NurseId = mr.NurseId,
                    NurseName = mr.Nurse != null ? mr.Nurse.Name : string.Empty,
                    DoctorName = mr.Appointment != null && mr.Appointment.Doctor != null
                                    ? mr.Appointment.Doctor.Name
                                    : string.Empty,
                    PatientName = mr.Appointment != null && mr.Appointment.Patient != null
                                    ? mr.Appointment.Patient.Name
                                    : string.Empty,
                    BloodPressure = mr.BloodPressure ?? string.Empty,
                    RecordedAt = mr.VisitDateTime,
                    Temperature = mr.Temperature,
                    HeartRate = mr.HeartRate,
                    Weight = mr.Weight,
                    NurseNotes = mr.NurseNotes ?? string.Empty,
                },
                filter:
                    mr => mr.NurseId == nurseId,

                asNoTracking: true
                );
        }

        public async Task<NurseDashboardVM?> GetNurseDashboardDataAsync(int nurseId, int? take = null)
        {
            var now = DateTime.UtcNow;
            var tomorrow = now.AddDays(1);

            var nurse = await _unitOfWork.Nurses.GetAsync(n => n.Id == nurseId);

            if (nurse == null)
                return null;

            var todaysAppointmentsCount = await _unitOfWork.Appointments.CountAsync(
                a => a.Doctor.DepartmentId == nurse.DepartmentId &&
                     a.DateTime >= now && a.DateTime < tomorrow);

            var patientsCount = await _unitOfWork.Context.Appointments
                .Where(a => a.Doctor.DepartmentId == nurse.DepartmentId)
                .Select(a => a.PatientId)
                .Distinct()
                .CountAsync();

            var doctorsCount = await _unitOfWork.Doctors.CountAsync(
                d => d.DepartmentId == nurse.DepartmentId);

            var measurementsCount = await _unitOfWork.MedicalRecords.CountAsync(
                mr => mr.NurseId == nurseId);

            var recentPatients = await _unitOfWork.Context.Appointments
                .Where(a => a.Doctor.DepartmentId == nurse.DepartmentId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    a.PatientId,
                    PatientName = a.Patient.Name,
                    a.CreatedAt
                })
                .GroupBy(x => x.PatientId)        
                .Select(g => new RecentPatientsDto
                {
                    Id = g.Key,
                    Name = g.First().PatientName,
                    CreatedAt = g.First().CreatedAt
                })
                .Take(take ?? 3)                  
                .ToListAsync();

            var recentAppointments = await _unitOfWork.Appointments.GetAllAsync(
                selector: a => new AppointmentDto
                {
                    Id = a.Id,
                    DateTime = a.DateTime,
                    PatientName = a.Patient != null ? a.Patient.Name : string.Empty,
                    DoctorName = a.Doctor != null ? a.Doctor.Name : string.Empty,
                    Status = a.Status
                },
                filter: a => a.Doctor != null &&
                              a.Doctor.DepartmentId == nurse.DepartmentId &&
                              a.DateTime >= now && a.DateTime < tomorrow,
                orderBy:q => q.OrderByDescending(a => a.DateTime),
                take: take ?? 3
                );

            var dashboardData = new NurseDashboardVM
            {
                TodaysAppointmentsCount = todaysAppointmentsCount,
                PatientsCount = patientsCount,
                DoctorsCount = doctorsCount,
                MeasurementsCount = measurementsCount,
                RecentPatients = recentPatients,
                RecentAppointments = recentAppointments
            };
            return dashboardData;
        }

        public async Task<IEnumerable<PatientDto?>> GetPatientsAsync(Nurse nurse, int? take = null)
        {
            return await _appointmentService.GetPatientsForNurseAsync(nurse, take);
        }

        public async Task<IEnumerable<DoctorDto?>> GetDoctorsAsync(Nurse nurse, int? take = null)
        {
            return await _doctorService.GetDoctorsForNurseAsync(nurse, take);
        }

        public async Task<IEnumerable<AppointmentDto?>> GetAppointmentsAsync(Nurse nurse, int? take = null)
        {
            return await _appointmentService.GetAppointmentsForNurseAsync(nurse, take);
        }
    }
}
