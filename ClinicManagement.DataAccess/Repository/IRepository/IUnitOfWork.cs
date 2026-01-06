using ClinicManagement.DataAccess.Data;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        public IUserRepository Users { get; }
        public IPersonRepository People { get; }
        public IPatientRepository Patients { get; }
        public IDoctorRepository Doctors { get; }
        public INurseRepository Nurses { get; }
        public IAppointmentRepository Appointments { get; }
        public IMedicalRecordRepository MedicalRecords  { get; }
        public IPrescriptionRepository Prescriptions { get; }
        public IContactRepository Contacts { get; }
        public IAppointmentAuditRepository AppointmentAudits { get; }
        public INotificationRepository Notifications { get; }
        public IDepartmentRepository Departments { get; }
        public ApplicationDbContext Context { get; }

        IRepository<T> GetRepository<T>() where T : class;
        Task<bool> SaveAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<bool> IsLicenseNumberExistsAsync(string licenseNumber);
    }
}
