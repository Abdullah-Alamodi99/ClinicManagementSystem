using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Areas.NurseArea.Controllers
{
    [Area("NurseArea")]
    [Authorize(Roles = SD.Role_Nurse)]
    public class NurseController : NurseHistoryBaseController
    {
        private readonly IAccountService _accountService;

        public NurseController(IAccountService accountService,
            INurseService nurseService,
            IStringLocalizer<Messages> localizer) : base(nurseService, localizer)
        {
            _accountService = accountService;
        }

        public async Task<IActionResult> Edit()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            return View("_EditNurse", nurse);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Nurse nurse, IFormFile? file)
        {
            return await EditNurseAsync(nurse, file);
        }

        public async Task<IActionResult> Details()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            return await NurseDetailsAsync(nurse.Id);
        }

        public async Task<IActionResult> Profile()
        {
            return await Details();
        }

        public async Task<IActionResult> DeleteImage()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null)
                return error;
            if (nurse == null) return NotFound();

            return await DeleteNurseImageAsync(nurse.Id);
        }

    }
}
