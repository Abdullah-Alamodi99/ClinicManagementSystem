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
    public class UserRepository:Repository<ApplicationUser>, IUserRepository
    {
        private readonly ApplicationDbContext _db;
        public UserRepository(ApplicationDbContext db):base(db)
        {
            _db = db;
        }
    }
}
