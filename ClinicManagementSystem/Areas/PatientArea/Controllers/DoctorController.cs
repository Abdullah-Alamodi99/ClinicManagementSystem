using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Areas.PatientArea.Controllers
{
    [Area("PatientArea")]
    [Authorize(Roles =SD.Role_Patient)]
    public class DoctorController : Controller
    {
        private readonly IDoctorService _doctorService;
        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _doctorService.GetDoctorDetailsByIdAsync(id);

            if(doctor == null) return NotFound();

            return View(doctor);
        }
    }
}
