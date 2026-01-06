using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.ViewComponents
{
    public class ProfileImageViewComponent: ViewComponent
    {
        private readonly IPersonService _personService;
        private readonly UserManager<ApplicationUser> _userManager;
        public ProfileImageViewComponent(IPersonService personService, 
            UserManager<ApplicationUser> userManager)
        {
            _personService = personService;
            _userManager = userManager;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null || user.PersonId == null)
                return View("Default", "/images/profile/profile.webp");

            var person = await _personService.GetPersonByIdAsync(user.PersonId.Value);

            if(person == null || string.IsNullOrEmpty(person.ImageUrl))
                return View("Default", "/images/profile/profile.webp");

            string imageUrl = GetFullPathByCurrentUserRole(person.ImageUrl);

            return View("Default", imageUrl);
        }

        private string GetFullPathByCurrentUserRole(string imageUrl)
        {
            if (User.IsInRole(SD.Role_Admin)) return $"/images/admin/{imageUrl}";
            else if (User.IsInRole(SD.Role_Doctor)) return $"/images/doctors/{imageUrl}";
            else if (User.IsInRole(SD.Role_Patient)) return $"/images/patients/{imageUrl}";
            else return "/images/profile/profile.webp";
        }
    }
}
