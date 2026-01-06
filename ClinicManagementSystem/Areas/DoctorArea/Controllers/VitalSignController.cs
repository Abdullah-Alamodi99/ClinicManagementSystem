using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Vml;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class VitalSignController : ValidateLoggedInUserController
    {
        private readonly IMedicalRecordService _medicalRecordService;
        private readonly IStringLocalizer<Messages> _localizer;
        public VitalSignController(IMedicalRecordService medicalRecordService,
            IStringLocalizer<Messages> localizer, IAccountService accountService)
            :base(accountService)
        {
            _medicalRecordService = medicalRecordService;
            _localizer = localizer;
        }

        public async Task<IActionResult> Edit(int medicalRecordId)
        {
            var vitalSign = await _medicalRecordService.GetVitalSignByIdAsync(medicalRecordId);
            if (vitalSign == null)
                return NotFound();

            var (doctor, error) = await ValidateLoggedInUserAsync<Doctor>(vitalSign.DoctorId);
            if (error != null) return error;

            return View("_AddEditVitalSignPartial", vitalSign);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(VitalSignDto vitalSignDto)
        {
            if (!ModelState.IsValid)
                return View(vitalSignDto);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            // Update existing vital sign
            var existingVitalSign = await _medicalRecordService.GetVitalSignByIdAsync(vitalSignDto.MedicalRecordId);
            if (existingVitalSign == null)
            {
                TempData["error"] = _localizer["Error_VitalSignNotFound"].Value;
                return RedirectToAction("Edit", new { medicalRecordId = vitalSignDto.MedicalRecordId});
            }

            if (!_medicalRecordService.HasVitalSignChanges(existingVitalSign, vitalSignDto))
            {
                TempData["error"] = _localizer["Warning_NoChanges"].Value;
                return RedirectToAction("Edit", new { medicalRecordId = vitalSignDto.MedicalRecordId });
            }

            var result = await _medicalRecordService.UpdateVitalSignAsync(vitalSignDto, userId);
            if (result.Success)
                TempData["success"] = _localizer["Success_UpdateVitalSign"].Value;
            else
                TempData["error"] = _localizer[result.ErrorMessage ?? "Error_UpdateVitalSign"].Value;
            return RedirectToAction("Index", "MedicalRecord");
        }

        public async Task<IActionResult> Details(int medcialRecordId)
        {
            var vitalSign = await _medicalRecordService.GetVitalSignByIdAsync(medcialRecordId);

            if (vitalSign == null)
                return NotFound();

            var (_, error) = await ValidateLoggedInUserAsync<Doctor>(vitalSign.DoctorId);
            if (error != null) return error;

            return View("_VitalSignDetailsPartial", vitalSign);
        }
    }
}
