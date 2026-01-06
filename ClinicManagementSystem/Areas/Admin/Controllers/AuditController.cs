using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AuditController : Controller
    {
        private readonly IAppointmentAuditService _appointmentAuditService;
        public AuditController(IAppointmentAuditService appointmentAuditService)
        {
            _appointmentAuditService = appointmentAuditService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAudits(int? appointmentId = null, DateTime? fromDate = null, DateTime? toDate = null, string? auditAction = null, int? skip = null, int? take = 50)
        {
            var audits = await _appointmentAuditService.GetAppointmentAuditsAsync(appointmentId, fromDate, toDate, auditAction, skip, take);
            return Json(new { data = audits });
        }
    }
}
