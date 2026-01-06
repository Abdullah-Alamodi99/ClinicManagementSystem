using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.DemoSeedData
{
    public class DemoUser
    {
        public string UserName { get; set; }
        public string Password { get; set; } 
        public string Role { get; set; }
        public string Name { get; set; }
        public char Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; } = null;
        public DateTime? DateOfBirth { get; set; }
        public string? NationalNo { get; set; }
        public string? Specialty { get; set; }// Doctors/Nurses
        public int DepartmentId { get; set; }      // Doctors/Nurses
        public string? Address { get; set; }        // Doctors/Nurses/Patients
        public string? About { get; set; }          // Doctors
        public int Experience { get; set; }        // Doctors
        public string? LicenseNumber { get; set; }  // Doctors
        public string? MedicalHistory { get; set; } // Patients
        public bool IsActive { get; set; } = true;
    }
}
