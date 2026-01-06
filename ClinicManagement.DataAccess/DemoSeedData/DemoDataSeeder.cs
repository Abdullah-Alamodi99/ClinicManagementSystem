using ClinicManagement.DataAccess.Data;
using ClinicManagement.Models;
using ClinicManagement.Utility.StaticData;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ClinicManagement.DataAccess.DemoSeedData
{
    public class DemoDataSeeder : IDemoDataSeeder
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<DemoDataSeeder> _logger;

        public DemoDataSeeder(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<DemoDataSeeder> logger)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            _logger.LogInformation("=== Demo Seeding Started ===");

            await SeedRolesAsync();
            var departments = await GetDepartmentsAsync();
            await SeedUsersAndPersonsAsync(departments);
            await SeedAppointmentsAsync();
            await SeedMedicalRecordsAsync();
            await SeedPrescriptionsAsync();
            await SeedContactMessagesAsync();

            _logger.LogInformation("=== Demo Seeding Finished ===");
        }

        // ------------------------------------------------------
        // 1. ROLES
        // ------------------------------------------------------
        private async Task SeedRolesAsync()
        {
            var roles = new[] { SD.Role_Admin, SD.Role_Doctor, SD.Role_Nurse, SD.Role_Patient };

            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                    _logger.LogInformation("Created role {role}", role);
                }
            }
        }

        // ------------------------------------------------------
        // 2. DEPARTMENTS
        // ------------------------------------------------------
        private async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _db.Departments.Take(3).ToListAsync();
        }

        // ------------------------------------------------------
        // 3. USERS + PERSON ENTITIES
        // ------------------------------------------------------
        private async Task SeedUsersAndPersonsAsync(List<Department> depts)
        {
            var users = GetDemoUsers();

            int deptIndex = 0;

            foreach (var u in users)
            {
                var appUser = await EnsureUserAsync(u.UserName, u.Password, u.Role);
                if (appUser == null) continue;

                if (!appUser.PersonId.HasValue)
                {
                    var person = await EnsurePersonAsync(u);
                    if (person != null)
                    {
                        appUser.PersonId = person.Id;
                        await _userManager.UpdateAsync(appUser);
                        await _userManager.AddClaimAsync(appUser, new Claim("PersonId", appUser!.PersonId!.Value.ToString()));
                    }

                    deptIndex++;
                }
            }
        }

        private async Task<ApplicationUser?> EnsureUserAsync(string userName, string password, string role)
        {
            var existing = await _userManager.FindByNameAsync(userName);
            if (existing != null)
                return existing;

            var user = new ApplicationUser
            {
                UserName = userName,
                EmailConfirmed = true
            };

            var res = await _userManager.CreateAsync(user, password);
            if (!res.Succeeded)
                throw new Exception($"Failed to create user {userName}: {string.Join(',', res.Errors.Select(e => e.Description))}");

            await _userManager.AddToRoleAsync(user, role);

            _logger.LogInformation("Created user {userName} with role {role}", userName, role);
            return user;
        }

        private async Task<Person?> EnsurePersonAsync(DemoUser demoUser)
        {
            Person? person = null;
            switch (demoUser.Role)
            {
                case SD.Role_Doctor:
                    person = new Doctor
                    {
                        Name = demoUser.Name,
                        NationalNo = demoUser.NationalNo!,
                        Gender = demoUser.Gender,
                        PhoneNumber = demoUser.PhoneNumber!,
                        DateOfBirth = demoUser.DateOfBirth,
                        Address = demoUser.Address,
                        LicenseNumber = demoUser.LicenseNumber!,
                        Specialization = demoUser.Specialty!,
                        Experience = demoUser.Experience,
                        About = demoUser.About!,
                        DepartmentId = demoUser.DepartmentId
                    };
                    _db.Doctors.Add((Doctor)person);
                    break;

                case SD.Role_Nurse:
                    person = new Nurse
                    {
                        Name = demoUser.Name,
                        NationalNo = demoUser.NationalNo!,
                        Gender = demoUser.Gender,
                        PhoneNumber = demoUser.PhoneNumber!,
                        DateOfBirth = demoUser.DateOfBirth,
                        Address = demoUser.Address,
                        LicenseNumber = demoUser.LicenseNumber!,
                        Specialty = demoUser.Specialty!,
                        About = demoUser.About!,
                        DepartmentId = demoUser.DepartmentId
                    };
                    _db.Nurses.Add((Nurse)person);
                    break;

                case SD.Role_Patient:
                    person = new Patient
                    {
                        Name = demoUser.Name,
                        NationalNo = demoUser.NationalNo!,
                        Gender = demoUser.Gender,
                        PhoneNumber = demoUser.PhoneNumber!,
                        DateOfBirth = new DateTime(1990, 1, 1),
                        Address = demoUser.Address,
                        MedicalHistory = demoUser.MedicalHistory
                    };
                    _db.Patients.Add((Patient)person);
                    break;
            }

            if (person == null) return null;

            await _db.SaveChangesAsync();

            return person;
        }

        private string RandomId(int len = 8) =>
            Guid.NewGuid().ToString("N").Substring(0, len);
        private string GetSpecializationByDepartmentId(int deptId)
        {
            var specs = new Dictionary<int, string>()
            {
                { 1, "طبيب باطني" },
                { 2, "طبيب أطفال" },
                { 3, "طبيب أمراض القلب" },
                { 4, "طبيب عظام" },
                { 5, "طبيبة نساء وولادة" },
                { 6, "طبيب جلدية" },
                { 7, "طبيب أنف وأذن وحنجرة" },
                { 8, "طبيب عيون" },
            };
            return specs[deptId];
        }

        private List<DemoUser> GetDemoUsers()
        {
            return new List<DemoUser>
            {
                // Admin
                new DemoUser
                {
                    UserName = "admin@demo",
                    Password = "Admin@1234!",
                    Role = SD.Role_Admin,
                    Name = "عبدالله محمد",
                    Gender = 'm',
                    PhoneNumber = "500000000",
                },

                // Doctors
                new DemoUser
                {
                    UserName = "dr1@demo",
                    Password = "Doctor@1234!",
                    Role = SD.Role_Doctor,
                    Name = "محمد عبدالله",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'm',
                    PhoneNumber = "511111111",
                    DateOfBirth = new DateTime(1980, 1, 1),
                    DepartmentId = 1,
                    Address = "مستوصف عيادتي الحديثة",
                    About = "خبرة 10 سنوات في الطب الباطني",
                    Experience = 10,
                    LicenseNumber = "DR-" + RandomId(6),
                    Specialty = "طبيب باطني"
                },
                new DemoUser
                {
                    UserName = "dr2@demo",
                    Password = "Doctor@1234!",
                    Role = SD.Role_Doctor,
                    Name = "خلود ياسر",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'f',
                    PhoneNumber = "522222222",
                    DateOfBirth = new DateTime(1982, 2, 2),
                    DepartmentId = 2,
                    Address = "عيادة الأطفال",
                    About = "متخصصة في الأطفال وحديثي الولادة",
                    Experience = 8,
                    LicenseNumber = "DR-" + RandomId(6),
                    Specialty = "طبيبة أطفال"
                },
                new DemoUser
                {
                    UserName = "dr3@demo",
                    Password = "Doctor@1234!",
                    Role = SD.Role_Doctor,
                    Name = "علي ياسين",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'm',
                    PhoneNumber = "533333333",
                    DateOfBirth = new DateTime(1985, 3, 3),
                    DepartmentId = 3,
                    Address = "مستشفى القلب",
                    About = "طبيب قلب وأمراض الشرايين",
                    Experience = 12,
                    LicenseNumber = "DR-" + RandomId(6),
                    Specialty = "طبيب أمراض القلب"
                },

                // Nurses
                new DemoUser
                {
                    UserName = "nurse1@demo",
                    Password = "Nurse@1234!",
                    Role = SD.Role_Nurse,
                    Name = "هند محمد",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'f',
                    PhoneNumber = "544444444",
                    DateOfBirth = new DateTime(1990, 5, 1),
                    LicenseNumber = "NR-" + RandomId(6),
                    DepartmentId = 1,
                    Specialty = "ممرضة باطنية",
                    Address = "مستوصف عيادتي الحديثة",
                    About = "متخصصة في الرعاية الباطنية وملتزمة براحة المرضى وسلامتهم"
                },
                new DemoUser
                {
                    UserName = "nurse2@demo",
                    Password = "Nurse@1234!",
                    Role = SD.Role_Nurse,
                    Name = "يوسف عمر",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'm',
                    PhoneNumber = "566666666",
                    DateOfBirth = new DateTime(1992, 6, 2),
                    LicenseNumber = "NR-" + RandomId(6),
                    DepartmentId = 2,
                    Specialty = "ممرض أطفال",
                    Address = "مستوصف عيادتي الحديثة",
                    About = "ممرض أطفال يتمتع بخبرة في رعاية الحالات اليومية ومتابعة العلامات الحيوية وتقديم الدعم الطبي للأطفال وذويهم",
                },
                new DemoUser
                {
                    UserName = "nurse3@demo",
                    Password = "Nurse@1234!",
                    Role = SD.Role_Nurse,
                    Name = "يونس عبدالله",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'm',
                    PhoneNumber = "577777777",
                    DateOfBirth = new DateTime(1994, 6, 2),
                    LicenseNumber = "NR-" + RandomId(6),
                    DepartmentId = 3,
                    Specialty = "ممرض قلب",
                    Address = "مستوصف عيادتي الحديثة",
                    About = "ممرض قلب بخبرة في مراقبة الحالات القلبية الحرجة، وقياس العلامات الحيوية بدقة، وتقديم الدعم الطبي والإنساني لمرضى القلب"
                },

                // Patients
                new DemoUser
                {
                    UserName = "patient1@demo",
                    Password = "Patient@1234!",
                    Role = SD.Role_Patient,
                    Name = "مصطفى حسن",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'm',
                    PhoneNumber = "501111111",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Address = "الرياض",
                    MedicalHistory = "ضغط دم مرتفع"
                },
                new DemoUser
                {
                    UserName = "patient2@demo",
                    Password = "Patient@1234!",
                    Role = SD.Role_Patient,
                    Name = "سارة إبراهيم",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'f',
                    PhoneNumber = "502220002",
                    DateOfBirth = new DateTime(1992, 2, 2),
                    Address = "الرياض",
                    MedicalHistory = "حساسية من الغلوتين"
                },
                new DemoUser
                {
                    UserName = "patient3@demo",
                    Password = "Patient@1234!",
                    Role = SD.Role_Patient,
                    Name = "إبراهيم حسن",
                    NationalNo = "1" + RandomId(9),
                    Gender = 'm',
                    PhoneNumber = "502220003",
                    DateOfBirth = new DateTime(1995, 3, 3),
                    Address = "الرياض",
                    MedicalHistory = "سكري من النوع الثاني"
                }
            };
        }

        // ------------------------------------------------------
        // 4. APPOINTMENTS
        // ------------------------------------------------------
        private async Task SeedAppointmentsAsync()
        {
            var doctors = await _db.Doctors.Take(3).ToListAsync();
            var patients = await _db.Patients.Take(3).ToListAsync();

            if (!doctors.Any() || !patients.Any())
                return;

            var startTime = new TimeSpan(8, 0, 0);   // 8:00 AM
            var endTime = new TimeSpan(16, 0, 0);  // 4:00 PM
            var slotStep = new TimeSpan(0, 30, 0);  // 30 minutes

            var baseDate = DateTime.UtcNow.Date;
            var slotTime = startTime;
            int doctorIndex = 0;

            foreach (var patient in patients)
            {
                
                for (int i = 0; i < 3; i++) // 3 appointments per patient
                {
                    var doctor = doctors[doctorIndex % doctors.Count];
                    var appointmentDateTime = baseDate.Add(slotTime);

                    bool exists = await _db.Appointments.AnyAsync(a =>
                        a.DoctorId == doctor.Id
                        && a.DateTime == appointmentDateTime);

                    if (!exists)
                    {
                        _db.Appointments.Add(new Appointment
                        {
                            DoctorId = doctor.Id,
                            PatientId = patient.Id,
                            DateTime = appointmentDateTime,
                            CreatedAt = DateTime.UtcNow,
                            Status = (byte)Appointment.eAppointmentStatus.Confirmed
                        });
                    }

                    // Move to next slot
                    slotTime = slotTime.Add(slotStep);
                    doctorIndex++;

                    // Move to next day if working hours end
                    if (slotTime >= endTime)
                    {
                        baseDate = baseDate.AddDays(1);
                        slotTime = startTime;
                    }
                }
            }

            await _db.SaveChangesAsync();
        }



        // ------------------------------------------------------
        // 5. MEDICAL RECORDS
        // ------------------------------------------------------
        private async Task SeedMedicalRecordsAsync()
        {
            var nurses = await _db.Nurses.Take(3).ToListAsync();
            var appts = await _db.Appointments.OrderBy(a => a.DateTime).Take(3).ToListAsync();
            
            for (int i = 0; i < appts.Count; i++)
            {
                var appt = appts[i];
                var nurse = nurses.ElementAtOrDefault(i) ?? nurses.FirstOrDefault();
                var userId = (await _db.Users.FirstOrDefaultAsync(u => u.PersonId == nurse!.Id))?.Id;

                if (await _db.MedicalRecords.AnyAsync(m => m.AppointmentId == appt.Id))
                    continue;

                _db.MedicalRecords.Add(new MedicalRecord
                {
                    AppointmentId = appt.Id,
                    NurseId = nurse?.Id,
                    Diagnosis = "تشخيص تجريبي",
                    VisitDescription = "وصف الزيارة التجريبي",
                    VisitDateTime = DateTime.UtcNow,
                    BloodPressure = "120/80",
                    Temperature = 36.6f,
                    HeartRate = 72,
                    Weight = 70f,
                    NurseNotes = null,
                    CreatedAt = DateTime.UtcNow,
                    CreatedByUserId = userId,
                });

                appt.Status = (byte)Appointment.eAppointmentStatus.Completed;
            }

            await _db.SaveChangesAsync();
        }

        // ------------------------------------------------------
        // 6. PRESCRIPTIONS
        // ------------------------------------------------------
        private async Task SeedPrescriptionsAsync()
        {
            var mrs = await _db.MedicalRecords.Take(3).ToListAsync();
            var meds = new[]
            {
                new { Name = "باراسيتامول", Dosage = "500mg", Frequency = "مرتين يوميًا" },
                new { Name = "أموكسيسيلين", Dosage = "250mg", Frequency = "3 مرات يوميًا بعد الأكل" },
                new { Name = "إيبوبروفين", Dosage = "400mg", Frequency = "عند اللزوم كل 8 ساعات" }
            };

            int i = 0;

            foreach (var mr in mrs)
            {
                if (await _db.Prescriptions.AnyAsync(p => p.MedicalRecordID == mr.Id))
                    continue;

                var med = meds[i % meds.Length];

                _db.Prescriptions.Add(new Prescription
                {
                    MedicalRecordID = mr.Id,
                    MedicationName =med.Name,
                    Dosage = med.Dosage,
                    Frequency = med.Frequency,
                    StartDate = new DateTime(2025, 12, 1 + i),
                    EndDate = new DateTime(2025, 12, 5 + i),
                    SpecialInstructions = null,
                    CreatedAt = DateTime.UtcNow
                });
                i++;
            }

            await _db.SaveChangesAsync();
        }

        // ------------------------------------------------------
        // 7. CONTACT MESSAGES
        // ------------------------------------------------------
        private async Task SeedContactMessagesAsync()
        {
            if (await _db.Contacts.AnyAsync()) return;

            _db.Contacts.AddRange(
                new Contact
                {
                    Name = "أحمد علي",
                    Email = "visitor1@example.com",
                    Message = "مرحبًا، لدي استفسار بخصوص المواعيد المتاحة.",
                    SubmittedDate = DateTime.UtcNow
                },
                new Contact
                {
                    Name = "سارة محمد",
                    Email = "visitor2@example.com",
                    Message = "أحتاج مساعدة في حجز موعد مع طبيب الأطفال.",
                    SubmittedDate = DateTime.UtcNow
                },
                new Contact
                {
                    Name = "محمد يوسف",
                    Email = "visitor3@example.com",
                    Message = "شكرًا لكم على جودة الخدمة والتعامل الراقي.",
                    SubmittedDate = DateTime.UtcNow
                }
            );

            await _db.SaveChangesAsync();
        }

    }

}
