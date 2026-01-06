using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string NationalNo { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public char Gender { get; set; }
        public string About { get; set; } = string.Empty;
        public int Experience { get; set; } 
        public string Address { get; set; } = string.Empty;
        public string? ImageUrl  { get; set; }
        public string Email  { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string? UserId { get; set; }
    }
}
