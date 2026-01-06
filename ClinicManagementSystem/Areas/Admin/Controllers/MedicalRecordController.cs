using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class MedicalRecordController : Controller
    {
        private readonly IMedicalRecordService _medicalRecordService;
        private readonly IStringLocalizer<Messages> _localizer;
        public MedicalRecordController(IMedicalRecordService medicalRecordService,
            IStringLocalizer<Messages> localizer)
        {
            _medicalRecordService = medicalRecordService;
            _localizer = localizer;
        }
        public IActionResult Index()
        {
            var vm = new DataTableVM
            {
                Role = SD.Role_Admin,
                ApiUrl = Url.Action(nameof(GetAll), ControllerContext.ActionDescriptor.ControllerName,
                new { area = RouteData.Values["area"]?.ToString() ?? "Admin"}) ?? string.Empty,
                Area = RouteData.Values["area"]?.ToString() ?? "Admin"
            };

            return View("_MedicalRecordsPartial", model:vm);
        }

        public IActionResult DoctorMedicalRecords(int doctorId)
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "Admin";
            var vm = new DataTableVM
            {
                Role = SD.Role_Admin,
                ApiUrl = Url.Action(nameof(GetDoctorMedicalRecords), ControllerContext.ActionDescriptor.ControllerName,
                new
                {
                    area = areaName,
                    doctorId = doctorId
                }) ?? string.Empty,
                Area = areaName,
                ShowDoctor = false
            };

            return View("_MedicalRecordsPartial", model: vm);
        }
        public IActionResult PatientMedicalRecords(int patientId)
        {
            var vm = new DataTableVM
            {
                Role = SD.Role_Admin,
                ApiUrl = Url.Action(nameof(GetPatientMedicalRecords), ControllerContext.ActionDescriptor.ControllerName,
                new { area = RouteData.Values["area"]?.ToString() ?? "Admin" ,
                    patientId=patientId }) ?? string.Empty,
                Area = RouteData.Values["area"]?.ToString() ?? "Admin",
                ShowPatient = false
            };

            return View("_MedicalRecordsPartial", model: vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var medicalRecordCard = await _medicalRecordService.GetMedicalRecordCardInfoByIdAsync(id);

            if (medicalRecordCard == null) return NotFound();

            return View("_MedicalRecordDetailsPartial", medicalRecordCard);
        }

        #region API CALLS

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var medicalRecords = await _medicalRecordService.GetAllMedicalRecordsAsync();
            return Json(new { data = medicalRecords });
        }


        [HttpGet]
        public async Task<IActionResult> GetDoctorMedicalRecords(int doctorId)
        {
            var medicalRecords = await _medicalRecordService.GetDoctorMedicalRecordsByDoctorIdAsync(doctorId);
            return Json(new { data = medicalRecords });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientMedicalRecords(int patientId)
        {
            var medicalRecords = await _medicalRecordService.GetPatientMedcialRecordsByIdAsync(patientId);
            return Json(new { data = medicalRecords });
        }
        

        [HttpPut]
        public async Task<IActionResult> SoftDelete(int id, string reason)
        {
            var medicalRecordToDeleted = await _medicalRecordService.GetMedicalRecordByIdAsync(id, asNoTracking:false);
            if (medicalRecordToDeleted == null)
                return Json(new { success = false, message = _localizer["Error_MedicalRecordNotFound"].Value });


            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var result = await _medicalRecordService.SoftDeleteMedicalRecordAsync(medicalRecordToDeleted, userId, reason);

            if(!result.Success)
                return Json(new { success = false, message = _localizer[result.ErrorMessage ?? "Error_DeleteMedicalRecord"].Value });

            return Json(new { success = true, message = _localizer["Success_DeleteMedicalRecord"].Value });

        }

        #endregion
    }
}
