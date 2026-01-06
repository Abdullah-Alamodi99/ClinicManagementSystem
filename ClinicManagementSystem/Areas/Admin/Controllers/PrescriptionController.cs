using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using QuestPDF.Infrastructure;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class PrescriptionController : PrescriptionBaseController
    {
        
        public PrescriptionController(IPrescriptionService prescriptionService,
            IStringLocalizer<Messages> localizer, 
            IPdfExportService pdfExportService,
            IAccountService accountService)
            :base(prescriptionService, pdfExportService, localizer, accountService)
        {

        }
        public IActionResult Index()
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "Admin";
            var vm = new DataTableVM
            {
                Role = SD.Role_Doctor,
                ApiUrl = Url.Action(nameof(GetAll), ControllerContext.ActionDescriptor.ControllerName,
                new { area = areaName }) ?? string.Empty,
                Area = areaName,
            };
            return View("_PrescriptionsListPartial", model:vm);
        }

        public IActionResult PatientPrescriptions(int patientId)
        {
            var vm = new DataTableVM
            {
                Role = SD.Role_Admin,
                ApiUrl = Url.Action(nameof(GetPatientPrescriptions), ControllerContext.ActionDescriptor.ControllerName,
                new
                {
                    area = RouteData.Values["area"]?.ToString() ?? "Admin",
                    patientId = patientId
                }) ?? string.Empty
            };

            return View("_PrescriptionsListPartial", model: vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            return await GetDetailsAsync(id);
        }

        public async Task<IActionResult> ExportPdf(int id)
        {
            var prescriptionToExport = await _prescriptionService.GetPrescriptionPdfInfoByIdAsync(id, ignoreQueryFilters:true);

            if (prescriptionToExport == null)
                return NotFound();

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

        public async Task<IActionResult> GetAll()
        {
            var medicalRecords = await _prescriptionService.GetAllPrescriptionsAsync();
            return Json(new { data = medicalRecords });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientPrescriptions(int patientId)
        {
            var medicalRecords = await _prescriptionService.GetPatientPrescriptionsByPatientIdAsync(patientId);
            return Json(new { data = medicalRecords });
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
