FOCRMS - ACADEMIC CONFIGURATION UPDATE

Included in this update:
- Admin Academic Setup page (/Admin/AcademicSetup)
- Admin-managed departments
- Admin-managed academic programs and Degree/Diploma/Certificate/Other program types
- Configurable program duration, maximum years and required course total
- Program-to-course assignments with semester and level
- Admission academic year selection from admin-open years
- Academic year sequence number for E.C./G.C. mapping; no fixed calendar conversion
- Server-side expected graduation calculation based on the configured year sequence and program duration
- Student program/department selection; expected graduation is not an editable student field
- National ID and Grade 12 uploads retained with PDF/PNG/JPG/JPEG signature checks and private storage
- My Applications expanded to show department, program, type, admission year, expected graduation, status, comments, course requirement/assignment totals and document count
- Additive database schema changes intended to preserve existing user and course records

IMPORTANT SETUP
1. Back up App_Data/course-registration.db before first launch.
2. Open the solution in Visual Studio 2022 and build with .NET 8 SDK.
3. Run the application and sign in as Admin.
4. Open Admin > Academic years. Enter the E.C./G.C. pairs in chronological order, including enough future years for graduation calculations. Existing years are assigned their existing ID order; newly added years append to the sequence.
5. Open Admin > Academic setup. Add actual departments, programs, duration, maximum years and required course counts. Assign existing courses to programs with semester and level.
6. The program's required course count should match the curriculum configured by the administrator. The application blocks submission if assigned courses are fewer than the required total.

No real DMU department list or curriculum is fabricated. The administrator must enter the institution's approved values.

DATA SAFETY
The ZIP intentionally excludes the SQLite database and user-specific publish-profile credentials. Copy the updated source over a backup of your existing project; keep your existing App_Data/course-registration.db in place. The application performs additive schema upgrades at startup; do not delete the database.

VERIFICATION
This package was edited in an environment without the .NET SDK, so a successful dotnet build/runtime test could not be performed here. Build and test locally before publishing. Review the admin setup and application flow with a test student account first.
