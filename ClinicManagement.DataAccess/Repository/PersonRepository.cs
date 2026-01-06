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
    public class PersonRepository:Repository<Person>, IPersonRepository
    {
        private readonly ApplicationDbContext _db;

        public PersonRepository(ApplicationDbContext db):base(db)
        {
            _db = db;
        }

        public void DeleteImage(Person person)
        {
            person.ImageUrl = null;
            _db.Entry(person).Property(p => p.ImageUrl).IsModified = true;
        }

        public async Task<bool> IsPersonExistsByNationalNoAsync(string nationalNo)
        {
            return await _db.People.AnyAsync(p => p.NationalNo == nationalNo);
        }

        public void Update(Person person)
        {
            _db.People.Update(person);
        }
    }
}
