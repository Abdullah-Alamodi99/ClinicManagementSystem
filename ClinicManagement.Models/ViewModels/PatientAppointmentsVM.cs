using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class PatientAppointmentsVM
    {
        public int patientId { get; set; }
        public string? Area { get; set; }
        public bool? isUpcoming { get; set; } = null;
    }
}
