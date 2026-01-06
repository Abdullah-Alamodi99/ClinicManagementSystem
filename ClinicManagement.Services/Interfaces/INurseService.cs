using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    
    public interface INurseService
    {
        Task<IEnumerable<NurseDto>> GetAllAsync();
        Task<Nurse> GetByIdAsync(int id, bool asNoTracking = true, string? includeProperties = null);
        Task<NurseCardDto> GetCardByIdAsync(int id);
        Task<(bool Success, string? ErrorMEssage)> UpdateNurseAsync(Nurse nurse, IFormFile? file);
        Task<bool> IsNurseExistsByNationalNoAsync(string nationalNo);
        Task<(bool Success, string? ErrorMessage)> ToggleActiveAsync(Nurse nurse, string UpdatedByUserId);
        Task<(bool Success, string? ErrorMessage)> DeleteNurseImageAsync(int nurseId);
        Task<IEnumerable<NurseActivityDto>> GetNurseActivitiesAsync(int nurseId, bool today = false);
        Task<NurseDashboardVM?> GetNurseDashboardDataAsync(int departmentId, int? take = null);
        Task<IEnumerable<PatientDto?>> GetPatientsAsync(Nurse nurse, int? take = null);
        Task<IEnumerable<DoctorDto?>> GetDoctorsAsync(Nurse nurse, int? take = null);
        Task<IEnumerable<AppointmentDto?>> GetAppointmentsAsync(Nurse nurse, int? take = null);
        Task<int> CountAsync();
    }
}
