using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class PatientDto
    {
        public int Id { get; set; }
        public string NationalNo { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string MedicalHistory { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; } = string.Empty;
        public char Gender { get; set; }
        public bool IsActive { get; set; }
        public string? UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int appointmentId { get; set; }
        public int MedicalRecordId { get; set; }
    }
}
