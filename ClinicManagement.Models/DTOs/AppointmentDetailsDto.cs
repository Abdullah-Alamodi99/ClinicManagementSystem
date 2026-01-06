using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models.DTOs
{
    public class AppointmentDetailsDto
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }

        public byte Status { get; set; }

        public PatientDetailsDto Patient { get; set; }
        public DoctorDetailsDto Doctor { get; set; }

        // From Appointment entity (audit & reason)
        public string? CreatedByUserId { get; set; }
        public string? CreatedByRole { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UpdatedByUserId { get; set; }
        public string? ModifiedByRole { get; set; }
        public DateTime? ModifiedAt { get; set; }

        // Optional administrative reason (cancellation/reschedule)
        public string? ActionReason { get; set; }
        public bool IsDeleted { get; set; }

        public int MedicalRecordId { get; set; } = 0;
    }
}
