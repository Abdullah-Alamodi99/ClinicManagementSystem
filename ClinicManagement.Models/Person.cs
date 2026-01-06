using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models
{
    public class Person:AuditableEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "لا يجب ان يتجاوز الاسم عن 100 حرف")]
        [Required(ErrorMessage = "يجب أدخال الاسم")]
        public string Name { get; set; }

        [Required(ErrorMessage = "يجب أدخال الرقم الوطني")]
        [RegularExpression(@"^[12]\d{9}$",ErrorMessage = "الرقم الوطني غير صحيح، يجب أن يتكون من 10 أرقام ويبدأ بالرقم 2")]
        public string NationalNo { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "يجب أختيار الجنس")]
        public char Gender { get; set; }

        [RegularExpression(@"^5\d{8}$",ErrorMessage = "رقم الجوال غير صحيح، يجب أن يبدأ بالرقم 5 ويتكون من 9 أرقام")]
        [Required(ErrorMessage = "يجب أدخال الرقم")]
        public string PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "البريد الالكتروني غير صحيح"), MaxLength(100)]
        public string? Email { get; set; }

        [StringLength(200, ErrorMessage = "لا يجب ان يتجاوز العنوان عن 200 حرف")]
        public string? Address { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
