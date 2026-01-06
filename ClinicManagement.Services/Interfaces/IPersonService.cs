using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    
    public interface IPersonService
    {
        Task<Person> GetPersonByIdAsync(int personId);
        Task<bool> IsPersonActiveAsync(int personId);
    }
}
