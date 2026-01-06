using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class DoctorController:DoctorHistoryBaseController
    {
        private readonly IAccountService _accountService;
        public DoctorController(IAccountService accountService, IDoctorService doctorService,
            IStringLocalizer<Messages> localizer): base(doctorService, localizer)
        {

            _accountService = accountService;
        }
        public async Task<IActionResult> Edit()
        {
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;
            if (doctor == null) return NotFound();

            return View("_EditDoctor", doctor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Doctor doctor, IFormFile? file)
        {
            return await EditDoctorAsync(doctor, file);
        }

        public async Task<IActionResult> Details()
        {
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();

            if (error != null) return error;
            if (doctor == null) return NotFound();

            return await DoctorDetailsAsync(doctor.Id);
        }

        public async Task<IActionResult> DeleteImage()
        {
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;
            if (doctor == null) return NotFound();

            return await DeleteDoctorImageAsync(doctor.Id);
        }
    }
}
