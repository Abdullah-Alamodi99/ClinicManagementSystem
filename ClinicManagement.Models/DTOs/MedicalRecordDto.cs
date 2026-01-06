using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class MedicalRecordDto
    {
        public int Id { get; set; }
        public string? VisitDescription { get; set; }
        public DateTime VisitDateTime { get; set; }
        public string? Diagnosis { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string AdditionalNotes { get; set; } = string.Empty;
        public int AppointmentId { get; set; }
    }
}
