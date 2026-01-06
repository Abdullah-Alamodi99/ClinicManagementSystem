using System;

namespace ClinicManagement.Models
{
 public class AppointmentAudit
 {
 public int Id { get; set; }
 public int AppointmentId { get; set; }
 // Removed navigation property / foreign key to allow audit records to persist even if appointment is deleted.

 public string Action { get; set; } = string.Empty; // e.g., "HardDelete", "SoftDelete", "Update"
 public string? PerformedByUserId { get; set; }
 public string? PerformedByRole { get; set; }
 public string? Reason { get; set; }
 public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
 }
}
