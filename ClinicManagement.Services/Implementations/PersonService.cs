using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class PersonService : IPersonService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PersonService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Person> GetPersonByIdAsync(int personId)
        {
            return await _unitOfWork.People.GetAsync(p => p.Id == personId);
        }
        public async Task<bool> IsPersonActiveAsync(int personId)
        {
            return await _unitOfWork.People.AnyAsync(p => p.Id == personId && p.IsActive);
        }
    }
}
