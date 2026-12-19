# LearnSphere — Free Online Course Registration Management System

A new ASP.NET Core 8 Razor Pages application based on the page structure and requirements visible in the supplied `online course.zip`. It uses C#, SQLite, cookie authentication, server-side validation, parameterized SQL, anti-forgery tokens (Razor Pages forms), and responsive Bootstrap styling.

## Important status and source archive notes

The supplied archive contained 44 files, mostly `.cshtml` and page-model files. It did **not** contain a Visual Studio solution (`.sln`), project file (`.csproj`), `Program.cs`, SQLite database, or the web asset folder. Therefore this delivery is a newly assembled application using the supplied page names and workflows as a reference; it is not a patch against an existing database. The original uploaded files are preserved in `LegacyReference/` as `.txt` source copies for comparison, so they cannot be compiled as duplicate Razor pages or C# classes.

No original student database was supplied. The application creates a new database at `App_Data/course-registration.db`. Do not replace an existing production database with this file. If you have an older live database, back it up and have its exact schema reviewed before attempting a data migration.

## Requirements

- Visual Studio 2022 with the ASP.NET and web development workload
- .NET 8 SDK
- Internet connection for the Bootstrap CDN on first page load (or replace CDN assets with local copies for offline hosting)

## Open and run

1. Extract the ZIP to a normal writable folder.
2. Open `FreeOnlineCoursePro.sln` in Visual Studio 2022.
3. Allow NuGet restore to complete.
4. Select the `https` launch profile and press **F5** (or run `dotnet run`).
5. The SQLite database is created automatically in `App_Data` on first startup.

For command line:

```powershell
dotnet restore
dotnet run
```

## Create the first administrator securely

There is no public administrator registration page. Create the first administrator using environment variables before the first run. Use a unique email and a long password (12+ characters). Do not put the password in source code or commit it to Git.

PowerShell (current terminal session):

```powershell
$env:FOCRMS_ADMIN_EMAIL = "admin@example.com"
$env:FOCRMS_ADMIN_PASSWORD = "Use-A-Unique-Long-Password-Here"
dotnet run
```

The first admin account is created only if the database currently contains no Admin account. After first login, clear the environment variables:

```powershell
Remove-Item Env:FOCRMS_ADMIN_EMAIL
Remove-Item Env:FOCRMS_ADMIN_PASSWORD
```

For deployment, set these as protected environment variables in the hosting service, run the first startup once, then remove the bootstrap password from the hosting configuration. The database password hash is PBKDF2-SHA256 with a random salt and 210,000 iterations.

## Included functionality

### Public and student area
- Responsive landing page and course catalogue
- Student registration controlled by administrator website settings
- Cookie-based sign in and sign out
- Inactive student accounts are denied login
- Student dashboard, course applications, application status list, notifications and approved enrollments
- Application submission is checked on the server, not only hidden in the interface

### Administrator area
- Dashboard statistics: total/active/inactive students, courses, applications and application statuses
- Student search by name, email and student ID
- Add, edit, activate/deactivate and permanently delete student accounts
- Administrator password reset (the administrator sets a new password; no password is displayed)
- Add, edit, activate/deactivate and delete courses
- Review applications, set Pending/Approved/Rejected, add notes, notify students and delete applications
- Application approval creates an enrollment; moving away from Approved removes the matching enrollment
- Open/close student registration and course applications
- Administrator activity log

## Database tables

`Users`, `Courses`, `Registrations`, `Applications`, `Notifications`, `WebsiteSettings`, and `AdminActivityLogs` are initialized with foreign keys and indexes/constraints where appropriate. Database initialization uses `CREATE TABLE IF NOT EXISTS` and checks for selected compatibility columns rather than dropping tables.

## Security notes

- Admin pages are protected by the `Admin` role; student-only pages require the `Student` role.
- Passwords are stored as PBKDF2-SHA256 hashes, never as plaintext.
- Razor Pages automatically includes anti-forgery validation for form posts.
- SQL values are parameterized.
- Authentication cookies are HttpOnly and SameSite=Lax, with an eight-hour sliding lifetime.
- Permanent deletion requires a browser confirmation prompt and is recorded in the administrator log.
- Use HTTPS in production, configure secure hosting secrets, backups, monitoring, rate limiting, email verification and a formal account recovery workflow before public deployment.

## Testing status / known limitations

This environment did not have the .NET SDK installed, so I could not run `dotnet restore`, compile, launch the website, or perform browser-based end-to-end tests here. Treat this ZIP as a development build that still needs compilation and functional testing in Visual Studio 2022 before production use. In particular, review data migration against your actual legacy database before importing existing student records. This application is a strong starter implementation, not a claim of production certification.

Additional enterprise features such as email delivery, password reset by verified email, file uploads, certificates, course lessons, payment processing, automated backups, and detailed enrollment administration can be added in a later iteration.
