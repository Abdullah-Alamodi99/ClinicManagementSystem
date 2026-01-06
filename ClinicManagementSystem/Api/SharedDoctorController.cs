using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ClinicManagementSystem.Api
{
    public class SharedDoctorController : Controller
    {
        private readonly IDoctorService _doctorService;
        public SharedDoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }
        [HttpGet]
        public async Task<IActionResult> LoadDoctors(string? specialization, int? skip = null, int? take = SD.Take)
        {
            Expression<Func<Doctor, bool>>? filter = null;
            if (!string.IsNullOrEmpty(specialization) && specialization != SD.All)
            {
                filter = d => d.Specialization == specialization;
            }

            var doctors = await _doctorService.GetDoctorsCardInfoAsync(filter, skip, take);
            var allDoctorsCount = await _doctorService.DoctorsCountAsync();

            var vm = new RescheduleAppointmentVM
            {
                Doctors = doctors,
                DoctorsCount = allDoctorsCount
            };

            return PartialView("_DoctorListPartial", vm);
        }
    }
}
