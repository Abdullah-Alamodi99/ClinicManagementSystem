using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ClinicManagementSystem.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    [Authorize(Roles = "Doctor")]
    public class DashboardController : Controller
    {
        private readonly IAppointmentDashboardService _appointmentDashboardService;
        private readonly IDoctorService _doctorService;
        private readonly IAccountService _accountService;

        public DashboardController(IAppointmentDashboardService appointmentDashboardService,
            IDoctorService doctorService, IAccountService accountService)
        {
            _appointmentDashboardService = appointmentDashboardService;
            _doctorService = doctorService; 
            _accountService = accountService;
        }
        public async Task<IActionResult> Index()
        {
            // Get the logged-in user
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;

            if (doctor == null)
                return NotFound();

            var stats = await _doctorService.GetDashboardStatsAsync(doctor.Id);

            return View(stats);
        }

        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetAppointmentsChartData()
        {
            // Get the logged-in user
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;

            var appointmentsChartData = await _appointmentDashboardService.GetAppointmentsChartData(doctorId:doctor.Id);
            return Json(appointmentsChartData);
        }

        #endregion
    }
}
