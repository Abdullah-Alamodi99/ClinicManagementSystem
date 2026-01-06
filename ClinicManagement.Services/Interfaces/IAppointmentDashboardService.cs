using ClinicManagement.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IAppointmentDashboardService
    {
        Task<DashboardStatsVM> GetDashboardStatsAsync();
        Task<AppointmentsChartVM> GetAppointmentsChartData(int? doctorId = null);
    }
}
