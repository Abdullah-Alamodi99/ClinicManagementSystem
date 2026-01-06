using ClinicManagement.DataAccess.Repository;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.Helpers;
using ClinicManagementSystem.Controllers;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using ClinicManagement.Utility.StaticData;

namespace ClinicManagementSystem.Areas.PatientArea.Controllers
{
    [Area("PatientArea")]
    [Authorize(Roles =SD.Role_Patient)]
    public class AppointmentController : AppointmentBaseController
    {
        public AppointmentController(IAppointmentService appointmentService, IDoctorService doctorService,
            IAccountService accountService, IStringLocalizer<Messages> localizer)
            :base(appointmentService, doctorService, localizer, accountService)
        {

        }
        public IActionResult Index(Appointment.eAppointmentList listFilter)
        {
            string areaName = RouteData.Values["area"]?.ToString() ?? "PatientArea";
            var vm = new DataTableVM()
            {
                Role = SD.Role_Patient,
                ApiUrl = Url.Action(nameof(GetPatientAppointments), "Appointment",
                new { area = areaName,
                    listFilter = listFilter })?? string.Empty,
                Area = areaName,
                listFilter = listFilter,
            };

            return View("_AppointmentsListPartial", model: vm);
        }

        public async Task<IActionResult> Book()
        {
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null || patient == null)
                return error!;

            var appointmentBookingVM = await PopulateDoctorsAsync(new RescheduleAppointmentVM());

            appointmentBookingVM.Appointment.PatientId = patient!.Id;

            return View(appointmentBookingVM);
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

            var appointmentToReschedule = await _appointmentService.GetAppointmentByIdAsync(id.Value, includeProperties:"Doctor");

            if (appointmentToReschedule == null)
                return NotFound();

            var (_, error) = await ValidateLoggedInUserAsync<Patient>(appointmentToReschedule.PatientId);
            if (error != null) return error;

            return await RescheduleAppointment(appointmentToReschedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reschedule(RescheduleAppointmentVM rescheduleAppointmentVM)
        {
            return await RescheduleAppointment(rescheduleAppointmentVM);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue || id == 0)
                return NotFound();
            var appointment = await _appointmentService.GetAppointmentDetailsByIdAsync(id.Value, ignoreQueryFilters: true);

            if (appointment == null)
                return NotFound();

            var (_, error) = await ValidateLoggedInUserAsync<Patient>(appointment.Patient.Id);
            if (error != null) return error;

            return View("_AppointmentCard", appointment);
        }

        #region API CALLS

        [HttpGet]
        public async Task<IActionResult> GetPatientAppointments(Appointment.eAppointmentList listFilter)
        {
            // ensure the user is logged 
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null || patient == null)
                return error!;
            var appointments = await _appointmentService.GetPatientAppointmentsByPatientIdAsync(patient!.Id, listFilter);

            return Json(new { data = appointments });
        }

        #endregion
    }
}
