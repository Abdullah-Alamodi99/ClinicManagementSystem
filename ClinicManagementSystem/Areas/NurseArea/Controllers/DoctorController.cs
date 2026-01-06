using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.NurseArea.Controllers
{
    [Area("NurseArea")]
    [Authorize(Roles = SD.Role_Nurse)]
    public class DoctorController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IDoctorService _doctorService;
        public DoctorController(IAccountService accountService,
            IDoctorService doctorService)
        {
            _accountService = accountService;
            _doctorService = doctorService;
        }
        public IActionResult Index()
        {
            var area = RouteData.Values["area"]?.ToString() ?? "NurseArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetDoctors), "Doctor",
                new { area = area }) ?? string.Empty,
                Role = SD.Role_Nurse,
                Area = area
            };
            return View("_DoctorsPartial",vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var doctorDetails = await _doctorService.GetDoctorDetailsByIdAsync(id);
            if (doctorDetails == null)
                return NotFound();
            return View(doctorDetails);
        }

        #region API CALLS

        public async Task<IActionResult> GetDoctors()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            var doctors = await _doctorService.GetDoctorsForNurseAsync(nurse);

            return Json(new { data = doctors }); 
        }

        #endregion
    }
}
