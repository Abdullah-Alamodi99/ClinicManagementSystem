namespace ClinicManagementSystem.Helpers
{
    public static class DateTimeExtensions
    {
        public static string ToRelativeTime(this DateTime dateTime)
        {
            var ts = DateTime.UtcNow - dateTime;

            if (ts.TotalSeconds < 60) return "الآن";
            if (ts.TotalMinutes < 60) return $"قبل {Math.Floor(ts.TotalMinutes)} دقيقة";
            if (ts.TotalHours < 24) return $"قبل {Math.Floor(ts.TotalHours)} ساعة";
            if (ts.TotalDays < 7) return $"قبل {Math.Floor(ts.TotalDays)} يوم";

            return dateTime.ToLocalTime().ToString("dd/MM/yyyy");
        }
    }
}
