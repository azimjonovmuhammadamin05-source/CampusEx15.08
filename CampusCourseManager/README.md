# Campus Course Manager

## Project Overview

Campus Course Manager is an ASP.NET Core 8 web application for managing students, courses, and their enrollments. It combines Razor Pages for student/course management with MVC controllers and views for the dashboard, authentication, and enrollments. Data is stored in SQLite through Entity Framework Core migrations.

## Features

- Student, Course, and Enrollment CRUD.
- Server- and client-side validation, including duplicate prevention.
- Student search, sorting, and pagination; Course search, sorting, pagination, and live suggestions.
- Enrollment validation for existing Student/Course IDs and a unique Student/Course combination.
- SQLite foreign keys, cascade deletion, unique indexes for email, course title, and enrollment pairs.
- Cookie authentication with an `Admin` role; every write operation is protected on the backend.
- AJAX enrollment deletion with an anti-forgery token and an updated DOM row.
- Read-only REST API for course summaries.
- Startup demo-data seed after database migrations have run.

## Technologies

- ASP.NET Core 8 (`net8.0`)
- Entity Framework Core 8 and SQLite
- Razor Pages and Razor MVC Views
- REST API
- JavaScript/AJAX
- Cookie Authentication and Authorization
- Bootstrap 5

## Project Structure

```text
CampusCourseManager/
├── CampusCourseManager.sln
├── NuGet.Config
├── README.md
└── src/CampusCourseManager/
    ├── Controllers/          MVC, account, enrollment, and API controllers
    ├── Data/                 DbContext, design-time factory, and seed logic
    ├── Migrations/           EF Core migration and model snapshot
    ├── Models/               entities, pagination helper, and view models
    ├── Pages/                Razor Pages for Welcome, Feedback, Students, Courses
    ├── Views/                MVC views
    ├── wwwroot/              CSS and browser assets
    └── Program.cs            services, middleware, database migration startup
```

## Requirements

- .NET 8 SDK. The application target framework is `net8.0`; do not retarget it to .NET 10.
- Internet access to restore NuGet packages on a clean machine.

## Installation

From the solution root:

```bash
dotnet restore
dotnet build --configuration Release --no-restore
```

## Database

The project uses EF Core migrations. On application startup, pending migrations are applied and demo records are seeded.

To create or update the database explicitly:

```bash
dotnet ef database update --project src/CampusCourseManager/CampusCourseManager.csproj
```

The first migration creates `Students`, `Courses`, and `Enrollments`, their foreign keys, cascade deletes, and unique indexes.

If you used an older archive that created `CampusCourseManager.db` with `EnsureCreated()`, delete that local development database once before switching to this migration-based version, then run the command above. Do not delete a production database; migrate it using a reviewed migration plan.

## Run

Configure an administrator first, then run:

```bash
dotnet run --project src/CampusCourseManager/CampusCourseManager.csproj
```

The development profile opens `http://localhost:5080/Welcome`.

## Authentication and Roles

The application uses cookie authentication. The configured administrator receives a `Name` claim and the `Admin` role. Only `Admin` can create, edit, or delete Students, Courses, and Enrollments. The UI hides management controls from non-admin users, but backend `[Authorize(Roles = "Admin")]` is the enforcement mechanism.

## Admin Configuration

No usable administrator password is committed to the repository. Configure credentials before logging in:

PowerShell:

```powershell
$env:CCM_ADMIN_USERNAME = "admin"
$env:CCM_ADMIN_PASSWORD = "use-a-long-unique-password"
dotnet run --project .\src\CampusCourseManager\CampusCourseManager.csproj
```

For persistent local development, use User Secrets instead:

```bash
dotnet user-secrets set "AdminCredentials:Username" "admin" --project src/CampusCourseManager/CampusCourseManager.csproj
dotnet user-secrets set "AdminCredentials:Password" "use-a-long-unique-password" --project src/CampusCourseManager/CampusCourseManager.csproj
```

Environment variables take precedence over User Secrets or configuration. Never commit passwords, `appsettings.Development.json`, or `secrets.json`.

## API

The API is read-only and returns JSON course summaries.

```text
GET /api/courses
GET /api/courses?search=web
GET /api/courses/{id}
```

`GET /api/courses/{id}` returns `404 Not Found` for an unknown course. The Courses page uses `fetch()` with a debounce to display live suggestions from the first endpoint.

## Security

- Cookie authentication and role-based authorization protect every mutation.
- HTML forms and AJAX delete requests use anti-forgery validation.
- Login only redirects to local return URLs.
- Credentials are loaded from environment variables, User Secrets, or externally supplied configuration.
- Data annotations, database unique indexes, and server-side checks validate input.
- Invalid foreign keys, duplicate enrollments, and database conflicts return user-facing validation messages.

## Troubleshooting

- **NuGet restore fails:** verify network access to `https://api.nuget.org`, then rerun `dotnet restore`. The repository includes `NuGet.Config` for the public NuGet feed.
- **`dotnet ef` is unavailable:** install the EF Core tool compatible with .NET 8, for example `dotnet tool install --global dotnet-ef --version 8.*`.
- **Admin login says credentials are not configured:** set both `CCM_ADMIN_USERNAME` and `CCM_ADMIN_PASSWORD`, or add both values through User Secrets.
- **Migration fails because tables already exist:** this normally means a local database from the old `EnsureCreated()` version. For disposable development data, remove that database and run `dotnet ef database update` again.

## Manual Testing Checklist

1. Run `dotnet restore`, `dotnet build`, and `dotnet ef database update`.
2. Open Welcome and Feedback; submit invalid and valid feedback values.
3. Check public Student, Course, Enrollment, Dashboard, and API read endpoints.
4. Confirm unauthenticated access to a create/edit/delete URL redirects to Login.
5. Configure credentials, log in, and confirm the `Admin` management controls appear.
6. Create, edit, search, sort, paginate, and delete Students and Courses.
7. Try duplicate Student email and Course title values; verify validation feedback.
8. Create an Enrollment; try an invalid ID and an existing Student/Course pair; verify validation feedback.
9. Delete an Enrollment through the AJAX button and verify the row is removed without a page refresh.
10. Request a missing course through `/api/courses/999999` and verify a 404 response.
