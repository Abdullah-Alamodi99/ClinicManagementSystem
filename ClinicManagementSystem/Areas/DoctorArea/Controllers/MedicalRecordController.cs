using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class MedicalRecordController : ValidateLoggedInUserController
    {
        private readonly IMedicalRecordService _medicalRecordService;
        private readonly IAppointmentService _appointmentService;
        private readonly IStringLocalizer<Messages> _localizer;

        public MedicalRecordController(IMedicalRecordService medicalRecordService,
            IAccountService accountService,
            IAppointmentService appointmentService, 
            IStringLocalizer<Messages> localizer):base(accountService)
        {
            _medicalRecordService = medicalRecordService;
            _appointmentService = appointmentService;
            _localizer = localizer;
        }
        public IActionResult Index()
        {
            var vm = new DataTableVM
            {
                Role = SD.Role_Doctor,
                ApiUrl = Url.Action(nameof(GetDoctorMedicalRecordsById), "MedicalRecord",
                new { area = RouteData.Values["area"]?.ToString() ?? "DoctorArea",}) ?? string.Empty,
                Area = RouteData.Values["area"]?.ToString() ?? "DoctorArea",
            };

            return View("_MedicalRecordsPartial", vm);
        }

        public async Task<IActionResult> AddEdit(int? id = null, int? appointmentId = null)
        {

            if (!id.HasValue || id == 0)
            {
                MedicalRecord medicalRecord = new();
                // Ensure appointment exists before adding a medical record
                if (appointmentId.HasValue)
                {
                    if (!await _appointmentService.IsAppointmentExistsAsync(appointmentId.Value))
                    {
                        TempData["error"] = _localizer["Appointment_NotFound"].Value;
                        return RedirectToAction("Index");
                    }

                    // Add New MedicalRecord
                    medicalRecord = new()
                    {
                        AppointmentId = appointmentId.Value,
                        VisitDateTime = DateTime.Now,
                    };
                }

                return View(medicalRecord);
            }

            // Update MedicalRecord
            var medicalRecordToUpdate = await _medicalRecordService.GetMedicalRecordByIdAsync(id.Value, asNoTracking:false, includeProperties:"Appointment");

            if (medicalRecordToUpdate == null) return NotFound();

            var (doctor, error) = await ValidateLoggedInUserAsync<Doctor>(medicalRecordToUpdate.Appointment.DoctorId);
            if (error != null) return error;

            return View(medicalRecordToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(MedicalRecord medicalRecord)
        {
            if (!ModelState.IsValid) return View(medicalRecord);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            if (medicalRecord.Id == 0)
            {
                // Add MedicalRecord
                
                var (success, err) = await _medicalRecordService.CreateMedicalRecordAsync(medicalRecord, userId);

                if (success)
                    TempData["success"] = _localizer["Success_AddRecord"].Value;
                else
                    TempData["error"] = _localizer[err ?? "Error_AddRecord"].Value;
            }
            else
            {
                // Update MedicalRecord
                var (success, err) = await _medicalRecordService.UpdateMedicalRecordAsync(medicalRecord, userId);
                if (success)
                    TempData["success"] = _localizer["Success_UpdateRecord"].Value;
                else
                    TempData["error"] = _localizer[err ?? "Error_UpdateRecord"].Value;
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var medicalRecordCard = await _medicalRecordService.GetMedicalRecordCardInfoByIdAsync(id);

            if (medicalRecordCard == null) return NotFound();

            var (doctor, error) = await ValidateLoggedInUserAsync<Doctor>(medicalRecordCard.DoctorId);
            if (error != null) return error;

            return View("_MedicalRecordDetailsPartial", medicalRecordCard);
        }

        public IActionResult PatientMedicalRecords(int patientId)
        {
            var model = new DataTableVM
            {
                Role = SD.Role_Doctor,
                ApiUrl = Url.Action(nameof(GetPatientMedicalRecords), "MedicalRecord",
                new { area = RouteData.Values["area"]?.ToString() ?? "DoctorArea",
                    patientId = patientId }) ?? string.Empty
            };

            return View("_MedicalRecordsPartial", model);
        }


        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetDoctorMedicalRecordsById()
        {
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;

            var medicalRecords = await _medicalRecordService.GetDoctorMedicalRecordsByDoctorIdAsync(doctor!.Id);

            return Json(new { data = medicalRecords });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientMedicalRecords(int patientId)
        {
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;
            if(doctor == null)
                return NotFound();

            var medicalRecords = await _medicalRecordService.GetMedicalRecordsByDoctorAndPatientAsync(doctor.Id, patientId);
            return Json(new { data = medicalRecords });
        }


        #endregion
    } 
}