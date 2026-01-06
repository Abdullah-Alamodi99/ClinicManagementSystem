using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ClinicManagementSystem.Areas.PatientArea.Controllers
{
    [Area("PatientArea")]
    [Authorize(Roles = SD.Role_Patient)]
    public class PrescriptionController : PrescriptionBaseController
    {
        public PrescriptionController(IPrescriptionService prescriptionService,
            IAccountService accountService, IPdfExportService pdfExportService,
            IStringLocalizer<Messages> localizer)
            :base(prescriptionService, pdfExportService, localizer, accountService)
        {
        }
        public IActionResult Index()
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "PatientArea";
            var vm = new DataTableVM
            {
                Role = SD.Role_Patient,
                ApiUrl = Url.Action(nameof(GetAll), "Prescription",
                new { area = areaName }) ?? string.Empty,
                Area = areaName
            };

            return View("_PrescriptionsListPartial", model:vm);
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

            var (_, error) = await ValidateLoggedInUserAsync<Patient>(prescriptionToExport.PatientId);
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
        public async Task<IActionResult> GetAll()
        {
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null || patient == null)
                return error!;

            var prescriptions = await _prescriptionService.GetPatientPrescriptionsByPatientIdAsync(patient.Id);

            return Json(new { data = prescriptions });
        }
        #endregion
    }
}
