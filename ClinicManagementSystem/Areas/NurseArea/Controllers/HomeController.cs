using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Areas.NurseArea.Controllers
{
    [Area("NurseArea")]
    [Authorize(Roles = SD.Role_Nurse)]
    public class HomeController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly INurseService _nurseService;
        public HomeController(IAccountService accountService,
            INurseService nurseService)
        {
            _accountService = accountService;
            _nurseService = nurseService;
        }
        public async Task<IActionResult> Index()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if(error != null || nurse == null)
                return error!;

            var vm = await _nurseService.GetNurseDashboardDataAsync(nurse.Id, take:3);

            return View(vm);
        }
    }
}
