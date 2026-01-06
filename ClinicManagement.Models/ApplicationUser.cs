using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models
{
    public class ApplicationUser:IdentityUser
    {
        public int? PersonId { get; set; }
        [ForeignKey("PersonId")]
        public Person? Person { get; set; }
    }
}
