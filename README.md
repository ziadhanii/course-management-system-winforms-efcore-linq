# Course Management System

A Windows Forms desktop application for managing courses, course sessions, departments, instructors, students, and attendance, built with a layered architecture on .NET 10.

## Technologies Used

- **.NET 10** (`net10.0` / `net10.0-windows`)
- **Windows Forms** (WinForms desktop UI)
- **Entity Framework Core 10** & **SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer`)
- **LINQ**
- **FluentValidation**
- **Mapster**
- **Microsoft.Extensions.DependencyInjection** & **Microsoft.Extensions.Hosting**

## Project Structure

- `CourseManagementSystem.slnx` — Solution file
- `Presentation/` — WinForms UI (`MainForm`, list/edit forms for Courses, Course Sessions, Departments, Instructors, Students, and Attendance)
- `BusinessLogic/` — Services, DTOs, interfaces, FluentValidation validators, and Mapster mapping configurations
- `DataAccess/` — EF Core `DbContext`, entities, and database migrations

## Getting Started

1. Ensure you have the **.NET 10 SDK** and **SQL Server** installed.
2. Clone the repository:
   ```bash
   git clone https://github.com/ziadhanii/course-management-system-winforms-efcore-linq.git
   cd course-management-system-winforms-efcore-linq
   ```
3. Restore dependencies and build the solution:
   ```bash
   dotnet restore
   dotnet build
   ```
4. Run the application:
   ```bash
   dotnet run --project Presentation/Presentation.csproj
   ```
