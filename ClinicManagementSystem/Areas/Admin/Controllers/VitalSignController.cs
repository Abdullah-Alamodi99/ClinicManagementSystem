using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class VitalSignController : Controller
    {
        private readonly IMedicalRecordService _medicalRecordService;
        public VitalSignController(IMedicalRecordService medicalRecordService)
        {
            _medicalRecordService = medicalRecordService;
        }
        public async Task<IActionResult> Details(int medcialRecordId)
        {
            var vitalSign = await _medicalRecordService.GetVitalSignByIdAsync(medcialRecordId);
            return View("_VitalSignDetailsPartial", vitalSign);
        }

        #region API CALLS

        public async Task<IActionResult> GetVitalSignsByNurseId(int nurseId)
        {
            var vitalSigns = await _medicalRecordService.GetVitalSignsByNurseIdAsync(nurseId);
            return Json(new { data = vitalSigns });
        }

        #endregion
    }
}
