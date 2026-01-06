using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ClinicManagementSystem.Areas.VisitorArea.Controllers
{
    [Area("VisitorArea")]
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IStringLocalizer<Messages> _localizer;
        public ContactController(IContactService contactService, IStringLocalizer<Messages> localizer)
        {
            _contactService = contactService;
            _localizer = localizer;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = _localizer["Error_ModelStateInvalid"].Value;
                return RedirectToAction("Index", "Home");
            }

            var result = await _contactService.CreateContactAsync(contact);

            if (result.Success)
            {
                TempData["success"] = _localizer["Success_Contact_Message"].Value;
            }
            else
            {
                TempData["error"] = _localizer[result.ErrorMessage ?? "Error_Contact_Message"].Value;
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
