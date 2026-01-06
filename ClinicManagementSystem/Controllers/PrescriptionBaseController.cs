using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Security.Claims;

namespace ClinicManagementSystem.Controllers
{
    [Authorize]
    public class PrescriptionBaseController : ValidateLoggedInUserController
    {
        protected readonly IPrescriptionService _prescriptionService;
        protected readonly IPdfExportService _pdfExportService;
        protected readonly IStringLocalizer<Messages> _localizer;
        public PrescriptionBaseController(IPrescriptionService prescriptionService,
            IPdfExportService pdfExportService, IStringLocalizer<Messages> localizer,
            IAccountService accountService):base(accountService)
        {
            _prescriptionService = prescriptionService;
            _pdfExportService = pdfExportService;
            _localizer = localizer;
        }

        protected async Task<IActionResult> GetDetailsAsync(int id)
        {
            var prescription = await _prescriptionService.GetPrescriptionCardInfoByIdAsync(id, ignoreQueryFilters:true);
            if (prescription == null)
            {
                return NotFound();
            }

            return View("_PrescriptionDetailsPartial", model:prescription);
        }

        protected async Task<IActionResult> DeleteAsync(int id, string reason)
        {
            var prescriptionToDelete = await _prescriptionService.GetPrescriptionByIdAsync(id, asNoTracking: false);

            if (prescriptionToDelete == null)
                return Json(new { success = false, message = _localizer["Error_PrescriptionNotFound"].Value });

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var (success, err) = await _prescriptionService.SoftDeletePrescriptionAsync(prescriptionToDelete, userId, reason);
            if (!success)
                return Json(new { success = false, message = _localizer[err ?? "Error_PrescriptionHasDependencies"].Value });

            return Json(new { success = true, message = _localizer["Success_DeletePrescription"].Value });
        }

        protected async Task<IActionResult> CancelAsync(int id, string reason)
        {
            var prescriptionToCancel = await _prescriptionService.GetPrescriptionByIdAsync(id, asNoTracking: false);
            if (prescriptionToCancel == null)
                return Json(new { success = false, message = _localizer["Error_PrescriptionNotFound"].Value });

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var (success, err) = await _prescriptionService.CancelPrescriptionAsync(prescriptionToCancel, userId, reason);
            if (!success)
                return Json(new { success = false, message = _localizer[err ?? "Error_CancelPrescription"].Value });

            return Json(new { success = true, message = _localizer["Success_CancelPrescription"].Value });

        }

        protected async Task<IActionResult> ExportPdf(PrescriptionPdfDto prescriptionToExport)
        {
            if(prescriptionToExport == null)
                return NotFound();

            var document = new PrescriptionPdfDocument(prescriptionToExport);

            return await ExportPdfAsync(document, $"Prescription_{prescriptionToExport.PrescriptionId}.pdf");
        }


        private async Task<FileResult> ExportPdfAsync<TDocument>(TDocument document, string fileName)
            where TDocument : IDocument
        {
            var pdfBytes = await _pdfExportService.ExportPdfAsync(document);
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
