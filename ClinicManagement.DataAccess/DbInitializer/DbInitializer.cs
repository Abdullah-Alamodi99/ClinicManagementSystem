using ClinicManagement.DataAccess.Data;
using ClinicManagement.Models;
using ClinicManagement.Utility.Settings;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace ClinicManagement.DataAccess.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;
        private readonly ILogger<IDbInitializer> _logger;
        private readonly AdminSeedSettings _settings;
        public DbInitializer(UserManager<ApplicationUser> userManger, RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db, ILogger<IDbInitializer> logger, IOptions<AdminSeedSettings> options)
        {
            _userManager = userManger;
            _roleManager = roleManager;
            _db = db;
            _logger = logger;
            _settings = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }
        public async Task Initialize()
        {
            //It first checks if there are any pending migrations that need to be applied.
            //If there are, it applies the migrations using _db.Database.Migrate()
            try
            {
                if (_db.Database.GetPendingMigrations().Count() > 0)
                {
                    await _db.Database.MigrateAsync();
                    _logger.LogInformation("Database migrations applied successfully.");
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError($"Database migration failed: {ex.Message}");
                return; // Exit early if migration fails
            }

            // create roles if they are not created
            if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
            {
                
                var transaction = await _db.Database.BeginTransactionAsync();

                try
                {
                    await _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin));
                    await _roleManager.CreateAsync(new IdentityRole(SD.Role_Doctor));
                    await _roleManager.CreateAsync(new IdentityRole(SD.Role_Patient));
                    await _roleManager.CreateAsync(new IdentityRole(SD.Role_Nurse));

                    var person = new Person
                    {
                        Name = "Abdullah",
                        NationalNo = "n123",
                        Gender = 'm',
                        PhoneNumber = "5994324532",
                        Address = "Saudi Arabia-Riyadh",
                        ImageUrl = null,
                        DateOfBirth = new DateTime(1999, 1, 2),
                    };

                    await _db.People.AddAsync(person);
                    await _db.SaveChangesAsync();

                    var adminUserName = _settings.UserName;
                    var adminPassword = _settings.Password;

                    if (string.IsNullOrEmpty(adminUserName) || string.IsNullOrEmpty(adminPassword))
                    {
                        _logger.LogError("Admin username or password is not configured properly.");
                        await transaction.RollbackAsync();
                        return;
                    }

                    var user = new ApplicationUser
                    {
                        UserName = adminUserName,
                        Email = "admin@abdullah.com",
                        PersonId = person.Id,
                    };

                    var createResult = await _userManager.CreateAsync(user, adminPassword);

                    if (!createResult.Succeeded)
                    {
                        _logger.LogError("Failed to create default admin user.");
                        await transaction.RollbackAsync();
                        return;
                    }
                    var userIdCalimResult = await _userManager.AddClaimsAsync(
                        user, new[] { new Claim("userId", user.Id), 
                            new Claim("PersonId", user.PersonId.Value.ToString()) });

                    if (!userIdCalimResult.Succeeded)
                    {
                        _logger.LogError("Failed to create claims for admin user.");
                        await _userManager.DeleteAsync(user!);
                        await transaction.RollbackAsync();
                        return;
                    }

                    await transaction.CommitAsync();

                    await _userManager.AddToRoleAsync(user, SD.Role_Admin);

                    _logger.LogInformation("Admin user created and assigned to Admin role.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError($"An error occurred during seeding admin user: {ex.Message}");
                }

            }
            return;
        }
    }
}
