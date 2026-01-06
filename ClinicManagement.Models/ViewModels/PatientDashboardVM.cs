using ClinicManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class PatientDashboardVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int UpcomingAppointmentsCount  { get; set; }
        public int MedicalRecordsCount  { get; set; }
        public int PrescriptionsCount  { get; set; }
        public int CompletedAppointmentsCount  { get; set; }

        public List<AppointmentDto> LastAppointments { get; set; }
        public List<PrescriptionDto> Prescriptions { get; set; }
        public List<MedicalRecordDto> MedicalRecords { get; set; }
    }
}
