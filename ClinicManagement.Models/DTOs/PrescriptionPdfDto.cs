using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ClinicManagement.Models.Prescription;

namespace ClinicManagement.Models.DTOs
{
    public class PrescriptionPdfDto
    {
        public int PrescriptionId { get; set; }
        public string MedicationName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }
        public string SpecialInstructions { get; set; } = string.Empty;

        // Related info
        public string PatientName { get; set; } = string.Empty;
        public DateTime? PatientDateOfBirth { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public int? MedicalRecordId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public bool IsDeleted { get; set; }
        public enPrescriptionStatus Status { get; set; }
    }
}
