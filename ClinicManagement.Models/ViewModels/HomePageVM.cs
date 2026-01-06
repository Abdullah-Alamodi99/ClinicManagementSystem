using ClinicManagement.Models.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class HomePageVM
    {
        [ValidateNever]
        public IEnumerable<DoctorCardDto> doctors { get; set; }

        public int DoctorsCount { get; set; }
        public int PatientsCount { get; set; }
        public int NursesCount { get; set; }
        public int AppointmentsCount { get; set; }
        public Contact Contact { get; set; }
    }
}
