using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class DashboardStatsVM
    {
        public int DoctorsCount { get; set; }
        public int PatientsCount { get; set; }
        public int AppointmentsCount { get; set; }
        public int MedicalRecordsCount { get; set; }
        public int Prescriptions { get; set; }
    }
}
