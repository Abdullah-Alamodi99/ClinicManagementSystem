using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class NurseController : NurseHistoryBaseController
    {
        public NurseController(INurseService nurseService,IStringLocalizer<Messages> localizer)
            :base(nurseService, localizer) 
        {

        }
        public IActionResult Index()
        {
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetAll),
                ControllerContext.ActionDescriptor.ControllerName,
                new {area = RouteData.Values["area"]?.ToString() ?? "Admin" }) ?? string.Empty
            };
            return View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var nurse = await _nurseService.GetByIdAsync(id, asNoTracking: false);
            if (nurse == null) return NotFound();

            return View("_EditNurse", nurse);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Nurse nurse, IFormFile? file)
        {

            return await EditNurseAsync(nurse, file);
        }
        public async Task<IActionResult> Details(int id)
        {
            return await NurseDetailsAsync(id);
        }

        public async Task<IActionResult> DeleteImage(int nurseId)
        {
            return await DeleteNurseImageAsync(nurseId);
        }

        public IActionResult NurseActivities(int nurseId, bool today = true)
        {
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetNurseActivities),
                ControllerContext.ActionDescriptor.ControllerName,
                new { area = RouteData.Values["area"]?.ToString() ?? "Admin",
                    nurseId = nurseId, today = today }) ?? string.Empty,

                AreTodayActivities = today
            };
            return View(vm);
        }

        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var nurses = await _nurseService.GetAllAsync();
            return Json(new {data =  nurses});
        }

        [HttpGet]
        public async Task<IActionResult> GetNurseActivities(int nurseId, bool today = true)
        {
            var nurseActivities = await _nurseService.GetNurseActivitiesAsync(nurseId, today);
            return Json(new { data = nurseActivities });
        }

        [HttpPut]
        public async Task<IActionResult> ToggleActive(int? id)
        {
            if (!id.HasValue || id == 0)
                return Json(new { success = false, _localizer["Unknown_Doctor"].Value });

            var nurse = await _nurseService.GetByIdAsync(id.Value, asNoTracking: false);

            if (nurse == null)
                return Json(new { success = false, message = _localizer["Nurse_NotFound"].Value });


            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var (success, err) = await _nurseService.ToggleActiveAsync(nurse, userId);

            if (!success)
                return Json(new { success = false, message = _localizer[err ?? "Error_ToggleActive"].Value });


            var messageKey = nurse.IsActive ? "Success_Activate" : "Success_Deactivate";

            return Json(new { success = true, message = _localizer[messageKey].Value });
        }

        #endregion
    }
}
