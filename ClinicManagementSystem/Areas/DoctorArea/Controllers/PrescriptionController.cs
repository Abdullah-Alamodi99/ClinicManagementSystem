using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class PrescriptionController : PrescriptionBaseController
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public PrescriptionController(IPrescriptionService prescriptionService,
            IAccountService accountService, IMedicalRecordService medicalRecordService,
            IStringLocalizer<Messages> localizer, IPdfExportService pdfExportService)
            :base(prescriptionService, pdfExportService, localizer, accountService)
        {
            _medicalRecordService = medicalRecordService;
        }
        public IActionResult Index()
        { 
            string areaName = RouteData.Values["area"]?.ToString() ?? "DoctorArea";
            var vm = new DataTableVM
            {
                Role = SD.Role_Doctor,
                ApiUrl = Url.Action(nameof(GetPrescriptions), "Prescription",
                new { area = areaName }) ?? string.Empty,
                Area = areaName
            };

            return View("_PrescriptionsListPartial", vm);
        }
        public async Task<IActionResult> AddEdit(int? id, int medicalRecordId = 0)
        {
            if (!id.HasValue || id == 0)
            {
                // Ensure medical record exists before adding a prescription
                if (!await _medicalRecordService.IsMedicalRecordExistByIdAsync(medicalRecordId))
                {
                    TempData["error"] = _localizer["Error_RecordNotFound"].Value;
                    return RedirectToAction("Index");
                }

                // Add New Prescription
                var prescription = new Prescription()
                {
                    MedicalRecordID = medicalRecordId
                };
                return View(prescription);
            }

            // Update Prescription
            var prescriptionToUpdate = await _prescriptionService.GetPrescriptionByIdAsync(id.Value, includePrperties:"MedicalRecord.Appointment");

            if (prescriptionToUpdate == null) return NotFound();

            var (doctor, error) = await ValidateLoggedInUserAsync<Doctor>(prescriptionToUpdate.MedicalRecord?.Appointment?.DoctorId ?? 0);
            if (error != null) return error;

            return View(prescriptionToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(Prescription prescription)
        {
            if (!ModelState.IsValid) return View(prescription);

            bool isNew = prescription.Id == 0;
            if (!isNew)
            {
                var existingPrescription = await _prescriptionService.GetPrescriptionByIdAsync(prescription.Id);
                if (existingPrescription == null)
                {
                    TempData["error"] = _localizer["Prescription_NotFound"].Value;
                    return View(prescription);
                }
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var (success, err) = isNew
                ? await _prescriptionService.CreatePrescriptionAsync(prescription, userId)
                : await _prescriptionService.UpdatePrescriptionAsync(prescription, userId);

            if (!success)
            {
                TempData["error"] = _localizer[err ?? (isNew ? "Error_AddPrescription" : "Error_UpdatePrescription")].Value;
                return View(prescription);
            }

            TempData["success"] = isNew
                    ? _localizer["Success_AddPrescription"].Value
                    : _localizer["Success_UpdatePrescription"].Value;

            return RedirectToAction("Index");
        }

        public IActionResult PatientPrescriptions(int patientId)
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "DoctorArea";
            var vm = new DataTableVM
            {
                Role = SD.Role_Doctor,
                ApiUrl = Url.Action(nameof(GetPatientPrescriptions), "Prescription",
                new { area = areaName,patientId = patientId }) ?? string.Empty,
                Area = areaName
            };

            return View("_PrescriptionsListPartial", model:vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var prescription = await _prescriptionService.GetPrescriptionCardInfoByIdAsync(id, ignoreQueryFilters: true);
            if (prescription == null) return NotFound();

            var (doctor, error) = await ValidateLoggedInUserAsync<Doctor>(prescription.DoctorId);
            if (error != null) return error;

            return View("_PrescriptionDetailsPartial", prescription);
        }

        public async Task<IActionResult> ExportPdf(int id)
        {
            var prescriptionToExport = await _prescriptionService.GetPrescriptionPdfInfoByIdAsync(id,ignoreQueryFilters:true );

            if (prescriptionToExport == null)
                return NotFound();

            var (doctor, error) = await ValidateLoggedInUserAsync<Doctor>(prescriptionToExport.DoctorId);
            if (error != null) return error;

            if (prescriptionToExport.Status == Prescription.enPrescriptionStatus.Cancelled)
            {
                TempData["error"] = _localizer["Error_ExportCancelledPrescription"].Value;
                return RedirectToAction(nameof(Details), new { id });
            }
            if (prescriptionToExport.IsDeleted)
            {
                TempData["error"] = _localizer["Error_ExportSoftDeletedPrescription"].Value;
                return RedirectToAction(nameof(Details), new { id });
            }

            return await ExportPdf(prescriptionToExport);
        }
        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetPrescriptions()
        {
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;

            var prescriptions = await _prescriptionService.GetDoctorPrescriptionsByIdAsync(doctor!.Id);

            return Json(new { data = prescriptions });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientPrescriptions(int patientId)
        {
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;

            var prescriptions = await _prescriptionService.GetDoctorPatientPrescriptionsAsync(doctor.Id, patientId);

            return Json(new { data = prescriptions });
        }

        [HttpPut]
        public async Task<IActionResult> SoftDelete(int id, string reason)
        {
            return await DeleteAsync(id, reason);
        }

        [HttpPut]
        public async Task<IActionResult> Cancel(int id, string reason)
        {
            return await CancelAsync(id, reason);
        }

        #endregion
    }
}
