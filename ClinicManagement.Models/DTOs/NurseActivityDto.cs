using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class NurseActivityDto
    {
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public int? NurseId { get; set; }
        public int MedicalRecordId { get; set; }
        public string NurseName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string BloodPressure { get; set; } = string.Empty;
        public DateTime? RecordedAt { get; set; }
        public float? Temperature { get; set; }
        public int? HeartRate { get; set; }
        public float? Weight { get; set; }
        public string? NurseNotes { get; set; } = string.Empty;
    }
}
