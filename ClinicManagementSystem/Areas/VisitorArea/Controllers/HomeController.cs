using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Areas.VisitorArea.Controllers
{
    [Area("VisitorArea")]
    public class HomeController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;
        private readonly INurseService _nurseService;
        private readonly IAppointmentService _appointmentService;
        public HomeController(
            IDoctorService doctorService,
            IPatientService patientService,
            INurseService nurseService,
            IAppointmentService appointmentService)
        {
            _doctorService = doctorService;
            _patientService = patientService;
            _nurseService = nurseService;
            _appointmentService = appointmentService;
        }
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {

                if (User.IsInRole(SD.Role_Admin))
                {
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }
                else if (User.IsInRole(SD.Role_Doctor))
                {
                    return RedirectToAction("Index", "Dashboard", new { area = "DoctorArea" });
                }
                else if (User.IsInRole(SD.Role_Patient))
                {
                    return RedirectToAction("Index", "Home", new { area = "PatientArea" });
                }
                else if(User.IsInRole(SD.Role_Nurse))
                {
                    return RedirectToAction("Index", "Home", new { area = "NurseArea" });
                }
            }

            var doctorsList = (await _doctorService.GetDoctorsCardInfoAsync()).ToList();
            var doctorsCount = doctorsList.Count;
            var patientsCount = await _patientService.CountAsync();
            var nursesCount = await _nurseService.CountAsync();
            var appointmentsCount = await _appointmentService.CountAsync();

            HomePageVM homePageVM = new()
            {
                Contact = new(),
                doctors = doctorsList,
                DoctorsCount = doctorsCount,
                PatientsCount = patientsCount,
                NursesCount = nursesCount,
                AppointmentsCount = appointmentsCount
            };
            return View(homePageVM);
        }
    }
}
