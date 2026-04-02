# Employee Management System

A full-stack web application built with **ASP.NET Core 8 MVC** for managing employee records within an organization. The system supports complete CRUD operations, real-time search, department filtering, and is backed by **SQL Server** via **Entity Framework Core**.

---

## Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Database Schema](#-database-schema)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Database Setup](#database-setup)
  - [Run the Application](#run-the-application)
- [Usage](#-usage)
- [Design Patterns](#-design-patterns)
- [Seed Data](#-seed-data)
- [Contributing](#-contributing)
- [License](#-license)

---

# Overview

The Employee Management System is a clean, maintainable MVC web application designed to handle all aspects of employee record management. It follows industry-standard architectural patterns including the **Repository Pattern** and **Dependency Injection**, ensuring the codebase is testable, scalable, and easy to extend.

---

## Features

- ✅ **Create** new employee records with full validation
- ✅ **View** a paginated, searchable list of all employees
- ✅ **Edit** existing employee details
- ✅ **Delete** employees with confirmation prompt
- ✅ **Search** employees by name, email, or position
- ✅ **Filter** employees by department
- ✅ **Active/Inactive** employee status tracking
- ✅ **Automatic database migration** on application startup
- ✅ **Seed data** pre-loaded for immediate testing
- ✅ **Server-side validation** with detailed error messages
- ✅ **CSRF protection** on all forms via Anti-Forgery tokens
- ✅ **Structured logging** throughout all operations

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 MVC |
| Language | C# 12 |
| ORM | Entity Framework Core 8 |
| Database | SQL Server (LocalDB for development) |
| Frontend | Razor Views, Bootstrap 5 |
| Architecture | Repository Pattern + Dependency Injection |
| Logging | Microsoft.Extensions.Logging |

### NuGet Packages

| Package | Version |
|---|---|
| Microsoft.EntityFrameworkCore | 8.0.0 |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.0 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.0 |
| Microsoft.EntityFrameworkCore.Design | 8.0.0 |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | 8.0.0 |

---

## Project Structure
```
EmployeeManagement/
├── Controllers/
│   ├── EmployeeController.cs       # Handles all employee CRUD actions
│   └── HomeController.cs           # Handles home/landing page
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext with seed data
├── Interfaces/
│   └── IEmployeeRepository.cs      # Repository contract/interface
├── Migrations/                     # Auto-generated EF Core migrations
├── Models/
│   ├── Employee.cs                 # Core employee entity with validation
│   └── EmployeeSearchViewModel.cs  # ViewModel for search/filter UI
├── Services/
│   └── EmployeeRepository.cs       # Repository implementation
├── Views/
│   ├── Employee/
│   │   ├── Index.cshtml            # Employee list with search & filter
│   │   ├── Create.cshtml           # New employee form
│   │   ├── Edit.cshtml             # Edit employee form
│   │   ├── Details.cshtml          # Employee detail view
│   │   └── Delete.cshtml           # Delete confirmation page
│   ├── Home/
│   │   └── Index.cshtml            # Landing/home page
│   └── Shared/
│       ├── _Layout.cshtml          # Main layout template
│       └── _ValidationScriptsPartial.cshtml
├── wwwroot/
│   └── css/
│       └── site.css                # Custom styles
├── appsettings.json                # App configuration & connection string
├── Program.cs                      # App entry point & service registration
└── EmployeeManagement.csproj       # Project file
```

---

## Database Schema

### `Employees` Table

| Column | Type | Constraints |
|---|---|---|
| Id | int | Primary Key, Auto-increment |
| FirstName | nvarchar(50) | Required |
| LastName | nvarchar(50) | Required |
| Email | nvarchar(100) | Required, Email format |
| PhoneNumber | nvarchar | Required, Phone format |
| Department | nvarchar(100) | Required |
| Position | nvarchar(100) | Required |
| Salary | decimal(18,2) | Required, Range: 0 – 9,999,999.99 |
| HireDate | datetime2 | Required |
| IsActive | bit | Default: true |

---

### Installation

**1. Clone the repository**
```bash
git clone https://github.com/EyadMohamed10/EmployeeManagement.git
cd EmployeeManagement
```

**2. Restore NuGet packages**
```bash
dotnet restore
```

**3. Update the connection string**

Open `appsettings.json` and update `DefaultConnection` to match your SQL Server setup:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EmployeeManagementDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

> For a full SQL Server instance, use:
> ```
> Server=YOUR_SERVER_NAME;Database=EmployeeManagementDB;Trusted_Connection=True;
> ```

---

### Database Setup

The application is configured to **automatically apply migrations on startup**, so no manual steps are needed in most cases.

However, if you prefer to apply migrations manually:
```bash
dotnet ef database update
```

To create a new migration after model changes:
```bash
dotnet ef migrations add MigrationName
```

---

### Run the Application
```bash
dotnet run
```

Then open your browser and navigate to:
```
https://localhost:5001
```
or
```
http://localhost:5000
```

---

## Usage

### Managing Employees

| Action | URL | Method |
|---|---|---|
| List all employees | `/Employee` | GET |
| View employee details | `/Employee/Details/{id}` | GET |
| Create new employee | `/Employee/Create` | GET / POST |
| Edit employee | `/Employee/Edit/{id}` | GET / POST |
| Delete employee | `/Employee/Delete/{id}` | GET / POST |

### Search & Filter

On the employee list page (`/Employee`):
- Use the **search box** to filter by first name, last name, email, or position
- Use the **department dropdown** to filter by a specific department
- Both filters can be combined simultaneously

---

## Design Patterns

### Repository Pattern
The `IEmployeeRepository` interface decouples the data access logic from the controllers. `EmployeeRepository` provides the concrete implementation, making it straightforward to swap out the data source or mock it in unit tests.
```csharp
public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeByIdAsync(int id);
    Task<IEnumerable<Employee>> SearchEmployeesAsync(string? searchTerm, string? department);
    Task<IEnumerable<string>> GetAllDepartmentsAsync();
    Task<Employee> CreateEmployeeAsync(Employee employee);
    Task<Employee> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int id);
    Task<bool> EmployeeExistsAsync(int id);
}
```

### Dependency Injection
Services are registered in `Program.cs` using the built-in ASP.NET Core DI container:
```csharp
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
```

### ViewModel Pattern
`EmployeeSearchViewModel` is used to pass rich, structured data to the Index view — keeping the model clean and the view flexible.

---

## Seed Data

The database is pre-seeded with 5 sample employees across multiple departments for immediate testing:

| Name | Department | Position | Status |
|---|---|---|---|
| Ahmed Hassan | Engineering | Senior Software Engineer | Active |
| Sara Mohamed | Human Resources | HR Manager | Active |
| Eyad Mohamed | Engineering | Junior .NET Developer | Active |
| Nour Ibrahim | Finance | Financial Analyst | Active |
| Khaled Mahmoud | Marketing | Marketing Specialist | Inactive |

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch
```bash
git checkout -b feature/your-feature-name
```
3. Commit your changes
```bash
git commit -m "feat: add your feature description"
```
4. Push to your branch
```bash
git push origin feature/your-feature-name
```
5. Open a **Pull Request** on GitHub

---

## License

This project is licensed under the **MIT License** — feel free to use, modify, and distribute it.


