using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }
        public int DoctorId { get; set; }
        public string? DoctorSpecialization { get; set; }
        public DateTime DateTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public byte Status { get; set; }
        public int MedicalRecordId { get; set; } = 0;
    }
}
