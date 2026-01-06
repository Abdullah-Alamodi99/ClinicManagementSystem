using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    public class ValidateLoggedInUserController : Controller
    {
        protected readonly IAccountService _accountService;
        public ValidateLoggedInUserController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        protected async Task<(T? user, IActionResult? error)> ValidateLoggedInUserAsync<T>(object expectedUserId)
            where T : class
        {
            var (error, currentUser) = await _accountService.GetCurrentUserAsync<T>();
            if (error != null) return (null, error);
            if (currentUser == null) return (null, NotFound());

            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty == null)
                return (null, Forbid());

            var userId = idProperty.GetValue(currentUser);

            if (userId == null)
                return (null, Forbid());

            if (!userId.ToString()!.Equals(expectedUserId.ToString()))
                return (null, Forbid());

            return (currentUser, null);
        }
    }
}
