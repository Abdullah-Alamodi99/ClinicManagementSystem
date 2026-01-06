using ClinicManagement.Models;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    public class ValidateNurseDepartmentAccessController : Controller
    {
        protected readonly IAccountService _accountService;
        protected readonly IAppointmentService _appointmentService;
        public ValidateNurseDepartmentAccessController(IAccountService accountService, IAppointmentService appointmentService)
        {
            _accountService = accountService;
            _appointmentService = appointmentService;
        }
        protected async Task<(Nurse? nurse, IActionResult? error)> ValidateNurseDepartmentAccessAsync(int patientId)
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null) return (null, error);
            if (nurse == null) return (null, Forbid());

            var patientDepartments = await _appointmentService.GetPatientDepartmentsAsync(patientId);

            if (patientDepartments == null || patientDepartments.Count == 0)
                return (null, NotFound());

            if (!patientDepartments.Contains(nurse.DepartmentId))
                return (null, Forbid());

            return (nurse, null);
        }
    }
}
