using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Areas.PatientArea.Controllers
{
    [Area("PatientArea")]
    [Authorize(Roles = SD.Role_Patient)]
    public class PatientController:PatientHistoryBaseController
    {
        private readonly IAccountService _accountService;
        public PatientController(IPatientService patientService,
            IAccountService accountService, IWebHostEnvironment webHostEnvironment,
            IStringLocalizer<Messages> localizer)
            : base(patientService, localizer)
        {

            _accountService = accountService;
        }
        public async Task<IActionResult> Edit()
        {
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null)
                return error;

            if (patient == null) return NotFound();

            return View("_EditPatient",patient);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Patient patient, IFormFile? file) 
        {
            return await EditPatientAsync(patient, file);
        }

        public async Task<IActionResult> Details()
        {
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null)
                return error;

            return await PatientDetailsAsync(patient!.Id);
        }

        public async Task<IActionResult> Profile()
        {
            return await Details();
        }

        public async Task<IActionResult> DeleteImage()
        {
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null)
                return error;

            if (patient == null) return NotFound();

            return await DeletePatientImageAsync(patient.Id);
        }

    }
}
