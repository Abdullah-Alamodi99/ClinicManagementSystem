using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository.IRepository
{
    public interface IMedicalRecordRepository:IRepository<MedicalRecord>
    {
        void Update(MedicalRecord medicalRecord);
        Task<bool> IsMedicalRecordExistsAsync(int medicalRecordId);
        Task<bool> CanCreateMedicalRecordAsync(int appointmentId);
    }
}
