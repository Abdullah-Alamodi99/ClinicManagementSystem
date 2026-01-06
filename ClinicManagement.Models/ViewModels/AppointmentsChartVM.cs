using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.ViewModels
{
    public class AppointmentsChartVM
    {
        public List<string> Days { get; set; }
        public List<int> Counts { get; set; }
    }
}
