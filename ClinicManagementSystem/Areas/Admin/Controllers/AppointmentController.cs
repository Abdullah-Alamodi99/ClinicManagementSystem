using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AppointmentController : AppointmentBaseController
    {
        private readonly IPatientService _patientService;
        public AppointmentController(IPatientService patientService, IAppointmentService appointmentService, IDoctorService doctorService, 
            IStringLocalizer<Messages> localizer, IAccountService accountService)
            : base(appointmentService, doctorService, localizer, accountService)
        {
            _patientService = patientService;
        }

        public IActionResult Index()
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "Admin";
            var vm = new DataTableVM()
            {
                Role = SD.Role_Admin,
                ApiUrl = Url.Action(nameof(GetAll), "Appointment",
                new { area = areaName }) ?? string.Empty,
                Area = areaName,
                AutoLoad = true
            };
            return View("_AppointmentsListPartial",model:vm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue || id == 0)
                return NotFound();
            var appointment = await _appointmentService.GetAppointmentDetailsByIdAsync(id.Value, ignoreQueryFilters: true);

            if (appointment == null)
                return NotFound();

            return View("_AppointmentCard", appointment);
        }

        public async Task<IActionResult> Book(int patientId)
        {
            var vm = await PopulateDoctorsAsync(new RescheduleAppointmentVM());

            vm.Appointment.PatientId = patientId;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(RescheduleAppointmentVM rescheduleAppointmentVM)
        {
            return await BookAppointment(rescheduleAppointmentVM);
        }

        public async Task<IActionResult> Reschedule(int? id)
        {
            if (!id.HasValue || id == 0)
                return NotFound();

            var appointmentToReschedule = await _appointmentService.GetAppointmentByIdAsync(id.Value, includeProperties: "Doctor");

            if(appointmentToReschedule == null)
                return NotFound();

            return await RescheduleAppointment(appointmentToReschedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reschedule(RescheduleAppointmentVM rescheduleAppointmentVM)
        {
            return await RescheduleAppointment(rescheduleAppointmentVM);
        }

        public async Task<IActionResult> ChangeDoctor(int appointmentId)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(appointmentId);
            if (appointment == null)
                return NotFound();

            var vm = await PopulateDoctorsAsync(new RescheduleAppointmentVM());

            vm.Appointment = appointment;

            return View("Book",vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeDoctor(RescheduleAppointmentVM rescheduleAppointmentVM)
        {
            return await RescheduleAppointment(rescheduleAppointmentVM);
        }

        public async Task<IActionResult> PatientAppointments(int patientId)
        {
            var patient = await _patientService.GetPatientByIdAsync(patientId);

            if (patient == null)
                return NotFound();

            string area = RouteData.Values["area"]?.ToString() ?? "Admin";
            var vm = new DataTableVM()
            {
                ApiUrl = Url.Action(nameof(GetPatientAppointments), "Appointment", new { patientId = patientId }) ?? string.Empty,
                Role = SD.Role_Admin,
                Area = area,
                PatientName = patient.Name ?? string.Empty,
                ShowPatient =  false
            };
            return View("_AppointmentsListPartial", model: vm);
        }

        public async Task<IActionResult> DoctorAppointments(int doctorId)
        {
            string area = RouteData.Values["area"]?.ToString() ?? "Admin";
            var doctor = await _doctorService.GetDoctorByIdAsync(doctorId);
            var vm = new DataTableVM()
            {
                ApiUrl = Url.Action(nameof(GetDoctorAppointments), "Appointment",
                new { area = area, doctorId = doctorId }) ?? string.Empty,
                Role = SD.Role_Admin,
                Area = area,
                DoctorName = string.IsNullOrEmpty(doctor?.Name) ? string.Empty : doctor.Name,
                ShowDoctor = false
            };
            return View("_AppointmentsListPartial", model:vm);
        }

        public IActionResult ListToday()
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "Admin";
            var vm = new DataTableVM()
            {
                Role = SD.Role_Admin,
                ApiUrl = Url.Action(nameof(GetTodayAppointments), "Appointment",
                new { area = areaName }) ?? string.Empty,
                Area = areaName
            };
            
            return View("_AppointmentsListPartial", vm);
        }

        #region API CALLS 

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            return Json(new { data = appointments });
        }
        [HttpGet]
        public async Task<IActionResult> GetTodayAppointments()
        {
            var appointments = await _appointmentService.GetTodayAppointmentsAsync();
            return Json(new { data = appointments });
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctorAppointments(int doctorId)
        {
            var appointments = await _appointmentService.GetDoctorAppointmentsByIdAsync(doctorId);
            return Json(new { data = appointments });
        }
        [HttpGet]
        public async Task<IActionResult> GetPatientAppointments(int patientId)
        {
            var appointments = await _appointmentService.GetPatientAppointmentsByPatientIdAsync(patientId);
            return Json(new { data = appointments });
        }

        [HttpDelete]
        public async Task<IActionResult> HardDelete(int? Id, string? reason = null)
        {
            if (!Id.HasValue || Id == 0)
                return Json(new { success = false, message = _localizer["Unknown_Appointment"].Value });

            var appointmentToDelete = await _appointmentService.GetAppointmentByIdAsync(Id.Value);
            if (appointmentToDelete == null)
                return Json(new { success = false, message = _localizer["Unknown_Appointment"].Value });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var role = RoleHelpers.GetCurrentUserRole(User);

            var (deleted, err) = await _appointmentService.HardDeleteAppointmentAsync(appointmentToDelete, userId, reason);
            if (!deleted)
                return Json(new { success = false, message = err ?? _localizer["Error_DeleteAppointment"].Value });

            return Json(new { success = true, message = _localizer["Success_DeleteAppointment"].Value });
        }
        #endregion
    }
}
