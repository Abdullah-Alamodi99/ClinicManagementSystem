using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class PatientController : PatientHistoryBaseController
    {
        private readonly IAccountService _accountService;
        private readonly IDoctorService _doctorService;
        public PatientController(IAccountService accountService,
            IPatientService patientService,
            IDoctorService doctorService,
            IStringLocalizer<Messages> localizer) : base(patientService, localizer)
        {
            _accountService = accountService;
            _doctorService = doctorService;
        }
        public IActionResult Index()
        {
            string area = RouteData.Values["area"]?.ToString() ?? "DoctorArea";
            var vm = new DataTableVM()
            {
                Role = SD.Role_Doctor,
                ApiUrl = Url.Action(nameof(GetAll), "Patient",
                new { area = area }) ?? string.Empty,
                Area = area
            };
            return View("_PatientsListPartial", model:vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            // get logged doctor
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;

            return await PatientDetailsAsync(id, doctor!.Id);
        }

        

        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // get logged doctor
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;

            var patients = await _doctorService.GetDoctorPatientsAsync(doctor!.Id);

            return Json(new {data = patients});

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateMedicalHistory(int patientId, string medicalHistory)
        {
            var patient = await _patientService.GetPatientByIdAsync(patientId, asNoTracking: false);
            if (patient == null)
                return Json(new { success = false, message = _localizer["Error_PatientNotFound"].Value });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _patientService.UpdateMedicalHistoryAsync(patient, medicalHistory,userId);

            if (!result.Success)
                return Json(new { success = false, message = _localizer[result.ErrorMessage ?? "Error_UpdateMedicalHistory"].Value });

            return Json(new
            {
                success = true,
                message = _localizer["Success_UpdateMedicalHistory"].Value,
                medicalHistory = medicalHistory
            });
        }

        #endregion
    }
}
