using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ClinicManagement.Models.Prescription;

namespace ClinicManagement.Models.DTOs
{
    public class PrescriptionCardDto
    {
        public int Id { get; set; }
        public string MedicationName { get; set; } = string.Empty;
        public int MedicalRecordId { get; set; }
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;

        public DateTime PrescripedStartDate { get; set; }
        public DateTime PrescripedEndDate { get; set; }
        public string? SpecialInstructions { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public int DoctorId { get; set; }
        public enPrescriptionStatus Status { get; set; }
    }
}
