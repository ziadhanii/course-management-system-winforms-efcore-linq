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
# Use a freshly generated secret, never a value committed to the repo.
dotnet user-secrets set 'Jwt:Key' "$(openssl rand -hex 48)" --project API/API.csproj
# Initialize both SQL Server contexts first (see below).
dotnet run --project API/API.csproj --launch-profile http
```

Open [Swagger UI](http://localhost:5080/swagger/index.html) or [OpenAPI JSON](http://localhost:5080/swagger/v1/swagger.json). To build only the API on a machine without Windows targeting support, run `dotnet build API/API.csproj`.

The launch profile is for localhost development. Do not send passwords or tokens over plain HTTP outside localhost. Public deployment and email verification are not configured.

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
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef database update --project DataAccess --startup-project API --context AppDbContext -- --environment Development
```

Do not apply the initial migration to a database that already has the course-management tables but no matching migration history. Back it up and reconcile its schema and migration history first. The API and WinForms can use an already-initialized database without applying this migration again.

Apply the separate `AuthDbContext` migration to initialize ASP.NET Core Identity and its history in the `auth` schema. This migration does not change the course tables. No migration runs automatically on startup.

```sh
dotnet ef database update --project API --startup-project API --context AuthDbContext -- --environment Development
```

### Authentication and roles

- `POST /api/auth/register` creates a Student account. It cannot assign roles or claim a student record. `POST /api/auth/login` returns a 15-minute access token and a 14-day refresh token. `GET /api/auth/me` returns the signed-in account and its roles.
- Use Swagger **Authorize** to paste the access token. `POST /api/auth/refresh` rotates the refresh token; the old token cannot be used again. `POST /api/auth/revoke-refresh-token` invalidates the submitted refresh token. Revoking a refresh token does not invalidate an already issued access token before its expiry.
- **Public**: list and read the course catalog and departments. **Admin**: all underlying CRUD and enrollment management. **Instructor**: assigned sessions and their attendance, plus the roster of assigned courses (no phone numbers). Instructors cannot reassign a session to someone else, move recorded attendance to another course, or mark attendance for students not enrolled in the course.
- **Student**: `GET /api/students/me` for the linked domain record, `GET /api/students/me/courses` for enrolled courses, session reads limited to enrolled courses, and attendance reads limited to their own rows. Records outside a user's scope are returned as `404`; endpoints outside their role return `403`.
- The course roster is `GET /api/courses/{courseId}/students`. Only admins can `PUT` or `DELETE /api/courses/{courseId}/students/{studentId}` to add or remove enrollments.

Provision privileged accounts only from a trusted terminal. These commands prompt for a password without echoing it. There are no default accounts or passwords.

```sh
dotnet run --project API -- provision-user Admin admin@example.test
dotnet run --project API -- provision-user Instructor instructor@example.test 1
```

A self-registered account can log in immediately, but has no access to existing student records until an operator independently verifies ownership and links that account ID to a student ID. Do not match by an unverified signup email or name. The account ID is returned by registration and by `GET /api/auth/me`.

```sh
dotnet run --project API -- link-student '<verified-account-id>' '<student-id>'
```

### Account profiles

Every role can read and edit its own account profile through `GET /api/profile/me` and `PUT /api/profile/me`. Edit `firstName`, `lastName`, `contactEmail` and `phone`; these are separate from the displayed, read-only linked student or instructor record. Login email, role and domain linkage cannot be changed here. The model does not contain a profile photo field.

Use `PUT /api/profile/me/password` with the current and new password. A successful change invalidates previous access and refresh tokens; sign in again. Admins can read any account at `GET /api/profile/{accountId}`. Instructors can read the name and linked identity of students enrolled in their own courses at `GET /api/profile/students/{studentId}`; login email, contact email and phone are not shown. There is no endpoint to edit anyone else's account profile.

### Soft delete and restore

Every domain DELETE, including removal of a course enrollment, retains the row with `IsDeleted = true`. The shared EF Core filters hide those rows from lists, details, counts, and WinForms on its usual reload. Rows that still have active dependents cannot be deleted (`409 Conflict` in the API); nothing cascades. Removing an enrollment does not erase historical attendance. Adding that enrollment again reactivates the existing link.

Admins can `PUT /api/{resource}/{id}/restore` for courses, course sessions, departments, instructors, students and attendance. It returns `204` for a successful restore (or an already active row), `404` if the ID does not exist, and `409` if a required parent is still deleted or the active attendance already exists. Restoration brings back only that record. Existing installations must apply the latest `AppDbContext` migration before running either UI and the latest `AuthDbContext` migration before running the API. Both use the migration commands above, not automatic startup changes.
