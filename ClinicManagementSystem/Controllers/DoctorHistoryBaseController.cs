using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Controllers
{
    [Authorize]
    public class DoctorHistoryBaseController : Controller
    {
        protected readonly IDoctorService _doctorService;
        protected readonly IStringLocalizer<Messages> _localizer;
        public DoctorHistoryBaseController(IDoctorService doctorService,
            IStringLocalizer<Messages> localizer)
        {
            _doctorService = doctorService;
            _localizer = localizer;
        }

        protected async Task<IActionResult> EditDoctorAsync(Doctor doctor, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                return View("_EditDoctor", doctor);
            }
            var (updated, err) = await _doctorService.UpdateDoctorAsync(doctor, file);
            if (!updated)
            {
                TempData["error"] = _localizer[err ?? "Error_UpdateDoctor"].Value;
                return View("_EditDoctor", doctor);
            }

            TempData["success"] = _localizer["Success_UpdateDoctor"].Value;


            string area = RoleHelpers.GetAreaByRole(RoleHelpers.GetCurrentUserRole(User));

            if (string.Equals(area, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Details", "Doctor", new { area = area, id = doctor.Id });
            }

            return RedirectToAction("Details", "Doctor", new { area = area });
        }

        protected async Task<IActionResult> DeleteDoctorImageAsync(int doctorId)
        {
            var (deleted, err) = await _doctorService.DeleteDoctorImageAsync(doctorId);
            if (!deleted)
            {
                TempData["error"] = _localizer[err ?? "Error_DeleteImg"].Value;
            }
            else
            {
                TempData["success"] = _localizer["Success_DeleteImg"].Value;
            }
            var role = User.IsInRole(SD.Role_Admin) ? SD.Role_Admin
                : User.IsInRole(SD.Role_Doctor) ? SD.Role_Doctor
                : SD.Role_Patient;
            var areaName = RoleHelpers.GetAreaByRole(role);

            return RedirectToAction("Edit", "Doctor", new { area = areaName, id = doctorId });
        }

        protected async Task<IActionResult> DoctorDetailsAsync(int id)
        {
            var doctor = await _doctorService.GetDoctorDetailsByIdAsync(id);
            if (doctor == null)
                return NotFound();
            return View("Details",doctor);
        }
    }
}
