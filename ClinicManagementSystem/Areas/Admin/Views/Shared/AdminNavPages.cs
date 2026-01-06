using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagementSystem.Areas.Admin.Views.Shared
{
    public class AdminNavPages
    {
        public static string Dashboard => "Dashboard";
        public static string Doctors => "Doctors";
        public static string Patients => "Patients";
        public static string Nurses => "Nurses";
        public static string Appointments => "Appointments";
        public static string MedicalRecords => "MedicalRecords";
        public static string Prescriptions => "Prescriptions";
        public static string AppointmentAudits => "AppointmentAudits";
        public static string Contacts => "Contacts";
        public static string Accountants => "Accountants";
        public static string Receptionists => "Receptionists";
        public static string Pharmacists => "Pharmacists";
        public static string ManageAccount => "ManageAccount";

        public static string DashboardNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Dashboard);

        public static string DoctorsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Doctors);

        public static string PatientsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Patients);

        public static string NursesNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Nurses);

        public static string AppointmentsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Appointments);

        public static string MedicalRecordsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, MedicalRecords);

        public static string PrescriptionsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, Prescriptions);

        public static string AppointmentAuditsNavClass(ViewContext viewContext) =>
            PageNavClass(viewContext, AppointmentAudits);

        public static string ContactsNavClass(ViewContext viewContext) =>
           PageNavClass(viewContext, Contacts);

        public static string AccountantsNavClass(ViewContext viewContext) =>
           PageNavClass(viewContext, Accountants);

        public static string ReceptionistsNavClass(ViewContext viewContext) =>
           PageNavClass(viewContext, Receptionists);

        public static string PharmacistsNavClass(ViewContext viewContext) =>
           PageNavClass(viewContext, Pharmacists);

        /// <summary>
        /// Special handler for Identity "Manage Account" pages
        /// </summary>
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
