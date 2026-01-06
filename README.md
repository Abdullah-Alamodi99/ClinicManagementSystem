# Clinic Management System

A **3-tier architecture** web application built using **ASP.NET Core MVC**, with layers for Presentation (UI), Business Logic (BLL), and Data Access (DAL).  
Designed to manage **patients, doctors, appointments, and medical records** efficiently.

---

## 📌 Overview

This system helps clinics manage daily operations with **role-based dashboards** for Admins, Doctors, and Patients.  
The 3-tier separation ensures **clean architecture**, maintainability, and scalability.

---

## Features

### Authentication & Authorization
- ASP.NET Core Identity
- Role-based access (Admin / Doctor / Patient / Nurse)
- Secure login & registration

### Doctor Management
- Doctor profiles
- Specialization handling
- Doctor-specific dashboard

## Patient Management
- Patient registration
- Medical history tracking
- Appointment booking

### Appointment System
- Multi-step appointment booking
- Select specialization → doctor → available time
- Status tracking (Pending, Confirmed, Cancelled)

### Medical Records & Prescriptions
- Create and manage medical records
- Generate prescriptions
- Export prescriptions to PDF

### Admin Dashboard
- Statistics and charts
- User and appointment management

### Nurse Dashboard
- Statistics and charts
- Vital Signs management

---

## Technologies Used

- **Backend:** ASP.NET Core MVC
- **ORM:** Entity Framework Core
- **Database:** SQL Server
- **Authentication:** ASP.NET Core Identity
- **Frontend:** Bootstrap
- **Charts:** Chart.js
- **PDF Export:** QuestPDF
- **Architecture:** Repository Pattern + 3-Tier
---

## 🗂 Project Structure (3-Tier)

ClinicManagementSystem/                   ← Root / Solution folder
│── ClinicManagementSystem.sln            ← Solution file
│── ClinicManagementSystem.DataAccess
│── ClinicManagementSystem.Models
│── ClinicManagementSystem.Services
│── ClinicManagementSystem.Utility
|
│
│── ClinicManagementSystem/            ← Presentation Layer (MVC Web App)
│   ├── Controllers/                      
│   ├── Views/                           
│   ├── wwwroot/                          
│   ├── Areas/                          
│   ├── Areas/ 
│	|	├──	Admin
│	|	├──	DoctorArea
|	|	├── PatientArea
│	|	├──	NurseArea
|	|	├── Identity
│	|	└── VistorArea	
│	|	
│   ├── Resources/                          
│   ├── ViewComponents/                        
│   ├── Api/                        
│   ├── appsettings.json                  
│   ├── appsettings.Development.json                  
│   ├── appsettings.Production.json                  
│   └── Program.cs           ← Application startup
│
│── ClinicManagementSystem.Services/           ← Business Logic Layer
│   ├── Implementations/                         
│   └── Interfaces/                         
│
│── ClinicManagementSystem.DataAccess/     ← Data Access Layer
│   ├── Data/                          	   ← DbContext for EF Core
│   ├── DbInitializer/                         
│   ├── Repositories/                     	
│   └── Migrations/                        ← EF Core migrations
│
│── ClinicManagementSystem.Utility/        ← Utility Class Library
│   ├── Helpers/                            ← Utility/helper classes
│   ├── Static Data/                        ← App-wide constants
│   └── Settings/                          
│                          
│
│── ClinicManagementSystem.Models/         ← Models Class Library
│   ├── Dtos/                         
│   ├── ViewModels/                         
│   └── Models/                          
│
│── screenshots/      
│── README.md
│── .gitignore

## Screenshots

### Login Page
![Login Page](screenshots/login.png)

### Admin Dashboard
![Admin Dashboard](screenshots/admin-dashboard.png)

### Doctor Dashboard
![Doctor Dashboard](screenshots/doctor-dashboard.png)

### Nurse Dashboard
![Nurse Dashboard](screenshots/nurse-dashboard.png)

### Appointment Booking
![Appointment Booking](screenshots/book-appointment.png)

### Patient Home Page
![Patient Home Page](screenshots/patient-home.png)

### Site Home Page
![Site Home Page](screenshots/home-page.png)

## 🌐 Live Demo

The application is hosted and can be accessed here:  
[Clinic Management System Live](https://abdullahclinic.runasp.net)

## Author
Abdullah Mohammed Abdullah Alamoudi
ASP.NET Core Developer

Email: abdullah.alamodi99@gmail.com
GitHub: https://github.com/Abdullah-Alamodi99

