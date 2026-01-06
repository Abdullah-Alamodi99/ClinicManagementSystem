using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class PatientDetailsDto : PatientDto
    {
        // Statistics
        public int AppointmentsCount { get; set; }
        public int UpcomingAppointmentsCount { get; set; }
        public int CompletedAppointmentsCount { get; set; }
    }
}
