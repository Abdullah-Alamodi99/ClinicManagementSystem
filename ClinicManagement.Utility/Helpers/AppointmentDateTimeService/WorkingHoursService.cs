using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Utility.Helpers.AppointmentDateTimeService
{
    public class DoctorSchedule
    {
        public DayOfWeek Day { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }

        public static List<DoctorSchedule> schedule() {
            return new List<DoctorSchedule>
            {
                new() { Day = DayOfWeek.Sunday, Start = TimeSpan.FromHours(8), End = TimeSpan.FromHours(16) },
                new() { Day = DayOfWeek.Monday, Start = TimeSpan.FromHours(8), End = TimeSpan.FromHours(16) },
                new() { Day = DayOfWeek.Tuesday, Start = TimeSpan.FromHours(8), End = TimeSpan.FromHours(16) },
                new() { Day = DayOfWeek.Wednesday, Start = TimeSpan.FromHours(8), End = TimeSpan.FromHours(16) },
                new() { Day = DayOfWeek.Thursday, Start = TimeSpan.FromHours(8), End = TimeSpan.FromHours(16) }
            };
        }

    }
}
