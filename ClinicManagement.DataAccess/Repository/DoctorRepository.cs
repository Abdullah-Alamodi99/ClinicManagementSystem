using ClinicManagement.DataAccess.Data;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.DataAccess.Repository
{
    public class DoctorRepository:Repository<Doctor>, IDoctorRepository
    {
        private readonly ApplicationDbContext _db;

        public DoctorRepository(ApplicationDbContext db) :base(db) 
        {
            _db = db;
        }

        public async Task<bool> CreateAsync(Doctor doctor)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var person = new Person
                {
                    Name = doctor.Name,
                    NationalNo = doctor.NationalNo,
                    DateOfBirth = doctor.DateOfBirth,
                    Gender = doctor.Gender,
                    PhoneNumber = doctor.PhoneNumber,
                    Email = doctor.Name,
                    Address = doctor.Name,
                    ImageUrl = doctor.ImageUrl
                };

                await _db.People.AddAsync(person);
                await _db.SaveChangesAsync();

                await _db.Doctors.AddAsync(doctor);
                await _db.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<IEnumerable<string>> GetAllSpecializationsAsync()
        {
            return await _db.Doctors.Select(d => d.Specialization)
                .Distinct().AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<DoctorCardDto>> GetDoctorsCardInfoAsync(Expression<Func<Doctor, bool>>? filter = null , int? skip = null, int? take = null)
        {
            var query = _db.Doctors.AsNoTracking();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if(skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if(take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return await query
                .Select(d => new DoctorCardDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Specialization = d.Specialization,
                    Experience = d.Experience,
                    About = d.About,
                    Address = d.Address ?? string.Empty,
                    Gender = d.Gender,
                    ImageUrl = d.ImageUrl
                })
                .ToListAsync();
        }

        public async Task<bool> isDoctorExistsByIdAsync(int doctorId)
        {
            if (doctorId == 0) return false;

            return await _db.Doctors.AnyAsync(d => d.Id ==  doctorId);
        }

        public void Update(Doctor doctor)
        {
            _db.Doctors.Update(doctor);
        }
    }
}
