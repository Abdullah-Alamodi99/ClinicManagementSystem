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
    public interface IPatientService
    {
        Task<Patient> GetPatientByIdAsync(int patientId, bool asNoTracking = true);
        Task<PatientDetailsDto?> GetPatientDetailsByIdAsync(int patientId, int? doctorId = null, bool ignoreQueryFilters = false);
        Task<IEnumerable<PatientDto>> GetAllPatientsAsync();
        void DeleteImage(Patient patient);
        Task<bool> IsPatientExistsAsync(string nationalNo);
        Task<bool> IsPatientExistsAsync(int patientId);
        Task<(bool Success, string? ErrorMessage)> UpdatePatientAsync(Patient patient, IFormFile? file);
        Task<(bool Success, string? ErrorMessage)> UpdateMedicalHistoryAsync(Patient patient, string medicalHistory, string UpdatedByUserId);
        Task<(bool Success, string? ErrorMessage)> DeletePatientImageAsync(int patientId);
        Task<PatientDashboardVM> GetPatientDashboardAsync(int patientId, string patientName);
        Task<(bool Success, string? ErrorMessage)> ToggleActiveAsync(Patient patient, string UpdatedByUserId);
        Task<int> CountAsync();
    }
}
