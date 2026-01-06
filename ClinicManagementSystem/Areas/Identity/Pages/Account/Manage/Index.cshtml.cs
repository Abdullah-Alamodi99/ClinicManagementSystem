// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagementSystem.Areas.Identity.Pages.Account.Manage
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly INurseService _nurseService;

        public IndexModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, IUnitOfWork unitOfWork,
            IAccountService accountService, 
            IPatientService patientService, 
            IDoctorService doctorService,
            INurseService nurseService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _patientService = patientService;
            _doctorService = doctorService;
            _nurseService = nurseService;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string Username { get; set; }

        public PatientDetailsDto patient { get; set; }
        public DoctorDetailsDto doctor { get; set; }
        public NurseCardDto nurse { get; set; }

        public string Role { get; set; }
        public string UnsupportedRoleMessage { get; set; }

        [BindProperty]
        public string SelectedUserId { get; set; }
        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string StatusMessage { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Phone]
            [Display(Name = "Phone number")]
            public string PhoneNumber { get; set; }
        }

        private async Task LoadAsync(ApplicationUser user)
        {
            var userName = await _userManager.GetUserNameAsync(user);
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

            Username = userName;

            Input = new InputModel
            {
                PhoneNumber = phoneNumber
            };
        }

        public async Task<IActionResult> OnGetAsync(string userId = null)
        {
            SelectedUserId = !string.IsNullOrEmpty(userId) && User.IsInRole(SD.Role_Admin) ? userId : null;
            ViewData["SelectedUserId"] = SelectedUserId;

            var user = string.IsNullOrEmpty(SelectedUserId)
                    ? await _userManager.GetUserAsync(User)
                    : await _userManager.FindByIdAsync(SelectedUserId);


            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            if (User.IsInRole(SD.Role_Doctor))
            {
                Role = SD.Role_Doctor;
                doctor = await _doctorService.GetDoctorDetailsByIdAsync(user.PersonId.Value);
            }
            else if (User.IsInRole(SD.Role_Patient))
            {
                Role = SD.Role_Patient;
                patient = await _patientService.GetPatientDetailsByIdAsync(user.PersonId.Value);
            }
            else if (User.IsInRole(SD.Role_Nurse))
            {
                Role = SD.Role_Nurse;
                nurse = await _nurseService.GetCardByIdAsync(user.PersonId.Value);
            }
            else if(User.IsInRole(SD.Role_Admin))
            {
                Role = SD.Role_Admin;
            }
            else
            {
                UnsupportedRoleMessage = "لا يمكنك عرض بيانات الحساب لأن دورك غير مدعوم حاليًا.";
            }

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = string.IsNullOrEmpty(SelectedUserId)
                    ? await _userManager.GetUserAsync(User)
                    : await _userManager.FindByIdAsync(SelectedUserId);

            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
            if (Input.PhoneNumber != phoneNumber)
            {
                var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
                if (!setPhoneResult.Succeeded)
                {
                    StatusMessage = "Unexpected error when trying to set phone number.";
                    return RedirectToPage();
                }
            }
            if (!User.IsInRole(SD.Role_Admin))
            {
                await _signInManager.RefreshSignInAsync(user);
            }

            StatusMessage = "Your profile has been updated";
            return RedirectToPage(new { userId = SelectedUserId });
        }
    }
}
