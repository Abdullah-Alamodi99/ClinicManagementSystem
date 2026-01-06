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
    public class NurseRepository:Repository<Nurse>, INurseRepository
    {
        private readonly ApplicationDbContext _db;
        public NurseRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Nurse nurse)
        {
            _db.Nurses.Update(nurse);
        }
    }
}
