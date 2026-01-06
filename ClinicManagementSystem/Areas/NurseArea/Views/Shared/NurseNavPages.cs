using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagementSystem.Areas.NurseArea.Views.Shared
{
    public static class NurseNavPages
    {
        public static string Dashboard => "Dashboard";
        public static string Patients => "Patients";
        public static string Doctors => "Doctors";
        public static string Appointments => "Appointments";
        public static string VitalSigns => "VitalSigns";
        public static string ManageAccount => "ManageAccount";

        public static string DashboardNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Dashboard);

        public static string PatientsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Patients);

        public static string DoctorsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Doctors);

        public static string AppointmentsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Appointments);

        public static string VitalSignsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, VitalSigns);


        public static string ManageAccountNavClass(ViewContext viewContext)
        {
            var activePage = FindActivePage(viewContext);

            var identityPages = new[]
            {
                "Manage", "Index", "ChangePassword",
                "Email", "PersonalData", "TwoFactorAuthentication",
                "Disable2fa", "DeletePersonalData"
            };

            if (identityPages.Any(p =>
                activePage.Equals(p, StringComparison.OrdinalIgnoreCase)))
            {
                return "active";
            }

            return string.Empty;
        }

        /// <summary>
        /// General page matching for regular MVC pages
        /// </summary>
        public static string PageNavClass(ViewContext viewContext, string page)
        {
            var activePage = FindActivePage(viewContext);

            return string.Equals(activePage, page, StringComparison.OrdinalIgnoreCase)
                ? "active"
                : string.Empty;
        }

        /// <summary>
        /// SAFE method to detect the active page in both MVC and Razor Pages.
        /// Avoids using DisplayName, which is unstable in deployment.
        /// </summary>
        private static string FindActivePage(ViewContext viewContext)
        {
            // If the view manually sets ViewData["ActivePage"]
            if (viewContext.ViewData["ActivePage"] is string ap && !string.IsNullOrEmpty(ap))
                return ap;

            // Try MVC Action Name
            var action = viewContext.RouteData.Values["action"]?.ToString();
            if (!string.IsNullOrEmpty(action))
                return action;

            // Try Razor Pages (Identity)
            if (viewContext.ActionDescriptor.RouteValues.TryGetValue("page", out var page) &&
                !string.IsNullOrEmpty(page))
            {
                return page.Split('/').Last();
            }

            return string.Empty;
        }
    }
}
