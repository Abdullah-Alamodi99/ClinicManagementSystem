using ClinicManagement.DataAccess.Data;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ClinicManagement.DataAccess.Repository
{
    public class MedicalRecordRepository:Repository<MedicalRecord>, IMedicalRecordRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IAppointmentRepository _appointments;

        public MedicalRecordRepository(ApplicationDbContext db, IAppointmentRepository appointments) :base(db)
        {
            _db = db;
            _appointments = appointments;
        }

        public void Update(MedicalRecord medicalRecord)
        {
            _db.MedicalRecords.Update(medicalRecord);
        }

        public async Task<bool> IsMedicalRecordExistsAsync(int medicalRecordId)
        {
            if (medicalRecordId <= 0) return false;
            
            return await _db.MedicalRecords.AnyAsync(p => p.Id == medicalRecordId);
        }

        public async Task<bool> CanCreateMedicalRecordAsync(int appointmentId)
        {
            return !await _db.MedicalRecords.AnyAsync(md => md.AppointmentId == appointmentId);
        }
    }
}
