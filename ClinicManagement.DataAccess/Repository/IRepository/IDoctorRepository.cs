using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository.IRepository
{
    public interface IDoctorRepository:IRepository<Doctor>
    {
        Task<bool> CreateAsync(Doctor doctor);
        void Update(Doctor doctor);

        Task<IEnumerable<DoctorCardDto>> GetDoctorsCardInfoAsync(Expression<Func<Doctor, bool>>? filter = null, int? skip = null, int? take = null);
        Task<IEnumerable<string>> GetAllSpecializationsAsync();
        Task<bool> isDoctorExistsByIdAsync(int doctorId);

    }
}
