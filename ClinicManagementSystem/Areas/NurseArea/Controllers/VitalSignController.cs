using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.NurseArea.Controllers
{
    [Area("NurseArea")]
    [Authorize(Roles = SD.Role_Nurse)]
    public class VitalSignController:Controller
    {
        private readonly IMedicalRecordService _medicalRecordService;
        private readonly IAccountService _accountService;
        private readonly IStringLocalizer<Messages> _localizer;
        public VitalSignController(IMedicalRecordService medicalRecordService,
            IAccountService accountService, IStringLocalizer<Messages> localizer)
        {
            _medicalRecordService = medicalRecordService;
            _accountService = accountService;
            _localizer = localizer;
        }
        public IActionResult Index()
        {
            var area = RouteData.Values["area"]?.ToString() ?? "NurseArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetNurseVitalSigns), "VitalSign",
                new { area = area }) ?? string.Empty,
                Role = SD.Role_Nurse,
                Area = area
            };
            return View("_VitalSignsListPartial",vm);
        }

        public async Task<IActionResult> AddEdit(int? medicalRecordId, int appointmentId)
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            bool isNew = !medicalRecordId.HasValue || medicalRecordId == 0;
            if (isNew)
            {
                // Add new vital sign
                return View("_AddEditVitalSignPartial", new VitalSignDto{ AppointmentId = appointmentId});
            }
            // Edit existing vital sign
            var vitalSign = await _medicalRecordService.GetVitalSignForNurseByIdAsync(medicalRecordId, nurse.Id);

            if (vitalSign == null)
                return NotFound();

            return View("_AddEditVitalSignPartial", vitalSign);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(VitalSignDto vitalSignDto)
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;
            if (!ModelState.IsValid)
                return View(vitalSignDto);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            if (vitalSignDto.MedicalRecordId == 0)
            {
                // Create new vital sign
                var result = await _medicalRecordService.CreateVitalSignByNurseAsync(vitalSignDto, nurse.Id, userId);
                if (result.Success)
                    TempData["success"] = _localizer["Success_AddVitalSign"].Value;
                else
                    TempData["error"] = _localizer[result.ErrorMessage ?? "Error_AddVitalSign"].Value;
            }
            else
            {
                // Update existing vital sign
                var existingVitalSign = await _medicalRecordService.GetVitalSignForNurseByIdAsync(vitalSignDto.MedicalRecordId, nurse.Id);
                if (existingVitalSign == null)
                {
                    TempData["error"] = _localizer["Error_VitalSignNotFound"].Value;
                    return RedirectToAction("AddEdit", new { medicalRecordId = vitalSignDto.MedicalRecordId, appointmentId = vitalSignDto.AppointmentId });
                }

                if(!_medicalRecordService.HasVitalSignChanges(existingVitalSign, vitalSignDto))
                {
                    TempData["error"] = _localizer["Warning_NoChanges"].Value;
                    return RedirectToAction("AddEdit", new { medicalRecordId = vitalSignDto.MedicalRecordId, appointmentId = vitalSignDto.AppointmentId });
                }


                var result = await _medicalRecordService.UpdateVitalSignByNurseAsync(vitalSignDto, nurse.Id, userId);
                if (result.Success)
                    TempData["success"] = _localizer["Success_UpdateVitalSign"].Value;
                else
                    TempData["error"] = _localizer[result.ErrorMessage ?? "Error_UpdateVitalSign"];
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int medcialRecordId) 
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            var vitalSign = await _medicalRecordService.GetVitalSignForNurseByIdAsync(medcialRecordId, nurse.Id);

            return View("_VitalSignDetailsPartial", vitalSign);
        }

        public IActionResult PatientVitalSigns(int patientId)
        {
            var area = RouteData.Values["area"]?.ToString() ?? "NurseArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetPatientVitalSignsForNurse), "VitalSign",
                new { area = area, patientId = patientId }) ?? string.Empty,
                Role = SD.Role_Nurse,
                Area = area
            };
            return View("_VitalSignsListPartial",vm);
        }
        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetNurseVitalSigns()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            var vitalSigns = await _medicalRecordService.GetVitalSignsByNurseIdAsync(nurse.Id);

            return Json(new { data = vitalSigns });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientVitalSignsForNurse(int patientId)
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            var vitalSigns = await _medicalRecordService.GetPatientVitalSignsAsync(nurse.Id, patientId);

            return Json(new { data = vitalSigns });
        }

        #endregion
    }
}
