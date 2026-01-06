using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Implementations
{
    public class AppointmentDashboardService:IAppointmentDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AppointmentDashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AppointmentsChartVM> GetAppointmentsChartData(int? doctorId = null)
        {
            var todayUtc = DateTime.UtcNow.Date;
            var from = todayUtc.AddDays(-6);
            var to = todayUtc.AddDays(1);

            var grouped = await _unitOfWork.Appointments.GetAppointmentCountsByDateRangeAsync(from, to, doctorId: doctorId);

            var days = Enumerable.Range(0, 7).Select(i => from.AddDays(i)).ToList();
            var result = days.Select(d => new { Day = d.ToString("yyyy-MM-dd"), Count = grouped.FirstOrDefault(g => g.Date == d)?.Count ?? 0 }).ToList();

            return new AppointmentsChartVM
            {
                Days = result.Select(r => r.Day).ToList(),
                Counts = result.Select(r => r.Count).ToList()
            };
        }

        public async Task<DashboardStatsVM> GetDashboardStatsAsync()
        {
            return new DashboardStatsVM()
            {
                DoctorsCount = await _unitOfWork.Doctors.CountAsync(),
                PatientsCount = await _unitOfWork.Patients.CountAsync(),
                AppointmentsCount = await _unitOfWork.Appointments.CountAsync(a => !a.IsDeleted),
                MedicalRecordsCount = await _unitOfWork.MedicalRecords.CountAsync(),
                Prescriptions = await _unitOfWork.Prescriptions.CountAsync()
            };
        }
    }
}
