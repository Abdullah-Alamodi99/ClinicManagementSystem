using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "يجب ألا يتجاوز طول الحقل {0} {1} حرفًا.")]
        public string? Name { get; set; }
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [StringLength(50, ErrorMessage = "يجب ألا يتجاوز طول الحقل {0} {1} حرفًا.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "الرسالة مطلوبة")]
        [StringLength(300, ErrorMessage = "يجب ألا يتجاوز طول الحقل {0} {1} حرفًا.")]
        public string Message { get; set; }
        public DateTime SubmittedDate { get; set; }
    }
}
