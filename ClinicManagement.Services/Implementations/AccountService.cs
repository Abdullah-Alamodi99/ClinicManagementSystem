using Azure.Core;
using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System;
using System.Numerics;
using System.Security.Claims;
using System.Threading.Tasks.Dataflow;

namespace ClinicManagement.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly ILogger<AccountService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly INotificationService _notificationService;

        public AccountService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IUserStore<ApplicationUser> userStore,
            ILogger<AccountService> logger,
            IHttpContextAccessor httpContextAccessor,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _notificationService = notificationService;
        }

        private ClaimsPrincipal? CurrentUser => _httpContextAccessor.HttpContext?.User;
        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
                throw new NotSupportedException("UserManager does not support email.");
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }

        public async Task<RegisterResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            // check duplicate national number early
            if (await _unitOfWork.People.IsPersonExistsByNationalNoAsync(request.Person.NationalNo))
            {
                return new RegisterResult
                {
                    Succeeded = false,
                    Errors = new[] { "Person with the same national number already exists." }
                };
            }

            await using IDbContextTransaction transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if(await _unitOfWork.IsLicenseNumberExistsAsync(request.DoctorLicenseNumber) 
                    || await _unitOfWork.IsLicenseNumberExistsAsync(request.NurseLicenseNumber))
                {
                    return new RegisterResult
                    {
                        Succeeded = false,
                        Errors = new[] { "License number already exists." }
                    };
                }

                // create Person (Doctor or Patient)
                Person personEntity;

                if(!string.IsNullOrEmpty(request.Role) && request.Role == SD.Role_Admin)
                {
                    personEntity = new Person
                    {
                        Name = request.Person.Name,
                        NationalNo = request.Person.NationalNo,
                        DateOfBirth = request.Person.DateOfBirth,
                        Gender = request.Person.Gender,
                        PhoneNumber = request.Person.PhoneNumber,
                        Email = request.Person.Email,
                        Address = request.Person.Address,
                        CreatedAt = DateTime.UtcNow,
                        CreatedByUserId = request.CreatedByUserId
                    };
                    await _unitOfWork.People.AddAsync(personEntity);
                }

                else if (!string.IsNullOrEmpty(request.Role) && request.Role == SD.Role_Doctor)
                {
                    personEntity = new Doctor
                    {
                        Name = request.Person.Name,
                        NationalNo = request.Person.NationalNo,
                        DateOfBirth = request.Person.DateOfBirth,
                        Gender = request.Person.Gender,
                        PhoneNumber = request.Person.PhoneNumber,
                        Email = request.Person.Email,
                        Address = request.Person.Address,
                        LicenseNumber = request.DoctorLicenseNumber,
                        Specialization = request.DoctorSpecialty,
                        About = request.DoctorAbout ?? string.Empty,
                        Experience = request.Experience ?? 0,
                        CreatedByUserId = request.CreatedByUserId,
                        DepartmentId = request.DoctorDepartmentId
                    };
                    await _unitOfWork.Doctors.AddAsync((Doctor)personEntity);
                }

                else if (!string.IsNullOrEmpty(request.Role) && request.Role == SD.Role_Nurse)
                {
                    personEntity = new Nurse
                    {
                        Name = request.Person.Name,
                        NationalNo = request.Person.NationalNo,
                        DateOfBirth = request.Person.DateOfBirth,
                        Gender = request.Person.Gender,
                        PhoneNumber = request.Person.PhoneNumber,
                        Email = request.Person.Email,
                        Address = request.Person.Address,
                        LicenseNumber = request.NurseLicenseNumber,
                        Specialty = request.NurseSpecialty ?? null,
                        CreatedByUserId = request.CreatedByUserId,
                        DepartmentId = request.NurseDepartmentId
                    };
                    await _unitOfWork.Nurses.AddAsync((Nurse)personEntity);
                }

                else
                {
                    personEntity = new Patient
                    {
                        Name = request.Person.Name,
                        NationalNo = request.Person.NationalNo,
                        DateOfBirth = request.Person.DateOfBirth,
                        Gender = request.Person.Gender,
                        PhoneNumber = request.Person.PhoneNumber,
                        Email = request.Person.Email,
                        Address = request.Person.Address,
                        MedicalHistory = request.MedicalHistory,
                        CreatedByUserId = request.CreatedByUserId
                    };
                    await _unitOfWork.Patients.AddAsync((Patient)personEntity);
                }

                if (!await _unitOfWork.SaveAsync())
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return new RegisterResult { Succeeded = false, Errors = new[] { "Failed to save person." } };
                }

                // create identity user
                var user = Activator.CreateInstance<ApplicationUser>();
                await _userStore.SetUserNameAsync(user!, request.UserName, cancellationToken);
                await _emailStore.SetEmailAsync(user!, request.Email, cancellationToken);

                // admins users is optional to have person id
                user!.PersonId = personEntity != null ? personEntity.Id : null;

                var createResult = await _userManager.CreateAsync(user!, request.Password);
                if (!createResult.Succeeded)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return new RegisterResult { Succeeded = false, Errors = createResult.Errors.Select(e => e.Description) };
                }

                // ensure role
                var role = !string.IsNullOrEmpty(request.Role) ? request.Role : SD.Role_Patient;
                var addRoleResult = await _userManager.AddToRoleAsync(user!, role);
                if (!addRoleResult.Succeeded)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    await _userManager.DeleteAsync(user!);
                    return new RegisterResult { Succeeded = false, Errors = addRoleResult.Errors.Select(e => e.Description) };
                }
                var addPersonIdClaimResult = await _userManager.AddClaimAsync(user, new Claim("PersonId", user!.PersonId!.Value.ToString()));
                if (!addPersonIdClaimResult.Succeeded)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    await _userManager.DeleteAsync(user!);
                    return new RegisterResult { Succeeded = false, Errors = addPersonIdClaimResult.Errors.Select(e => e.Description) };
                }
                // generate email confirmation token
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user!);
                var encodedToken = System.Web.HttpUtility.UrlEncode(token);

                await SendNotificationToUserAsync(personEntity!, role, request.UserName);

                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("New user created: {UserName}, PersonId: {PersonId}", request.UserName, personEntity.Id);

                return new RegisterResult
                {
                    Succeeded = true,
                    UserId = await _userManager.GetUserIdAsync(user!),
                    EmailConfirmationToken = encodedToken
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterAsync failed");
                try { await transaction.RollbackAsync(cancellationToken); } catch { }
                return new RegisterResult { Succeeded = false, Errors = new[] { "An unexpected error occurred during registration." } };
            }
        }

        public async Task<(IActionResult? errorResult, T? entity)> GetCurrentUserAsync<T>() where T : class
        {
            var user = CurrentUser;
            if (user == null)
            {
                _logger.LogWarning("No active HttpContext or ClaimsPrincipal found.");
                return (new UnauthorizedResult(), null);
            }

            var appUser = await _userManager.GetUserAsync(user);
            if (appUser == null)
            {
                _logger.LogWarning("No ApplicationUser found for current ClaimsPrincipal.");
                return (new UnauthorizedResult(), null);
            }

            if (!appUser.PersonId.HasValue)
            {
                _logger.LogInformation("ApplicationUser {UserId} is not linked to a Person (likely Admin).", appUser.Id);
                return typeof(T) == typeof(ApplicationUser)
                    ? (null, appUser as T)
                    : (new ForbidResult(), null);
            }

            var personId = appUser.PersonId.Value;
            try
            {
                var repo = _unitOfWork.GetRepository<T>();

                // Assumes derived types use same PK name "Id" as Person
                var entity = await repo.GetAsync(e => EF.Property<int>(e, "Id") == personId, asNoTracking:false);

                if (entity == null)
                {
                    _logger.LogWarning("Entity of type {EntityType} not found for PersonId {PersonId}", typeof(T).Name, personId);
                    return (new ForbidResult(), null);
                }

                return (null, entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving current user entity for ApplicationUserId {UserId}", appUser.Id);
                return (new StatusCodeResult(StatusCodes.Status500InternalServerError), null);
            }
        }


        private async Task SendNotificationToUserAsync(Person person, string role, string userName)
        {
            string title = $"مرحبا {person.Name}. تم إنشاء حسابك بنجاح";
            string body = $"تم إنشاء حسابك في نظام إدارة العيادة بنجاح. اسم المستخدم الخاص بك هو: {userName}";
            string userUrl = role switch
            {
                SD.Role_Doctor => $"/DoctorArea/Doctor/Details",
                SD.Role_Patient => $"/PatientArea/Patient/Details",
                SD.Role_Nurse => $"/NurseArea/Nurse/Details",
                _ => "#"
            };

            // Send notification to the user
            await _notificationService.CreateForUsersAsync(
                new[] { person.Id },
                title,
                body,
                url: userUrl
            );

            // Notify admins
            string titleForAdmin = role switch
            {
                SD.Role_Doctor => "تم إضافة الدكتور بنجاح",
                SD.Role_Patient => "مريض جديد",
                SD.Role_Nurse => "تم إضافة الممرض بنجاح",
                _ => "مستخدم جديد"
            };

            string bodyForAdmin = role switch
            {
                SD.Role_Doctor => $"تم إضافة الطبيب {person.Name} إلى النظام ويمكنه الآن تسجيل الدخول وإدارة مواعيده.",
                SD.Role_Patient => $"تم تسجيل المريض {person.Name} في النظام.",
                SD.Role_Nurse => $"تم إضافة الممرض {person.Name} إلى النظام.",
                _ => $"تم إضافة المستخدم {person.Name} إلى النظام."
            };

            string urlForAdmin = role switch
            {
                SD.Role_Doctor => $"/Admin/Doctor/Details/{person.Id}",
                SD.Role_Patient => $"/Admin/Patient/Details/{person.Id}",
                SD.Role_Nurse => $"/Admin/Nurse/Details/{person.Id}",
                _ => "#"
            };

            await _notificationService.CreateForUsersAsync(
                Enumerable.Empty<int>(),
                titleForAdmin,
                bodyForAdmin,
                urlForAdmin,
                notifyAdmins: true
            );
        }

    }
}