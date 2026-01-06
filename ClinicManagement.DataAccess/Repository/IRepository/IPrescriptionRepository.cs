using ClinicManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository.IRepository
{
    public interface IPrescriptionRepository:IRepository<Prescription>
    {
        void Update (Prescription prescription);

        
    }
}
