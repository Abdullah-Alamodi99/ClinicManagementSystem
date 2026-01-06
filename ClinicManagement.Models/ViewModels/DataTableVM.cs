using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class DataTableVM
    {
        public string Role { get; set; } = string.Empty;
        public string ApiUrl { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public bool AutoLoad { get; set; } = true;
        public Appointment.eAppointmentList listFilter { get; set; }
        public bool AreTodayActivities { get; set; } = true;
        public bool ShowDoctor { get; set; } = true;
        public bool ShowPatient { get; set; } = true;

    }
}
