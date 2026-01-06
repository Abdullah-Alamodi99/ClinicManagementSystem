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
    public class MedicalRecord:AuditableEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(200, ErrorMessage = "لا يجب ان يتجاوز وصف الزيارة عن 200 حرف")]
        public string? VisitDescription { get; set; }

        [Required(ErrorMessage = "تاريخ الزيارة مطلوب")]
        public DateTime VisitDateTime { get; set; } = DateTime.UtcNow;

        [StringLength(200, ErrorMessage = "لا يجب ان يتجاوز التشخيص عن 200 حرف")]
        public string? Diagnosis { get; set; }

        [StringLength(200, ErrorMessage = "لا يجب ان يتجاوز الملاحظات الاضافية عن 200 حرف")]
        public string? AdditionalNotes { get; set; }

        [Required(ErrorMessage = "رقم الطلب مطلوب")]
        public int AppointmentId { get; set; }

        [ForeignKey("AppointmentId")]
        [ValidateNever]
        public Appointment Appointment { get; set; }

        public int? NurseId { get; set; }
        [ForeignKey(nameof(NurseId))]
        public Nurse? Nurse { get; set; }

        public string? DeleteReason { get; set; }
        public bool IsDeleted { get; set; } = false;



        // Vital Signs
        public string? BloodPressure { get; set; }
        public float? Temperature { get; set; }
        public int? HeartRate { get; set; }
        public float? Weight { get; set; }
        public string? NurseNotes { get; set; }
    }
}
