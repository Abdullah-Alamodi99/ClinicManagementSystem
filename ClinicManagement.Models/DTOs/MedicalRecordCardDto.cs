using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class MedicalRecordCardDto
    {
        public int Id { get; set; }
        public DateTime VisitDateTime { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string Specailization { get; set; } = string.Empty;
        public string AdditionalNotes { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string? PatientImageUrl { get; set; }
        public DateTime? PatientDateOfBirth { get; set; } 
        public char PatientGender { get; set; }
        public bool IsDeleted { get; set; }
        public int DoctorId { get; set; }

        public VitalSignDto? VitalSign { get; set; }
    }
}
