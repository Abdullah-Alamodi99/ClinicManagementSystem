using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class PrescriptionDto
    {
        public int Id { get; set; }
        public int MedicalRecordID { get; set; }
        public string MedicationName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public DateTime PrescripedStartDate { get; set; }
        public DateTime PrescripedEndDate { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int PatientId { get; set; }

        public Prescription.enPrescriptionStatus Status { get; set; }

        public string StatusString { get; set; } = string.Empty;

    }
}
