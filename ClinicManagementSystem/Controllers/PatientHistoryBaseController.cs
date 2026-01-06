using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Controllers
{
    [Authorize]
    public abstract class PatientHistoryBaseController : Controller
    {
        protected readonly IPatientService _patientService;
        protected readonly IStringLocalizer<Messages> _localizer;
        public PatientHistoryBaseController(IPatientService patientService,
            IStringLocalizer<Messages> localizer)
        {
            _patientService = patientService;
            _localizer = localizer;
        }

        [HttpPost]
        protected async Task<IActionResult> EditPatientAsync(Patient patient, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                return View("_EditPatient", patient);
            }

            var (updated, err) = await _patientService.UpdatePatientAsync(patient, file);
            if (!updated)
            {
                TempData["error"] = _localizer[err ?? "Error_UpdatePatient"].Value;
                return View("_EditPatient", patient);
            }

            TempData["success"] = _localizer["Success_UpdatePatient"].Value;

            var role = User.IsInRole(SD.Role_Admin) ? SD.Role_Admin
                : User.IsInRole(SD.Role_Doctor) ? SD.Role_Doctor
                : SD.Role_Patient;

            var areaName = RoleHelpers.GetAreaByRole(role);

            if (string.Equals(areaName, "Admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index","Patient", new {area = areaName });

            return RedirectToAction("Profile","Patient", new { area = areaName });


        }

        [HttpPut]
        protected async Task<IActionResult> DeletePatientImageAsync(int patientId)
        {
            var (deleted, err) = await _patientService.DeletePatientImageAsync(patientId);
            if (!deleted)
            {
                TempData["error"] = _localizer[err ?? "Error_DeleteImg"].Value;
            }
            else
            {
                TempData["success"] = _localizer["Success_DeleteImg"].Value;
            }

            var role = User.IsInRole(SD.Role_Admin) ? SD.Role_Admin
                : User.IsInRole(SD.Role_Doctor) ? SD.Role_Doctor
                : SD.Role_Patient;

            var areaName = RoleHelpers.GetAreaByRole(role);

            return RedirectToAction("Edit", "Patient" ,new {area = areaName, id = patientId });
        }

        protected async Task<IActionResult> PatientDetailsAsync(int patientId, int? doctorId = null)
        {
            var patientDetails = await _patientService.GetPatientDetailsByIdAsync(patientId, doctorId);
            if (patientDetails == null) return NotFound();
            return View("Details", patientDetails);
        }
    }
}
