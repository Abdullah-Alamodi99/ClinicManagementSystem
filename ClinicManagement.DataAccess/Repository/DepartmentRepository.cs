using ClinicManagement.DataAccess.Data;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository
{
    public class DepartmentRepository:Repository<Department>, IDepartmentRepository
    {
        private readonly ApplicationDbContext _db;
        public DepartmentRepository(ApplicationDbContext db):base(db)
        {
            _db = db;
        }
    }
}
