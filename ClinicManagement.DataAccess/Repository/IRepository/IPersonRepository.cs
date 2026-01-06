using ClinicManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository.IRepository
{
    public interface IPersonRepository:IRepository<Person>
    {
        void Update(Person person);

        Task<bool> IsPersonExistsByNationalNoAsync(string nationalNo);

        void DeleteImage(Person person);
    }
}
