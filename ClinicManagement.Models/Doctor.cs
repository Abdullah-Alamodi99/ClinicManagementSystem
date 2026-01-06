using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models
{
    public class Doctor:Person
    {
        [StringLength(20, MinimumLength = 5, ErrorMessage = "رقم الترخيص غير صحيح")]
        [RegularExpression(@"^[A-Z0-9\-]+$",ErrorMessage = "رقم الترخيص يجب أن يحتوي على أحرف إنجليزية كبيرة وأرقام فقط، ويسمح باستخدام الشرطة (-)")]
        [Required(ErrorMessage = "الرجاء أدخال رقم الترخيص الخاص بالدكتور")]
        public string LicenseNumber { get; set; }

        [Required(ErrorMessage = "الرجاء أدخال التخصص الطبي")]
        [StringLength(100, ErrorMessage = "لا يجب ان يتجاوز التخصص عن 100 حرف")]
        public string Specialization { get; set; }

        [Range(0, 60, ErrorMessage = "يجب أن تكون سنوات الخبرة بين 0 و 60 سنة.")]
        public int Experience { get; set; }

        [Required(ErrorMessage = "يرجى إدخال نبذة عن الطبيب.")]
        [StringLength(1000, ErrorMessage = "النبذة يجب ألا تتجاوز 1000 حرف.")]
        [Display(Name = "نبذة عن الطبيب")]
        public string About { get; set; }

        public int DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        [ValidateNever]
        public virtual Department Department { get; set; }

    }
}
