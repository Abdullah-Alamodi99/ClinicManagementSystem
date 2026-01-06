// ClinicManagementSystem\Areas\Identity\Pages\Account\Register.cshtml.cs
#nullable disable

using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using ClinicManagementSystem.Custom;
using ClinicManagementSystem.Resources;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace ClinicManagementSystem.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly IAccountService _accountService;
        private readonly IDepartmentService _departmentService;
        private readonly IStringLocalizer<Messages> _localizer;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
            IAccountService accountService,
            IDepartmentService departmentService,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            _accountService = accountService;
            _departmentService = departmentService;
            _localizer = localizer;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required(ErrorMessage = "أسم المستخدم مطلوب")]
            [Display(Name = "أسم المستخدم")]
            public string UserName { get; set; }

            [Required(ErrorMessage = "كلمة السر مطلوبة")]
            [StringLength(100, ErrorMessage = "يجب أن يكون {0} مكونًا من {2} حرف على الأقل و {1} حرف كحد أقصى.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "كلمة المرور وتأكيد كلمة المرور غير متطابقتان.")]
            public string ConfirmPassword { get; set; }

            public Person Person { get; set; }

            // Doctor props
            [RequiredIf("Role", "Doctor", ErrorMessage = "الرجاء أدخال رقم الترخيص الخاص بالدكتور")]
            public string DoctorLicenseNumber { get; set; }

            [RequiredIf("Role", "Doctor", ErrorMessage = "الرجاء أدخال التخصص الطبي")]
            public string DoctorSpecialty { get; set; }

            [RequiredIf("Role", "Doctor", ErrorMessage = "الرجاء أدخال عدد سنوات الخبرة ")]
            public int Experience { get; set; }

            [RequiredIf("Role", "Doctor", ErrorMessage = "الرجاء أدخال نبذة عن الطبيب")]
            public string DoctorAbout { get; set; }

            [RequiredIf("Role", "Doctor", ErrorMessage = "الرجاء أختيار القسم ")]
            public int DoctorDepartmentId { get; set; }

            // nurse props

            [RequiredIf("Role", "Nurse", ErrorMessage = "الرجاء أدخال رقم الترخيص الخاص بالممرض")]
            public string NurseLicenseNumber { get; set; }
            public string NurseSpecialty { get; set; }
            public string NurseAbout { get; set; }

            [RequiredIf("Role", "Nurse", ErrorMessage = "الرجاء أختيار القسم ")]
            public int NurseDepartmentId { get; set; }

            // Patient props
            public string? MedicalHistory { get; set; }

            public string? Role { get; set; }

            public IEnumerable<SelectListItem> RoleList { get; set; }
            public IEnumerable<SelectListItem> DepartmentList { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            var roleList = await GetRolesAsync();
            var departmentList = await _departmentService.GetAllDepartmentSelectListAsync();
            Input = new()
            {
                RoleList = roleList,
                DepartmentList = departmentList
            };
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (Input.Person == null)
            {
                ModelState.AddModelError(string.Empty, "معلومات الشخص مطلوبة");
            }

            if (!ModelState.IsValid)
            {
                Input.RoleList = await GetRolesAsync();
                Input.DepartmentList = await _departmentService.GetAllDepartmentSelectListAsync();
                return Page();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? null;

            var request = new RegisterRequest
            {
                UserName = Input.UserName,
                Email = Input.Email,
                Password = Input.Password,
                Role = Input.Role,
                Person = Input.Person,
                DoctorSpecialty = Input.DoctorSpecialty,
                DoctorLicenseNumber = Input.DoctorLicenseNumber,
                DoctorDepartmentId = Input.DoctorDepartmentId,
                Experience = Input.Experience,
                DoctorAbout = Input.DoctorAbout,
                NurseLicenseNumber = Input.NurseLicenseNumber,
                NurseSpecialty = Input.NurseSpecialty,
                NurseAbout = Input.NurseAbout,
                NurseDepartmentId = Input.NurseDepartmentId,
                MedicalHistory = Input.MedicalHistory,
                CreatedByUserId = userId
            };

            var result = await _accountService.RegisterAsync(request, HttpContext.RequestAborted);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors ?? Enumerable.Empty<string>())
                    ModelState.AddModelError(string.Empty, error);

                Input.RoleList = await GetRolesAsync();
                return Page();
            }

            _logger.LogInformation("User created a new account with password.");
            TempData["success"] = _localizer["Success_Registration"].Value;

            // Build confirmation link if token returned (service may return encoded token)
            if (!string.IsNullOrEmpty(result.EmailConfirmationToken) && !string.IsNullOrEmpty(result.UserId))
            {
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = result.UserId, code = result.EmailConfirmationToken, returnUrl = returnUrl },
                    protocol: Request.Scheme);

                // Optionally send email here if desired:
                // await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                //     $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
            }

            if (_userManager.Options.SignIn.RequireConfirmedAccount)
            {
                return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
            }

            // sign in created user unless admin is registering
            var createdUser = !string.IsNullOrEmpty(result.UserId) ? await _userManager.FindByIdAsync(result.UserId) : null;
            if (!User.IsInRole(SD.Role_Admin) && createdUser != null)
            {
                await _signInManager.SignInAsync(createdUser, isPersistent: false);
            }

            if (User.IsInRole(SD.Role_Admin))
            {
                if (Input.Role == SD.Role_Doctor)
                    return RedirectToAction("Index", "Doctor", new { area = "Admin" });

                else if(Input.Role == SD.Role_Nurse)
                    return RedirectToAction("Index", "Nurse", new { area = "Admin" });

                else if (Input.Role == SD.Role_Patient)
                    return RedirectToAction("Index", "Patient", new { area = "Admin" });
                else
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            // this is for normal user registration and he will be redirected to patient area
            return RedirectToAction("Index", "Home", new { area = "PatientArea" });
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }

        private async Task<List<SelectListItem>> GetRolesAsync()
        {
            return await _roleManager.Roles.Select(r => r.Name).Select(i => new SelectListItem
            {
                Text = i,
                Value = i
            }).ToListAsync();
        }
    }
}