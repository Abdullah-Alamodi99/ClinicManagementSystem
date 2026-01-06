using ClinicManagement.Models.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class RescheduleAppointmentVM
    {
        public Appointment Appointment { get; set; }

        [ValidateNever]
        public Dictionary<string, List<string>> AvailableTimeSlots { get; set; }

        [ValidateNever]
        public bool isReschedulingAllowed { get; set; } = true;

        [ValidateNever]
        public IEnumerable<DoctorCardDto> Doctors { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Specializations { get; set; }
        [ValidateNever]
        public int DoctorsCount { get; set; }

        // Optional reason/notes for the reschedule operation
        public string? Reason { get; set; }
    }
}
