using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class VitalSignDto
    {
        public string? BloodPressure { get; set; }
        public float? Temperature { get; set; }
        public int? HeartRate { get; set; }
        public float? Weight { get; set; }
        public string? NurseNotes { get; set; }
        public int MedicalRecordId { get; set; } = 0;
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; } = 0;
        public int? NurseId { get; set; }
        public int PatientId { get; set; }
    }
}
