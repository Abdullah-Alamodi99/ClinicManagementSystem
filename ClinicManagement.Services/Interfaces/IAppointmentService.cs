using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;

namespace ClinicManagement.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<Appointment> GetAppointmentByIdAsync(int appointmentId, bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false);
        Task<(bool Success, string? ErrorMessage)> CreateAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null);
        Task<(bool Success, string? ErrorMessage)> UpdateAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null, string actionName = "Update");
        Task<(bool Success, string? ErrorMessage)> SoftDeleteAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null);
        Task<(bool Success, string? ErrorMessage)> HardDeleteAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null);

        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
        Task<IEnumerable<AppointmentDto>> GetTodayAppointmentsAsync();
        Task<Dictionary<string, List<string>>> GetDoctorAvailabilityCalendarAsync(int doctorId);

        bool IsReschedulingAllowed(Appointment appointment);
        bool CanCancelAppointment(DateTime appointmentDateTime);
        Task<bool> ConfirmAsync(Appointment appointment);
        Task<bool> SetCompletedAsync(Appointment appointment);
        Task<(bool Success, string? ErrorMessage)> SetCheckedInAsync(Appointment appointment, string performedByUserId, string actionName);
        Task<(bool Success, string? ErrorMessage)> CancelAppointmentAsync(Appointment appointment, string performedByUserId, string? reason = null);
        Task<bool> IsAppointmentExistsAsync(int appointmentId);
        Task<bool> IsSlotTakenAsync(int doctorId, DateTime dateTime);
        Task<IEnumerable<DateTime>> GetBookedAppointmentsDateTimeAsync(int doctorId);
        Task<IEnumerable<AppointmentDto>> GetDoctorAppointmentsByIdAsync(int doctorId, Appointment.eAppointmentList listFilter = Appointment.eAppointmentList.All);
        Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsByPatientIdAsync(int patientId, Appointment.eAppointmentList list = Appointment.eAppointmentList.All);
        Task<IEnumerable<DateCountDto>> GetAppointmentCountsByDateRangeAsync(DateTime fromDateInclusive, DateTime toDateExclusive, int? doctorId = null, bool confirmedOnly = false);
        Task<IEnumerable<AppointmentAuditDto>> GetAppointmentAuditsAsync(int? appointmentId = null, DateTime? from = null, DateTime? to = null, string? action = null, int? skip = null, int? take = null);
        Task<AppointmentDetailsDto?> GetAppointmentDetailsByIdAsync(int appointmentId, bool ignoreQueryFilters = false);

        Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsWithDoctorAsync(int doctorId, int patientId);

        Task<List<int>> GetPatientDepartmentsAsync(int patientId);
        Task<int> CountAsync();

        // nurse related
        Task<IEnumerable<AppointmentDto?>> GetAppointmentsForNurseAsync(Nurse nurse, int? take = null);
        Task<IEnumerable<AppointmentDto?>> GetPatientAppointmentsForNurseAsync(Nurse nurse,int patientId, int? take = null);
        Task<IEnumerable<AppointmentDto?>> GetDoctorAppointmentsForNurseAsync(Nurse nurse,int doctorId, int? take = null);
        Task<IEnumerable<PatientDto?>> GetPatientsForNurseAsync(Nurse nurse, int? take = null);
    }
}
