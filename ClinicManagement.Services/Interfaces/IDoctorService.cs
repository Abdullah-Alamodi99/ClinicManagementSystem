using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<(bool Success, string? ErrorMessage)> UpdateDoctorAsync(Doctor doctor, IFormFile? file);
        Task<(bool Success, string? ErrorMessage)> DeleteDoctorImageAsync(int doctorId);
        void DeleteImage(Doctor doctor);
        Task<Doctor> GetDoctorByIdAsync(int doctorId, bool asNoTracking = true);
        Task<DoctorDetailsDto?> GetDoctorDetailsByIdAsync(int doctorId, bool ignoreQueryFilters = false);
        Task<IEnumerable<DoctorCardDto>> GetDoctorsCardInfoAsync(Expression<Func<Doctor, bool>>? filter = null, int? skip = null, int? take = null);
        Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync();
        Task<IEnumerable<string>> GetAllSpecializationsAsync();
        Task<(bool Success, string? ErrorMessage)> ToggleActiveAsync(Doctor doctor, string UpdatedByUserId);
        Task<int> DoctorsCountAsync();
        Task<bool> IsDoctorExistByIdAsync(int doctorId);
        Task<bool> IsDoctorExistsByNationalNoAsync(string nationalNo);
        Task<DoctorDashboardVM> GetDashboardStatsAsync(int doctorId);
        Task<IEnumerable<PatientDto>> GetDoctorPatientsAsync(int doctorId);
        Task<IEnumerable<DoctorDto?>> GetDoctorsForNurseAsync(Nurse nurse, int? take = null);
        Task<int> CountAsync();
    }
}
