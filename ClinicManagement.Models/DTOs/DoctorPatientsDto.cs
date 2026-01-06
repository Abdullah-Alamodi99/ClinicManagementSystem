using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class DoctorPatientsDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientNationalNo { get; set; } = string.Empty;
        public DateTime? PatientDateOfBirth { get; set; }
        public string PatientMedicalHistory { get; set; } = string.Empty;
        public char PatientGender { get; set; }

    }
}
