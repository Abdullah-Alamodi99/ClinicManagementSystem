using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static ClinicManagement.Models.Appointment;

namespace ClinicManagement.Models
{
    public class Appointment:AuditableEntity
    {
        public enum eAppointmentStatus {Confirmed, Cancelled, CheckedIn, Completed };
        public enum eAppointmentList { All, Upcoming, Past };

        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        [ValidateNever]
        public Patient Patient { get; set; }

        [Required(ErrorMessage = "من فضلك قم باختيار الطبيب")]
        public int DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        [ValidateNever]
        public Doctor Doctor { get; set; }

        [Required(ErrorMessage = "من فضلك قم باختيار تاريخ الموعد")]
        public DateTime DateTime { get; set; }

        [Required]
        public byte Status { get; set; } = (byte)eAppointmentStatus.Confirmed;


        // Optional reason for administrative actions (cancellation, reschedule, override)
        public string? ActionReason { get; set; }

        // Soft delete flag — true => record is considered deleted and should be ignored in queries
        public bool IsDeleted { get; set; } = false;
    }

    public static class AppointmentStatusExtensions
    {
        public static string GetStatusName(this eAppointmentStatus status)
        {
            return status switch
            {
                eAppointmentStatus.Confirmed => "مؤكد",
                eAppointmentStatus.Cancelled => "ملغي",
                eAppointmentStatus.CheckedIn => "تم تسجيل الوصول",
                eAppointmentStatus.Completed => "مكتمل",
                _ => "غير معروف"
            };
        }
    }
}
