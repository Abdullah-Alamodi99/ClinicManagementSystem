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
using System.Linq.Expressions;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class DoctorService:IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public DoctorService(IUnitOfWork unitOfWork,
            IWebHostEnvironment webHostEnvironment,
            IApplicationUserService applicationUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _applicationUserService = applicationUserService;
            _httpContextAccessor = httpContextAccessor;
        }

        private bool IsAdmin =>
                _httpContextAccessor.HttpContext!.User.IsInRole(SD.Role_Admin);

        public async Task<int> CountAsync()
        {
            return await _unitOfWork.Doctors.CountAsync();
        }

        public async Task<(bool Success, string? ErrorMessage)> ToggleActiveAsync(Doctor doctor, string UpdatedByUserId)
        {
            doctor.IsActive = !doctor.IsActive;
            doctor.UpdatedAt = DateTime.Now;
            doctor.UpdatedByUserId = UpdatedByUserId;

            _unitOfWork.Doctors.Update(doctor);
            return await _unitOfWork.SaveAsync()
                    ? (true, null)
                    : (false, "Error_ToggleActive");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteDoctorImageAsync(int doctorId)
        {
            var doctorFromDb = await GetDoctorByIdAsync(doctorId, asNoTracking: false);
            if(doctorFromDb == null)
                return (false, "Error_DoctorNotFound");

            if (!string.IsNullOrEmpty(doctorFromDb.ImageUrl))
            {
                string OldImgPath = Path.Combine(_webHostEnvironment.WebRootPath, @"images/Doctors/", doctorFromDb.ImageUrl);
                UploadImgHelper.DeleteFile(OldImgPath);
                DeleteImage(doctorFromDb);

                bool isDeleted = await _unitOfWork.SaveAsync();
                if (isDeleted)
                    return (true, null);

                return (false, "Error_DeleteImage");
            }
            return (false, "Error_NoImageToDelete");
        }

        public void DeleteImage(Doctor doctor)
        {
            doctor.ImageUrl = null;
            _unitOfWork.Doctors.Update(doctor);
        }

        public async Task<int> DoctorsCountAsync()
        {
            return await _unitOfWork.Doctors.CountAsync();
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync()
        {
            return await _unitOfWork.Doctors.GetAllAsync(
                selector: d => new DoctorDto
                {
                    Id = d.Id,
                    NationalNo = d.NationalNo,
                    Name = d.Name,
                    Specialization = d.Specialization,
                    DateOfBirth = d.DateOfBirth,
                    PhoneNumber = d.PhoneNumber,
                    Gender = d.Gender,
                    DepartmentName = d.Department != null ? d.Department.Name : string.Empty,
                    About = d.About,
                    IsActive = d.IsActive
                });
        }

        public Task<IEnumerable<string>> GetAllSpecializationsAsync()
        {
            return _unitOfWork.Doctors.GetAllSpecializationsAsync();
        }

        public async Task<DoctorDashboardVM> GetDashboardStatsAsync(int doctorId)
        {
            var now = DateTime.Now;
            var startOfWeek = now.AddDays(-(int)now.DayOfWeek);
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            return new DoctorDashboardVM()
            {
                PatientsSeenThisWeek = await _unitOfWork.MedicalRecords.CountAsync(
                   filter: mr => mr.Appointment.DoctorId == doctorId && mr.Appointment.DateTime >= startOfWeek),

                PatientsSeenThisMonth = await _unitOfWork.MedicalRecords.CountAsync(
                   filter: mr => mr.Appointment.DoctorId == doctorId && mr.Appointment.DateTime >= startOfMonth),

                TotalMedicalRecords = await _unitOfWork.MedicalRecords.CountAsync(
                    filter: mr => mr.Appointment.DoctorId == doctorId),
                TotalPrescriptions = await _unitOfWork.Prescriptions.CountAsync(
                    filter: p => p.MedicalRecord.Appointment.DoctorId == doctorId),
                UpcomingAppointments = await _unitOfWork.Appointments.CountAsync(
                    a => a.DoctorId == doctorId && a.DateTime >= DateTime.Now)
            };
        }

        public Task<Doctor> GetDoctorByIdAsync(int doctorId, bool asNoTracking = true)
        {
            return _unitOfWork.Doctors.GetAsync(d => d.Id == doctorId, asNoTracking);
        }

        public async Task<IEnumerable<DoctorCardDto>> GetDoctorsCardInfoAsync(Expression<Func<Doctor, bool>>? filter = null, int? skip = null, int? take = null)
        {
            return await _unitOfWork.Doctors.GetDoctorsCardInfoAsync(filter, skip, take);
        }

        public async Task<IEnumerable<PatientDto>> GetDoctorPatientsAsync(int doctorId)
        {
            return await _unitOfWork.Appointments.GetAllAsync(
                selector: a => new PatientDto
                {
                    Id = a.Patient.Id,
                    Name = a.Patient.Name,
                    NationalNo = a.Patient.NationalNo,
                    DateOfBirth = a.Patient.DateOfBirth,
                    PhoneNumber = a.Patient.PhoneNumber,
                    MedicalHistory = a.Patient.MedicalHistory ?? string.Empty,
                    Gender = a.Patient.Gender
                },
                asNoTracking: true,
                filter:a => a.DoctorId == doctorId,
                distinct:true,
                orderBy: q => q.OrderBy(a => a.Patient.Name)
            );
        }

        public async Task<bool> IsDoctorExistByIdAsync(int doctorId)
        {
            return await _unitOfWork.Doctors.isDoctorExistsByIdAsync(doctorId);
        }

        public async Task<bool> IsDoctorExistsByNationalNoAsync(string nationalNo)
        {
            return await _unitOfWork.People.IsPersonExistsByNationalNoAsync(nationalNo);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateDoctorAsync(Doctor doctor, IFormFile? file)
        {
            
            // Update Doctor
            var doctorFromDb = await GetDoctorByIdAsync(doctor.Id);
            if (doctorFromDb == null)
                return (false, "Error_DoctorNotFound");

            // prevent editing for none admins users
            if (!IsAdmin && doctorFromDb != null)
            {
                var restrictedFields = new Dictionary<string, (string? oldValue, string? newValue)>
                {
                    { "NationalNo", (doctorFromDb.NationalNo, doctorFromDb.NationalNo) },
                    { "LicenseNo", (doctorFromDb.LicenseNumber, doctorFromDb.LicenseNumber) },
                    { "Specialty", (doctorFromDb.Specialization, doctorFromDb.Specialization) },
                    { "DoctorAbout", (doctorFromDb.About, doctorFromDb.About) }
                };

                foreach (var field in restrictedFields)
                {
                    if (field.Value.oldValue != field.Value.newValue)
                    {
                        return (false, $"CannotEdit{field.Key}");
                    }
                }
            }

            // check if national number exists
            if (await IsDoctorExistsByNationalNoAsync(doctor.NationalNo) && doctorFromDb.NationalNo != doctor.NationalNo)
                return (false, "Error_NationalNoExists");


            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string doctorImgPath = "images/Doctors";
            string fullPath = Path.Combine(wwwRootPath, doctorImgPath);

            if (file != null)
            {
                doctor.ImageUrl = await UploadImgHelper.UploadFileAsync(file, fullPath);
            }

            // delete old image
            if (!string.IsNullOrEmpty(doctorFromDb.ImageUrl) && file != null)
            {
                string OldImgPath = Path.Combine(fullPath, doctorFromDb.ImageUrl);
                UploadImgHelper.DeleteFile(OldImgPath);
            }
            _unitOfWork.Doctors.Update(doctor);
            if (await _unitOfWork.SaveAsync())
                return (true, null);
            else
                return (false, "Error_UpdateDoctor");

        }

        public async Task<DoctorDetailsDto?> GetDoctorDetailsByIdAsync(int doctorId, bool ignoreQueryFilters = false)
        {
            var now = DateTime.Now;

            var appointments = _unitOfWork.Appointments.AsQueryable()
                .Where(a => a.DoctorId == doctorId);

            var groupedCounts = await appointments
                .GroupBy(a => 1)
                .Select(g => new
                {
                    Total = g.Count(),
                    Upcoming = g.Count(a => a.DateTime >= now),
                    Completed = g.Count(a => a.Status == (byte)Appointment.eAppointmentStatus.Completed)
                })
                .FirstOrDefaultAsync();

            var userId = await _applicationUserService.GetUserIdByPersonIdAsync(doctorId);

            return await _unitOfWork.Doctors.GetAsync(
                selector: d => new DoctorDetailsDto
                {
                    Id = d.Id,
                    NationalNo = d.NationalNo,
                    LicenseNumber = d.LicenseNumber,
                    Name = d.Name,
                    Specialization = d.Specialization,
                    DateOfBirth = d.DateOfBirth,
                    PhoneNumber = d.PhoneNumber,
                    About = d.About,
                    Address = d.Address ?? string.Empty,
                    Gender = d.Gender,
                    Experience = d.Experience,
                    ImageUrl = d.ImageUrl,
                    Email = d.Email ?? string.Empty,
                    IsActive = d.IsActive,
                    UserId = userId,
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.Department != null ? d.Department.Name : string.Empty,
                    AppointmentsCount = groupedCounts != null ? groupedCounts.Total : 0,
                    UpcomingAppointmentsCount = groupedCounts != null ? groupedCounts.Upcoming : 0,
                    CompletedAppointmentsCount = groupedCounts != null ? groupedCounts.Completed : 0
                }
                ,filter: d => d.Id == doctorId,
                ignoreQueryFilters: ignoreQueryFilters
                );
        }

        public async Task<IEnumerable<DoctorDto?>> GetDoctorsForNurseAsync(Nurse nurse, int? take = null)
        {
            if (nurse == null)
                return Enumerable.Empty<DoctorDto?>();
            return await _unitOfWork.Doctors.GetAllAsync(
                selector: d => new DoctorDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Specialization = d.Specialization,
                    DateOfBirth = d.DateOfBirth,
                    PhoneNumber = d.PhoneNumber,
                    About = d.About,
                    Gender = d.Gender,
                    DepartmentName = d.Department != null ? d.Department.Name : string.Empty,
                },
                filter: d => d.DepartmentId == nurse.DepartmentId,
                asNoTracking: true
            );
        }
    }
}
