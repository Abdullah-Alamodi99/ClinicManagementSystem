using System;

namespace ClinicManagement.Models.DTOs
{
 public class AppointmentAuditDto
 {
 public int Id { get; set; }
 public int AppointmentId { get; set; }
 public string Action { get; set; } = string.Empty;
 public string? PerformedByUserId { get; set; }
 public string? PerformedByRole { get; set; }
 public string? PerformedByName { get; set; }
 public string? Reason { get; set; }
 public DateTime PerformedAt { get; set; }
 }
}
