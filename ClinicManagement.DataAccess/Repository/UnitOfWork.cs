using ClinicManagement.DataAccess.Data;
using ClinicManagement.DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public IUserRepository Users { get; set; }
        public IPersonRepository People { get; set; }
        public IPatientRepository Patients { get; set; }
        public IDoctorRepository Doctors { get; set; }
        public INurseRepository Nurses { get; set; }
        public IAppointmentRepository Appointments { get; set; }
        public IMedicalRecordRepository MedicalRecords { get; set; }
        public IPrescriptionRepository Prescriptions { get; set; }
        public IContactRepository Contacts { get; set; }
        public IAppointmentAuditRepository AppointmentAudits  { get; set; }
        public INotificationRepository Notifications  { get; set; }
        public IDepartmentRepository Departments { get; set; }
        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Users = new UserRepository(db);
            People = new PersonRepository(db);
            Patients = new PatientRepository(db);
            Appointments = new AppointmentRepository(db);
            Doctors = new DoctorRepository(db);
            Nurses = new NurseRepository(db);
            MedicalRecords = new MedicalRecordRepository(db, Appointments);
            Prescriptions = new PrescriptionRepository(db);
            Contacts = new ContactRepository(db);
            AppointmentAudits = new AppointmentAuditRepository(db);
            Notifications = new NotificationRepository(db);
            Departments = new DepartmentRepository(db);
        }
        public ApplicationDbContext Context => _db;
        public async Task<bool> SaveAsync()
        {
            try
            {
                return await _db.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> IsLicenseNumberExistsAsync(string licenseNumber)
        {
            return await _db.Doctors.AnyAsync(d => d.LicenseNumber == licenseNumber)
                || await _db.Nurses.AnyAsync(n => n.LicenseNumber == licenseNumber);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _db.Database.BeginTransactionAsync();
        }

        public IRepository<T> GetRepository<T>() where T : class
        {
            return new Repository<T>(_db);
        }
    }
}
