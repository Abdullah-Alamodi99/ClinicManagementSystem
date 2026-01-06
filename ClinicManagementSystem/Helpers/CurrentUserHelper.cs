using ClinicManagement.Utility.StaticData;

namespace ClinicManagementSystem.Helpers
{
    public static class CurrentUserHelper
    {
        public static string GetCurrentUserLayoutByRole(string role) => role switch
        {
            SD.Role_Admin => "~/Areas/Admin/Views/Shared/_Layout.cshtml",
            SD.Role_Doctor => "~/Areas/DoctorArea/Views/Shared/_Layout.cshtml",
            SD.Role_Patient => "~/Areas/PatientArea/Views/Shared/_Layout.cshtml",
            SD.Role_Nurse => "~/Areas/NurseArea/Views/Shared/_Layout.cshtml",
            _ => "_Layout",
        };

    }

}
