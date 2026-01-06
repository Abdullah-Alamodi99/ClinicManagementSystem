using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace ClinicManagementSystem.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class AppointmentController : AppointmentBaseController
    {
        public AppointmentController(IAppointmentService appointmentService, IDoctorService doctorService,
            IPatientService patientService,IStringLocalizer<Messages> localizer, IAccountService accountService) 
            : base(appointmentService, doctorService, localizer, accountService)
        {
        }

        public IActionResult Index()
        {
            
            var area = RouteData.Values["area"]?.ToString() ?? "DoctorArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetDoctorAppointments), "Appointment",
                new { area = area }) ?? string.Empty,
                Role = SD.Role_Doctor,
                Area = area
            };

            return View("_AppointmentsListPartial", model:vm);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if(!id.HasValue || id == 0)
                return NotFound();
            var appointment = await _appointmentService.GetAppointmentDetailsByIdAsync(id.Value, ignoreQueryFilters: true);

            if (appointment == null)
                return NotFound();

            var (_, error) = await ValidateLoggedInUserAsync<Doctor>(appointment.Doctor.Id);
            if (error != null) return error;

            return View("_AppointmentCard", appointment);
        }

        public async Task<IActionResult> Reschedule(int? id)
        {
            if (!id.HasValue || id == 0)
                return NotFound();

            var appointmentToReschedule = await _appointmentService.GetAppointmentByIdAsync(id.Value);

            if (appointmentToReschedule == null)
                return NotFound();

            var (_, error) = await ValidateLoggedInUserAsync<Doctor>(appointmentToReschedule.DoctorId);
            if (error != null) return error;

            return await RescheduleAppointment(appointmentToReschedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reschedule(RescheduleAppointmentVM rescheduleAppointmentVM)
        {
            return await RescheduleAppointment(rescheduleAppointmentVM);
        }

        public IActionResult DoctorAppointments()
        {
            var area = RouteData.Values["area"]?.ToString() ?? "DoctorArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetDoctorAppointments), "Appointment",
                new { area = area }) ?? string.Empty,
                Role = SD.Role_Doctor,
                Area = area
            };

            return View("_AppointmentsListPartial", model: vm);
        }
        public IActionResult PatientAppointments(int patientId)
        {
            var area = RouteData.Values["area"]?.ToString() ?? "DoctorArea";
            var vm = new DataTableVM
            {
                ApiUrl = Url.Action(nameof(GetPatientAppointments), "Appointment",
                new { area = area, patientId = patientId }) ?? string.Empty,
                Role = SD.Role_Doctor,
                Area = area,
                ShowPatient = false
            };

            return View("_AppointmentsListPartial", model: vm);
        }

        #region API CALLS
        [HttpGet]
        public async Task<IActionResult> GetDoctorAppointments()
        {
            // get logged doctor
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null || doctor == null)
                return error!;

            var appointments = await _appointmentService.GetDoctorAppointmentsByIdAsync(doctor.Id);
            return Json(new { data = appointments });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientAppointments(int patientId)
        {
            // get logged doctor
            var (error, doctor) = await _accountService.GetCurrentUserAsync<Doctor>();
            if (error != null)
                return error;
            var appointments = await _appointmentService.GetPatientAppointmentsWithDoctorAsync(doctor!.Id, patientId);
            return Json(new { data = appointments });
        }
        #endregion


    }
}
