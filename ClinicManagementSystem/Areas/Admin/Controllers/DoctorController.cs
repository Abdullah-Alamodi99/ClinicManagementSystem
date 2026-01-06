using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using System.Security.Claims;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class DoctorController : DoctorHistoryBaseController
    {
        public DoctorController(
            IDoctorService doctorService, IStringLocalizer<Messages> localizer)
            :base(doctorService, localizer)
        {
        }
        public IActionResult Index()
        {
            var area = RouteData.Values["area"]?.ToString() ?? "Admin";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetAll), "Doctor",
                new { area = area }) ?? string.Empty,
                Role = SD.Role_Admin,
                Area = area,
            };
            return View("_DoctorsPartial", vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id, asNoTracking:false);
            if (doctor == null) return NotFound();

            return View("_EditDoctor", doctor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Doctor doctor, IFormFile? file)
        {
            
            return await EditDoctorAsync(doctor, file);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(!id.HasValue || id == 0) return NotFound();
            return await DoctorDetailsAsync(id.Value);
        }

        public async Task <IActionResult> DeleteImage(int doctorId)
        {
            return await DeleteDoctorImageAsync(doctorId);
        }

        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            return Json(new { data = doctors });
        }

        [HttpPut]
        public async Task<IActionResult> ToggleActive(int? id)
        {
            if(!id.HasValue || id == 0) 
                return Json(new { success = false, _localizer["Unknown_Doctor"].Value });

            var doctor = await _doctorService.GetDoctorByIdAsync(id.Value, asNoTracking: false);

            if(doctor == null)
                return Json(new { success = false, message = _localizer["Doctor_NotFound"].Value });


            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var (success, err) = await _doctorService.ToggleActiveAsync(doctor, userId);

            if(!success)
                return Json(new { success = false, message = _localizer[err ?? "Error_ToggleActive"].Value });


            var messageKey = doctor.IsActive ? "Success_Activate" : "Success_Deactivate";

            return Json(new { success = true, message = _localizer[messageKey].Value });
        }
        
        #endregion
    }
}
