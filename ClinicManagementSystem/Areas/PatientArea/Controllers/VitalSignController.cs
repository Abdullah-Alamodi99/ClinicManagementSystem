using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.PatientArea.Controllers
{
    [Area("PatientArea")]
    [Authorize(Roles = SD.Role_Patient)]
    public class VitalSignController : ValidateLoggedInUserController
    {
        private readonly IMedicalRecordService _medicalRecordService;
        public VitalSignController(IMedicalRecordService medicalRecordService,
            IAccountService accountService):base(accountService)
        {
            _medicalRecordService = medicalRecordService;
        }
        public async Task<IActionResult> Details(int medcialRecordId)
        {

            var vitalSign = await _medicalRecordService.GetVitalSignByIdAsync(medcialRecordId);
            if (vitalSign == null)
                return NotFound();

            var (_, error) = await ValidateLoggedInUserAsync<Patient>(vitalSign.PatientId);
            if (error != null)
                return error;

            return View("_VitalSignDetailsPartial", vitalSign);
        }
    }
}
