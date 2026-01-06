using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class DoctorCardDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public int Experience { get; set; }
        public string About { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public char Gender { get; set; }
        public string Address { get; set; } = string.Empty;
    }
}
