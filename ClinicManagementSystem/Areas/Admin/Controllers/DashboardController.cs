using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class DashboardController : Controller
    {
        private readonly IAppointmentDashboardService _appointmentDashboardService;
        public DashboardController(IAppointmentDashboardService appointmentDashboardService)
        {
            _appointmentDashboardService = appointmentDashboardService;
        }
        public async Task<IActionResult> Index()
        {
            var statisticsVM = await _appointmentDashboardService.GetDashboardStatsAsync();
            return View(statisticsVM);
        }

        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetAppointmentsChartData()
        {
            var appointmentsChartData = await _appointmentDashboardService.GetAppointmentsChartData();
            return Json(appointmentsChartData);
        }

        #endregion
    }
}
