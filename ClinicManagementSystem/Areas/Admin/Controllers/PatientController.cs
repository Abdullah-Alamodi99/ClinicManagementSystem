using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Security.Claims;
using ClinicManagement.Utility.StaticData;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class PatientController : PatientHistoryBaseController
    {
        public PatientController(IPatientService patientService,
            IStringLocalizer<Messages> localizer):base(patientService, localizer)
        {
            
        }
        public IActionResult Index()
        {
            string area = RouteData.Values["area"]?.ToString() ?? "Admin";
            var vm = new DataTableVM()
            {
                Role = SD.Role_Admin,
                ApiUrl = Url.Action(nameof(GetAll), "Patient",
                new { area = area }) ?? string.Empty,
                Area = area
            };
            return View("_PatientsListPartial", model:vm);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var patient =  await _patientService.GetPatientByIdAsync(id.Value, asNoTracking:false);
            if (patient == null) return NotFound();

            return View("_EditPatient", patient);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Patient patient, IFormFile? file)
        {
            return await EditPatientAsync(patient, file);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id == 0) return NotFound();

            return await PatientDetailsAsync(id.Value);
        }

        public async Task<IActionResult> DeleteImage(int patientId)
        {
            return await DeletePatientImageAsync(patientId);
        }

        #region API CALLS

        public async Task<IActionResult> GetAll()
        {
            var patients = await _patientService.GetAllPatientsAsync();

            return Json(new { data = patients });
        }
        [HttpPut]
        public async Task<IActionResult> ToggleActive(int? id)
        {
            if (!id.HasValue || id == 0)
                return Json(new { success = false, _localizer["Unknown_Doctor"].Value });

            var doctor = await _patientService.GetPatientByIdAsync(id.Value, asNoTracking: false);

            if (doctor == null)
                return Json(new { success = false, message = _localizer["Doctor_NotFound"].Value });


            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var (success, err) = await _patientService.ToggleActiveAsync(doctor, userId);

            if (!success)
                return Json(new { success = false, message = _localizer[err ?? "Error_ToggleActive"].Value });


            var messageKey = doctor.IsActive ? "Success_Activate" : "Success_Deactivate";

            return Json(new { success = true, message = _localizer[messageKey].Value });
        }

        #endregion
    }
}
