using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.NurseArea.Controllers
{
    [Area("NurseArea")]
    [Authorize(Roles = SD.Role_Nurse)]
    public class PatientController : ValidateNurseDepartmentAccessController
    {
        private readonly IPatientService _patientService;

        public PatientController(IAccountService accountService,
            IPatientService patientService,
            IAppointmentService appointmentService):base(accountService, appointmentService)
        {
            _patientService = patientService;
        }
        public IActionResult Index()
        {
            var area = RouteData.Values["area"]?.ToString() ?? "NurseArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetPatients), "Patient",
                new { area = area }) ?? string.Empty,
                Role = SD.Role_Nurse,
                Area = area
            };
            return View("_PatientsListPartial", vm);
        }
        public async Task<IActionResult> Details(int id)
        {
            var(nurse, error) = await ValidateNurseDepartmentAccessAsync(id);
            if (error != null)
                return error!;

            var patientDetails = await _patientService.GetPatientDetailsByIdAsync(id);
            if(patientDetails == null)
                return NotFound();

            return View(patientDetails);
        }

        #region API CALLS

        public async Task<IActionResult> GetPatients()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            var doctors = await _appointmentService.GetPatientsForNurseAsync(nurse);

            return Json(new { data = doctors });
        }

        

        #endregion
    }
}
