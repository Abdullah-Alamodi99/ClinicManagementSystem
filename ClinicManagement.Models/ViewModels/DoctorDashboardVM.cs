using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class DoctorDashboardVM
    {
        public int PatientsSeenThisWeek { get; set; }
        public int PatientsSeenThisMonth { get; set; }
        public int UpcomingAppointments { get; set; }
        public int TotalPrescriptions { get; set; }
        public int TotalMedicalRecords { get; set; }
    }
}
