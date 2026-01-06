using ClinicManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IApplicationUserService
    {
        Task<ApplicationUser?> GetUserByPersonIdAsync(int personId);
        Task<string?> GetUserIdByPersonIdAsync(int personId);
    }
}
