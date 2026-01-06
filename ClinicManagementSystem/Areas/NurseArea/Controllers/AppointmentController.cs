using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Implementations;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Areas.NurseArea.Controllers
{
    [Area("NurseArea")]
    [Authorize(Roles = SD.Role_Nurse)]
    public class AppointmentController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly INurseService _nurseService;
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;
        private readonly IStringLocalizer<Messages> _localizer;
        public AppointmentController(IAccountService accountService,
            INurseService nurseService, 
            IAppointmentService appointmentService,
            IDoctorService doctorService,
            IPatientService patientService,
            IStringLocalizer<Messages> localizer)
        {
            _accountService = accountService;
            _nurseService = nurseService;
            _appointmentService = appointmentService;
            _doctorService = doctorService;
            _patientService = patientService;
            _localizer = localizer;
        }
        public IActionResult Index()
        {
            var area = RouteData.Values["area"]?.ToString() ?? "NurseArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetAppointments), "Appointment",
                new { area = area }) ?? string.Empty,
                Role = SD.Role_Nurse,
                Area = area
            };

            return View("_AppointmentsListPartial", model: vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var appointmentDto = await _appointmentService.GetAppointmentDetailsByIdAsync(id);
            if (appointmentDto == null)
                return NotFound();

            return View(appointmentDto);
        }

        public async Task<IActionResult> DoctorAppointments(int doctorId)
        {
            string area = RouteData.Values["area"]?.ToString() ?? "NurseArea";
            var doctor = await _doctorService.GetDoctorByIdAsync(doctorId);

            if (doctor == null)
                return NotFound();

            var vm = new DataTableVM()
            {
                ApiUrl = Url.Action(nameof(GetDoctorAppointments), "Appointment",
                new { area = area, doctorId = doctorId }) ?? string.Empty,
                Role = SD.Role_Nurse,
                Area = area,
                ShowDoctor = false
            };
            return View("_AppointmentsListPartial", model: vm);
        }

        public async Task<IActionResult> PatientAppointments(int patientId)
        {
            var patient = await _patientService.GetPatientByIdAsync(patientId);

            if (patient == null)
                return NotFound();

            string area = RouteData.Values["area"]?.ToString() ?? "NurseArea";
            var vm = new DataTableVM()
            {
                ApiUrl = Url.Action(nameof(GetPatientAppointments), "Appointment", new { patientId = patientId }) ?? string.Empty,
                Role = SD.Role_Nurse,
                Area = area,
                PatientName = patient.Name ?? string.Empty,
                ShowPatient = false
            };
            return View("_AppointmentsListPartial", model: vm);
        }

        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetAppointments()
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            var appointments = await _nurseService.GetAppointmentsAsync(nurse);

            return Json(new { data = appointments });
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctorAppointments(int doctorId)
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;

            var appointments = await _appointmentService.GetDoctorAppointmentsForNurseAsync(nurse ,doctorId);
            return Json(new { data = appointments });
        }

        public async Task<IActionResult> GetPatientAppointments(int patientId)
        {
            var (error, nurse) = await _accountService.GetCurrentUserAsync<Nurse>();
            if (error != null || nurse == null)
                return error!;
            var appointments = await _appointmentService.GetPatientAppointmentsForNurseAsync(nurse, patientId);
            return Json(new { data = appointments });
        }

        public async Task<IActionResult> CheckIn(int appointmentId)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(appointmentId);
            if (appointment == null)
                return Json(new {success = false, message = _localizer["Error_AppointmentNotFound"].Value });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var (success, error) = await _appointmentService.SetCheckedInAsync(appointment, userId, actionName: "Check-In");
            if (!success)
                return Json(new { success = false, message = _localizer[error ?? "Error_CheckedInStatus"].Value });

            return Json(new { success = true, message = _localizer["Success_CheckedInStatus"].Value });

        }
        #endregion
    }
}
