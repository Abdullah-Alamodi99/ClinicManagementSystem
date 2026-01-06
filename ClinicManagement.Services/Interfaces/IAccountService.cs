using ClinicManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public class RegisterRequest
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Role { get; set; }
        public Person Person { get; set; } = null!;
        // doctor-specific
        public string DoctorSpecialty { get; set; }
        public string DoctorLicenseNumber { get; set; }
        public int? Experience { get; set; }
        public string? DoctorAbout { get; set; }
        public int DoctorDepartmentId { get; set; }

        // nurse-specific
        public string NurseLicenseNumber { get; set; }
        public string? NurseSpecialty { get; set; }
        public string? NurseAbout { get; set; }
        public int NurseDepartmentId { get; set; }
        // patient-specific
        public string? MedicalHistory { get; set; }

        public string? CreatedByUserId { get; set; }
    }

    public class RegisterResult
    {
        public bool Succeeded { get; set; }
        public IEnumerable<string> Errors { get; set; } = Enumerable.Empty<string>();
        public string? UserId { get; set; }
        public string? EmailConfirmationToken { get; set; }
    }
    public interface IAccountService
    {
        Task<RegisterResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
        Task<(IActionResult? errorResult, T? entity)> GetCurrentUserAsync<T>() where T : class;
    }
}
