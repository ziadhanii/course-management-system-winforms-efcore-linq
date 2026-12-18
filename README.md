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
- `API/` — ASP.NET Core REST API and Swagger UI; uses the shared services and SQL Server database.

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
## Run the Web API

The API uses the same SQL Server model as WinForms. It does not create, update, or seed a database on startup. Set the connection string with .NET user secrets (local development) or the `ConnectionStrings__CourseManagement` environment variable. This example uses Windows integrated authentication; change the server and authentication settings for your SQL Server instance.

```sh
dotnet user-secrets set 'ConnectionStrings:CourseManagement' 'Server=.;Database=Course-Management-DB;Trusted_Connection=True;TrustServerCertificate=True' --project API/API.csproj
dotnet run --project API/API.csproj --launch-profile http
```

Open [Swagger UI](http://localhost:5080/swagger/index.html) or [OpenAPI JSON](http://localhost:5080/swagger/v1/swagger.json). To build only the API on a machine without Windows targeting support, run `dotnet build API/API.csproj`.

This API has no authentication. Keep it on localhost for development; do not expose it or point a public deployment at a database with real student or instructor information.

| Resource | Collection route |
| --- | --- |
| Courses | `/api/courses` |
| Course sessions | `/api/course-sessions` |
| Departments | `/api/departments` |
| Instructors | `/api/instructors` |
| Students | `/api/students` |
| Attendance | `/api/attendance` |

Each resource supports `GET` and `POST` on the collection and `GET`, `PUT`, and `DELETE` on `/{id}`. A successful `POST` returns `201 Created` and the new resource's `Location`. `PUT` and `DELETE` return `204 No Content`. Validation failures return `400` with an `errors` object; missing items return `404`, and known relationship conflicts return `409`.

Lists are ordered by ID and accept `page` (default `1`) and `pageSize` (default `20`, max `100`). Responses contain `items`, `page`, `pageSize`, and `totalCount`. Course sessions can be filtered by `courseId`; attendance can be filtered by `courseSessionId`.

### Integration tests

```sh
dotnet test API.Tests/API.Tests.csproj
```

The tests use a temporary in-memory SQLite database through the shared EF Core model. They cover CRUD for each resource, list paging, filters, validation, missing resources, and relationship conflicts. The application itself still uses SQL Server.

### Create a new SQL Server database

The initial migration includes the existing schema and sample records from the EF Core model. To initialize a **new, empty database**, configure the connection string for that database and run these commands from the repository root:

```sh
dotnet tool install --global dotnet-ef --version 10.0.5
dotnet ef database update --project DataAccess --startup-project API --context AppDbContext -- --environment Development
```

Do not apply the initial migration to a database that already has the course-management tables but no matching migration history. Back it up and reconcile its schema and migration history first. The API and WinForms can use an already-initialized database without applying this migration again.
