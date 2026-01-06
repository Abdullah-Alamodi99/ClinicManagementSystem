using ClinicManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class NurseDashboardVM
    {
        public int TodaysAppointmentsCount { get; set; }
        public int PatientsCount { get; set; }
        public int DoctorsCount { get; set; }
        public int MeasurementsCount { get; set; }
        public IEnumerable<AppointmentDto> RecentAppointments { get; set; }
        public IEnumerable<RecentPatientsDto> RecentPatients { get; set; }
    }
}
