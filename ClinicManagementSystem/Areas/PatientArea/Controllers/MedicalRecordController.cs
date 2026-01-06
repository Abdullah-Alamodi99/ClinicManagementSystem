using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.PatientArea.Controllers
{
    [Area("PatientArea")]
    [Authorize(Roles = SD.Role_Patient)]
    public class MedicalRecordController : ValidateLoggedInUserController
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public MedicalRecordController(IMedicalRecordService medicalRecordService,
            IAccountService accountService):base(accountService)
        {
            _medicalRecordService = medicalRecordService;
        }
        public IActionResult Index()
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "PatientArea";
            var vm = new DataTableVM
            {
                Role = SD.Role_Patient,
                ApiUrl = Url.Action("GetAll", "MedicalRecord", 
                new { area = areaName }) ?? string.Empty,
                Area = areaName,
            };
            return View("_MedicalRecordsPartial", model:vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var medicalRecord = await _medicalRecordService.GetMedicalRecordCardInfoByIdAsync(id);

            if (medicalRecord == null) return NotFound();

            var (_, error) = await ValidateLoggedInUserAsync<Patient>(medicalRecord.PatientId);
            if (error != null)
                return error;

            return View("_MedicalRecordDetailsPartial", medicalRecord);
        }

        #region API CALLS

        public async Task<IActionResult> GetAll()
        {
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null || patient == null)
                return error!;

            var medicalRecords = await _medicalRecordService.GetPatientMedcialRecordsByIdAsync(patient.Id);

            return Json(new { data = medicalRecords });
        }

        #endregion
    }
}
