using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class PrescriptionVM
    {
        public int DoctorId { get; set; }
        public string ApiUrl { get; set; } = string.Empty;
    }
}
