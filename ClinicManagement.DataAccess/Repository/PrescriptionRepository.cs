using ClinicManagement.DataAccess.Data;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository
{
    public class PrescriptionRepository:Repository<Prescription>, IPrescriptionRepository
    {
        private readonly ApplicationDbContext _db;

        public PrescriptionRepository(ApplicationDbContext db):base(db)
        {
            _db = db;
        }

        public void Update(Prescription prescription)
        {
            _db.Prescriptions.Update(prescription);
        }
    }
}
