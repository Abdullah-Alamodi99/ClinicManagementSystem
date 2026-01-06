using ClinicManagement.Models.ViewModels;
using ClinicManagement.Utility.StaticData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Utility.Demo
{
    public class DemoAccountsProvider
    {
        public static List<DemoUserVM> GetAccounts() => new()
        {
            new()
            {
                Key = "admin",
                Role = SD.Role_Admin,
                UserName = "admin@demo",
                Password = "Admin@1234!",
                DisplayName = "مشرف النظام",
            },
            new()
            {
                Key = "doctor",
                Role = SD.Role_Doctor,
                UserName = "dr1@demo",
                Password = "Doctor@1234!",
                DisplayName = "طبيب",
            },
            new()
            {
                Key = "nurse",
                Role = SD.Role_Nurse,
                UserName = "nurse1@demo",
                Password = "Nurse@1234!",
                DisplayName = "ممرض",
            },
            new()
            {
                Key = "patient",
                Role = SD.Role_Patient,
                UserName = "patient1@demo",
                Password = "Patient@1234!",
                DisplayName = "مريض",
            }
        };
    }
}
