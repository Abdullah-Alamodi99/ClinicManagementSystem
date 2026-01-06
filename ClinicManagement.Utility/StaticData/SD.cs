using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Utility.StaticData
{
    public static class SD
    {
        public static short AppointmentDurationMinutes = 30;
        public static short hoursBeforeCancellationAllowed = 1;
        public static short hoursBeforeReschedulingAllowed = 6;

        public const string Role_Admin = "Admin";
        public const string Role_Doctor = "Doctor";
        public const string Role_Patient = "Patient";
        public const string Role_Nurse = "Nurse";
        public const string Create_Action = "Create";
        public const string Update_Action = "Update";
        public const string Cancel_Action = "Cancel";
        public const string Completed_Action = "Completed";
        public const string SoftDelete_Action = "Soft Delete";
        public const string HardDelete_Action = "Hard Delete";
        public const string UpdateVitalSign_Action = "Update Vital Sign";


        public const string All = "All";

        public const short Take = 6;

        public const short DaysToCheck = 14;
        public const short SlotDurationMinutes = 30;
    }
}
