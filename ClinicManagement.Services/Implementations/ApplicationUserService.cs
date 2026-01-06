using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class ApplicationUserService:IApplicationUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public ApplicationUserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<ApplicationUser?> GetUserByPersonIdAsync(int personId)
        {
            return await _userManager.Users
            .FirstOrDefaultAsync(u => u.PersonId == personId);
        }

        public async Task<string?> GetUserIdByPersonIdAsync(int personId)
        {
            var user = await _userManager.Users
                .Where(u => u.PersonId == personId)
                .Select(u => new { u.Id })
                .FirstOrDefaultAsync();

            return user?.Id;
        }
    }
}
