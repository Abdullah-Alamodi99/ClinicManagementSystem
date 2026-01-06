using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ClinicManagement.Utility.StaticData;
namespace ClinicManagement.Utility.Helpers
{
    public static class RoleHelpers
    {
        public static string GetAreaByRole(string role)
        {
            return role switch
            {
                SD.Role_Admin => "Admin",
                SD.Role_Doctor => "DoctorArea",
                SD.Role_Patient => "PatientArea",
                SD.Role_Nurse => "NurseArea",
                _ => string.Empty,
            };
        }
        public static string GetCurrentUserRole(ClaimsPrincipal user)
        {
            if (user == null)
                return string.Empty;

            else if (user.IsInRole(SD.Role_Admin))
                return SD.Role_Admin;

            else if (user.IsInRole(SD.Role_Doctor))
                return SD.Role_Doctor;

            else if (user.IsInRole(SD.Role_Patient))
                return SD.Role_Patient;
            else if (user.IsInRole(SD.Role_Nurse))
                return SD.Role_Nurse;
            else 
                return string.Empty;
        }
    }
}
