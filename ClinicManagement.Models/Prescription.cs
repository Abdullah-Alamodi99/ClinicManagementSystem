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
    public class Prescription:AuditableEntity
    {

        public int Id { get; set; }

        [Required]
        public int MedicalRecordID { get; set; }
        [ForeignKey("MedicalRecordID")]
        [ValidateNever]
        public MedicalRecord MedicalRecord { get; set; }

        [Required(ErrorMessage = "من فضلك قم بادخال اسم العلاج")]
        [StringLength(100, ErrorMessage = "لا يجب ان يتجاوز اسم العلاج عن 100 حرف")]
        public string MedicationName { get; set; }

        [Required(ErrorMessage = "من فضلك قم بتحديد نوع الجرعة")]
        [StringLength(50, ErrorMessage = "لا يجب ان تتجاوز الجرعة عن 50 حرف")]
        public string Dosage { get; set; }

        [Required(ErrorMessage = "من فضلك قم بتحديد مدة تكرار الجرعة مثال : كل 8 ساعات")]
        [StringLength(50, ErrorMessage = "لا يجب ان يتجاوز تكرار الجرعة عن 50 حرف")]
        public string Frequency { get; set; }

        [Required(ErrorMessage = "قم بتحديد تاريخ بداية اخذ العلاج")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "قم بتحديد تاريخ نهاية العلاج")]
        public DateTime EndDate { get; set; } = DateTime.Today;

        [StringLength(200, ErrorMessage = "لا يجب ان يتجاوز نص التعليمات الخاصة عن 200 حرف")]
        public string? SpecialInstructions { get; set; }

        public bool IsDeleted { get; set; } = false;
        public string? DeleteReason { get; set; }

        public enum enPrescriptionStatus
        {
            Active,
            Cancelled
        }
        public enPrescriptionStatus PrescriptionStatus { get; set; } = enPrescriptionStatus.Active;

        public string? CancellationReason { get; set; }

        public string PrescriptionStatusString
        {
            get
            {
                if (PrescriptionStatus == enPrescriptionStatus.Active)
                    return "نشطة";

                if (PrescriptionStatus == enPrescriptionStatus.Cancelled)
                    return "ملغاة";

                return DateTime.Now > EndDate ? "منتهية" : "ملغاة";
            }
        }

    }
}
