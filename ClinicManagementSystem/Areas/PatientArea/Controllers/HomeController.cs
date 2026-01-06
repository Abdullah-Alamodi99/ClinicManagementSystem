using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Areas.PatientArea.Controllers
{
    [Area("PatientArea")]
    [Authorize(Roles =SD.Role_Patient)]
    
    public class HomeController:Controller
    {
        private readonly IPatientService _patientService;
        private readonly IAccountService _accountService;
        
        public HomeController(IPatientService patientService, IAccountService accountService)
        {
            _patientService = patientService;
            _accountService = accountService;
        }
        public async Task<IActionResult> Index()
        {
            // Get the logged-in user
            var (error, patient) = await _accountService.GetCurrentUserAsync<Patient>();
            if (error != null)
                return error;

            if(patient == null)
                return NotFound();

            var PatientDashboardVM = await _patientService.GetPatientDashboardAsync(patient.Id, patient.Name);

            return View(PatientDashboardVM);
        }
    }
}
    