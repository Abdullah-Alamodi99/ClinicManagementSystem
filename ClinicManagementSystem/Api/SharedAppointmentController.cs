using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ClinicManagement.Services.Interfaces;
using ClinicManagementSystem.Helpers;

namespace ClinicManagementSystem.Api
{
    [Authorize]
    public class SharedAppointmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly IAppointmentService _appointmentService;
        public SharedAppointmentController(IUnitOfWork unitOfWork,
            IStringLocalizer<Messages> localizer, IAppointmentService appointmentService)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
            _appointmentService = appointmentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetDoctorFreeSlots(int doctorId)
        {
            var freeSlots = await _appointmentService.GetDoctorAvailabilityCalendarAsync(doctorId);
            return Json(freeSlots);
        }
        [HttpPut]
        public async Task<IActionResult> Cancel(int? id, string? reason = null)
        {
            if (!id.HasValue || id == 0)
                return Json(new { success = false, message = _localizer["Unknown_Appointment"].Value });

            var appointmentToCancel = await _unitOfWork.Appointments.GetAsync(a => a.Id == id, asNoTracking: false);

            if (appointmentToCancel == null)
                return Json(new { success = false, message = _localizer["Unknown_Appointment"].Value });

            // actor info
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var (success, err) = await _appointmentService.CancelAppointmentAsync(appointmentToCancel, userId, reason);
            if (!success)
                return Json(new { success = false, message = err ?? _localizer["Error_CancelAppointment"].Value });

            return Json(new { success = true, message = _localizer["Success_CancelAppointment"].Value });
        }

        [HttpPut]
        public async Task<IActionResult> SoftDelete(int? Id, string? reason = null)
        {
            if (!Id.HasValue || Id == 0)
                return Json(new { success = false, message = _localizer["Unknown_Appointment"].Value });

            var appointmentToDelete = await _unitOfWork.Appointments.GetAsync(a => a.Id == Id);
            if (appointmentToDelete == null)
                return Json(new { success = false, message = _localizer["Unknown_Appointment"].Value });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var (ok, errMsg) = await _appointmentService.SoftDeleteAppointmentAsync(appointmentToDelete, userId, reason);
            if (!ok)
                return Json(new { success = false, message = errMsg ?? _localizer["Error_DeleteAppointment"].Value });

            return Json(new { success = true, message = _localizer["Success_DeleteAppointment"].Value });
        }

    }
}
