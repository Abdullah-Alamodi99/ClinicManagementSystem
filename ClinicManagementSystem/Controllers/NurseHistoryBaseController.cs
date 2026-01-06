using ClinicManagement.Models;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Vml;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Controllers
{
    [Authorize]
    public class NurseHistoryBaseController : Controller
    {
        protected readonly INurseService _nurseService;
        protected readonly IStringLocalizer<Messages> _localizer;

        public NurseHistoryBaseController(INurseService nurseService,
            IStringLocalizer<Messages> localizer)
        {
            _nurseService = nurseService;
            _localizer = localizer;
        }
        protected async Task<IActionResult> EditNurseAsync(Nurse nurse, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                return View("_EditNurse", nurse);
            }
            var (updated, err) = await _nurseService.UpdateNurseAsync(nurse, file);
            if (!updated)
            {
                TempData["error"] = _localizer[err ?? "Error_UpdateNurse"].Value;
                return View("_EditNurse", nurse);
            }

            TempData["success"] = _localizer["Success_UpdateNurse"].Value;

            string area = RoleHelpers.GetAreaByRole(RoleHelpers.GetCurrentUserRole(User));

            if (string.Equals(area, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Details", "Nurse", new { area = area, id = nurse.Id });
            }

            return RedirectToAction("Details", "Nurse", new { area = area });
        }

        protected async Task<IActionResult> DeleteNurseImageAsync(int nurseId)
        {
            var (deleted, err) = await _nurseService.DeleteNurseImageAsync(nurseId);
            if (!deleted)
            {
                TempData["error"] = _localizer[err ?? "Error_DeleteImg"].Value;
            }
            else
            {
                TempData["success"] = _localizer["Success_DeleteImg"].Value;
            }

            string area = RoleHelpers.GetAreaByRole(RoleHelpers.GetCurrentUserRole(User));

            if (string.Equals(area, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Details", "Nurse", new { area = area, id = nurseId });
            }

            return RedirectToAction("Profile", "Nurse", new { area = area });
        }

        protected async Task<IActionResult> NurseDetailsAsync(int id)
        {
            var nurse = await _nurseService.GetCardByIdAsync(id);
            if (nurse == null)
                return NotFound();
            return View("Details", nurse);
        }
    }
}
