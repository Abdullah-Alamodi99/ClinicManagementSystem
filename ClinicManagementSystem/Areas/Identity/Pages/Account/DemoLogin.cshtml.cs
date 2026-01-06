using ClinicManagement.DataAccess.DemoSeedData;
using ClinicManagement.Models;
using ClinicManagement.Models.ViewModels;
using ClinicManagement.Utility.Demo;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Resources;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace ClinicManagementSystem.Areas.Identity.Pages.Account
{
    public class DemoLoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly DemoModeSettings _demoMode;
        private readonly ILogger<DemoLoginModel> _logger;
        private readonly IStringLocalizer<Messages> _localizer;

        public DemoLoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IOptions<DemoModeSettings> demoMode,
            ILogger<DemoLoginModel> logger,
            IStringLocalizer<Messages> localizer)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _demoMode = demoMode.Value;
            _logger = logger;
            _localizer = localizer;
        }

        [BindProperty]
        public string DemoKey { get; set; } = string.Empty;

        public List<DemoUserVM> DemoAccounts { get; set; }= new();

        public IActionResult OnGet()
        {
            if (!_demoMode.Enabled)
            {
                return NotFound();
            }

            LoadDemoData();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            LoadDemoData();

            if (!_demoMode.Enabled)
                return NotFound();

            var demoAccount = DemoAccounts.FirstOrDefault(x => x.Key == DemoKey);

            if (demoAccount == null)
            {
                ModelState.AddModelError(string.Empty, _localizer["Invalid_Login"].Value);
                return Page();
            }

            var user = await _userManager.FindByNameAsync(demoAccount.UserName);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, _localizer["Invalid_Login"].Value);
                return Page();
            }

            // Sign-in WITHOUT password
            await _signInManager.SignInAsync(user, isPersistent: false);

            _logger.LogInformation("Demo user logged in: {User}", user.UserName);
            TempData["success"] = _localizer["Success_Login"].Value;

            return demoAccount.Role switch
            {
                SD.Role_Admin => RedirectToAction("Index", "Dashboard", new { area = "Admin" }),
                SD.Role_Doctor => RedirectToAction("Index", "Dashboard", new { area = "DoctorArea" }),
                SD.Role_Nurse => RedirectToAction("Index", "Home", new { area = "NurseArea" }),
                _ => RedirectToAction("Index", "Home", new { area = "PatientArea" })
            };
        }

        private void LoadDemoData()
        {
            DemoAccounts = DemoAccountsProvider.GetAccounts();
        }
    }
}
