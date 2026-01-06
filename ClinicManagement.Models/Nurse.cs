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
    // nurse model can have more properties in future like shift timings ,department etc
    // for now it inherits basic person properties from Person class
    public class Nurse:Person
    {
        [StringLength(20, MinimumLength = 5, ErrorMessage = "رقم الترخيص غير صحيح")]
        [RegularExpression(@"^[A-Z0-9\-]+$",ErrorMessage = "رقم الترخيص يجب أن يحتوي على أحرف إنجليزية كبيرة وأرقام فقط، ويسمح باستخدام الشرطة (-)")]
        [Required(ErrorMessage = "الرجاء أدخال رقم الترخيص الخاص بالممرضة")]
        public string LicenseNumber { get; set; }
        [StringLength(100, ErrorMessage = "لا يجب ان يتجاوز التخصص عن 100 حرف")]
        public string? Specialty { get; set; }

        [StringLength(1000, ErrorMessage = "النبذة يجب ألا تتجاوز 1000 حرف.")]
        [Display(Name = "نبذة عن الممرض")]
        public string? About { get; set; }

        public int DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        [ValidateNever]
        public virtual Department Department { get; set; }
    }
}
