using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System;
using System.Globalization;
using System.Numerics;
using System.Security.Claims;
using ClinicManagementSystem.Helpers;
using Microsoft.AspNetCore.Authorization;
using ClinicManagement.Utility.Helpers;

namespace ClinicManagementSystem.Controllers
{
    [Authorize]
    public abstract class AppointmentBaseController : ValidateLoggedInUserController
    {
        protected readonly IStringLocalizer<Messages> _localizer;
        protected readonly IAppointmentService _appointmentService;
        protected readonly IDoctorService _doctorService;
        public AppointmentBaseController(IAppointmentService appointmentService,
            IDoctorService doctorService,
            IStringLocalizer<Messages> localizer,
            IAccountService accountService):base(accountService)
        {
            _appointmentService = appointmentService;
            _doctorService = doctorService;
            _localizer = localizer;
        }

        protected async Task<IActionResult> BookAppointment(RescheduleAppointmentVM vm, string? reason = null)
        {
            // Validate model state
            if (!ModelState.IsValid)
            {
                vm = await PopulateDoctorsAsync(vm);
                TempData["error"] = _localizer["ModelState_Invalid"].Value;
                return View(vm);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var role = RoleHelpers.GetCurrentUserRole(User);

            // Ensure doctor exists
            if (!await _doctorService.IsDoctorExistByIdAsync(vm.Appointment.DoctorId))
                return NotFound(_localizer["Doctor_NotFound"].Value);

            // Check if slot is already taken
            if (await _appointmentService.IsSlotTakenAsync(vm.Appointment.DoctorId, vm.Appointment.DateTime))
            {
                TempData["error"] = _localizer["Error_AppointmentBooked"].Value;
                vm = await PopulateDoctorsAsync(vm);
                return View(vm);
            }

            // Delegate creation/update to service (service manages transactions and audits)
            var (created, err) = await _appointmentService.CreateAppointmentAsync(vm.Appointment, userId,reason);
            if (!created)
            {
                TempData["error"] = _localizer[err ?? "Error_AddAppointment"].Value;
                vm = await PopulateDoctorsAsync(vm);
                return View(vm);
            }

            TempData["success"] = _localizer["Success_AddAppointment"].Value;

            return RedirectToAction("Index","Appointment", new {area = RoleHelpers.GetAreaByRole(role)});
            
        }
        protected async Task<IActionResult> RescheduleAppointment(Appointment appointmentToReschedule)
        {
          
            if (appointmentToReschedule == null)
                return NotFound();


            RescheduleAppointmentVM rescheduleAppointmentVM = new RescheduleAppointmentVM()
            {
                Appointment = appointmentToReschedule,
                AvailableTimeSlots = await _appointmentService
                                    .GetDoctorAvailabilityCalendarAsync(appointmentToReschedule.DoctorId)
            };

            if (!_appointmentService.IsReschedulingAllowed(appointmentToReschedule))
            {
                TempData["error"] = _localizer!["Error_ReschedulingNotAllowed"].Value;
                rescheduleAppointmentVM.isReschedulingAllowed = false;
            }
            return View("_RescheduleAppointmentPartial", rescheduleAppointmentVM);
        }

        protected async Task<IActionResult> RescheduleAppointment(RescheduleAppointmentVM rescheduleAppointmentVM)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDoctorAndAvailableSlotsAsync(rescheduleAppointmentVM);
                TempData["error"] = _localizer["ModelState_Invalid"].Value;
                return View(rescheduleAppointmentVM);
            }

            // Use injected AppointmentService to update and record audit (action = "Reschedule")
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var role = RoleHelpers.GetCurrentUserRole(User);

            if (await _appointmentService.IsSlotTakenAsync(rescheduleAppointmentVM.Appointment.DoctorId, rescheduleAppointmentVM.Appointment.DateTime))
            {
                TempData["error"] = _localizer["Error_AppointmentSlotTaken"].Value;
                await PopulateDoctorAndAvailableSlotsAsync(rescheduleAppointmentVM);
                return View(rescheduleAppointmentVM);
            }

            var (success, err) = await _appointmentService.UpdateAppointmentAsync(rescheduleAppointmentVM.Appointment, userId, rescheduleAppointmentVM.Reason, "Reschedule");
            if (!success)
            {
                TempData["error"] = _localizer[err ?? "Error_UpdateAppointment"].Value;
                await PopulateDoctorAndAvailableSlotsAsync(rescheduleAppointmentVM);
                return View(rescheduleAppointmentVM);
            }
            TempData["success"] = _localizer!["Success_UpdateAppointment"].Value;

            return RedirectToAction("Index", "Appointment", new { area = RoleHelpers.GetAreaByRole(role) });
        }


        #region Normal Methods
        // Helper to populate doctors and specializations
        protected async Task<RescheduleAppointmentVM> PopulateDoctorsAsync(RescheduleAppointmentVM vm)
        {
            vm ??= new RescheduleAppointmentVM();
            vm.Appointment ??= new Appointment();

            var doctors = await _doctorService.GetDoctorsCardInfoAsync();

            var specializations = await _doctorService.GetAllSpecializationsAsync();

            vm.Doctors = doctors;
            vm.Specializations = specializations.Select(d => SelectListHelpers.ToSelectListItem(d));
            vm.DoctorsCount = await _doctorService.DoctorsCountAsync();

            return vm;
        }

        // // Helper to populate doctors available slots and selected doctor
        private async Task PopulateDoctorAndAvailableSlotsAsync(RescheduleAppointmentVM rescheduleAppointmentVM)
        {
            if (rescheduleAppointmentVM == null) return;
            rescheduleAppointmentVM.Appointment.Doctor =
                await _doctorService.GetDoctorByIdAsync(rescheduleAppointmentVM.Appointment.DoctorId);

            rescheduleAppointmentVM.AvailableTimeSlots = await _appointmentService
                                    .GetDoctorAvailabilityCalendarAsync(rescheduleAppointmentVM.Appointment.DoctorId);
        }
        #endregion
    }
}
