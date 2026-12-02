# Task 03: Student Registration MVC Application (Database First, ADO.NET)

## Goal
Build the same Student Registration application from Task 02 as an **ASP.NET Core MVC** web app. It should do the same things (manage students and courses), but with **Razor views** instead of a JSON API.

This time:
- Use the **Database First** approach: create the database and tables in SQL Server first.
- Use **ADO.NET** for data access, **not Entity Framework**. Write the SQL queries yourself.

Keep it simple. The focus is on learning MVC, SQL and ADO.NET.

## Requirements
- .NET 8 ASP.NET Core MVC project
- SQL Server (LocalDB is fine)
- ADO.NET with the `Microsoft.Data.SqlClient` package
- Razor views styled with Bootstrap (included in the template)
- Layered structure: **Controllers → Services → SQL Server**

---

## Step 1: Create the Database in SQL Server
Open **View → SQL Server Object Explorer** in Visual Studio, or use SQL Server Management Studio.

1. Create a database named `StudentRegistrationMvcDb`.
2. Create the **Courses** table:

| Column | Type | Rules |
|---|---|---|
| Id | int | Primary key, identity |
| Name | nvarchar(100) | Not null, unique |
| Code | nvarchar(20) | Not null, unique |
| DurationMonths | int | Not null |

3. Create the **Students** table:

| Column | Type | Rules |
|---|---|---|
| Id | int | Primary key, identity |
| FirstName | nvarchar(50) | Not null |
| LastName | nvarchar(50) | Not null |
| Email | nvarchar(100) | Not null, unique |
| Phone | nvarchar(15) | Null |
| DateOfBirth | date | Not null |
| Gender | nvarchar(10) | Not null |
| Address | nvarchar(200) | Null |
| CourseId | int | Not null, foreign key to Courses(Id) |
| EnrollmentDate | datetime | Not null, default `GETDATE()` |
| IsActive | bit | Not null, default 1 |

4. Insert 3 or 4 courses by hand, for example Computer Science, Software Engineering and Business Administration.
5. Save your SQL script as `Database/CreateDatabase.sql` in the project so others can recreate the database.

---

## Step 2: Create the Project in Visual Studio 2022
1. Click **Create a new project**.
2. Search for **ASP.NET Core Web App (Model-View-Controller)**, select it and click **Next**.
3. **Project name:** `StudentRegistration.Mvc`
4. Choose these options:
   - **Framework:** .NET 8.0 (Long Term Support)
   - **Authentication type:** None
   - Configure for HTTPS: checked
   - Do not use top-level statements: unchecked
5. Click **Create**, then run it with **F5** to check that the home page opens.

## Step 3: Install the NuGet Package
Install only `Microsoft.Data.SqlClient`. Do **not** install any Entity Framework packages.

## Step 4: Add the Connection String
Put the connection string in `appsettings.json` under `ConnectionStrings`. Services read it through `IConfiguration`. Never hard-code it in a class.

## Step 5: Create the Folders and Classes
```
Controllers     (already exists)
Models          (Student, Course: write these yourself, matching the table columns)
Services
Services/Interfaces
Views/Students
Views/Courses
Database        (CreateDatabase.sql)
```
- **Models:** `Student`, `Course`. Add validation attributes to them.
- **Services/Interfaces:** `IStudentService`, `ICourseService`
- **Services:** `StudentService`, `CourseService` (these contain the ADO.NET code)
- **Controllers:** right-click Controllers → Add → Controller → **MVC Controller – Empty**: `StudentsController`, `CoursesController`
- **Views:** right-click inside a controller action → **Add View** → Razor View

---

## Rules
- Controllers only handle requests and pick views. They call services and never contain SQL.
- Services hold all the SQL and ADO.NET code (`SqlConnection`, `SqlCommand`, `SqlDataReader`).
- **Always use parameterized queries** (`@Email`, `@Id`, and so on). Never build SQL by joining strings, because that allows SQL injection.
- Open connections inside a `using` block so they always close.
- Map each `SqlDataReader` row to a model object yourself.
- Use async methods (`OpenAsync`, `ExecuteReaderAsync`, `ExecuteNonQueryAsync`).
- Register services with dependency injection.

## Pages

### Students
| Action | URL | What it does |
|---|---|---|
| Index | `/Students` | Table of active students, with a search box and a course dropdown filter |
| Details | `/Students/Details/{id}` | Shows one student |
| Create (GET) | `/Students/Create` | Registration form with a course dropdown |
| Create (POST) | `/Students/Create` | Saves, then redirects to Index |
| Edit (GET) | `/Students/Edit/{id}` | Form filled with the student's data |
| Edit (POST) | `/Students/Edit/{id}` | Saves changes, then redirects to Index |
| Delete (GET) | `/Students/Delete/{id}` | "Are you sure?" confirmation page |
| Delete (POST) | `/Students/Delete/{id}` | Soft delete (`IsActive = 0`), then redirects to Index |

### Courses
| Action | URL | What it does |
|---|---|---|
| Index | `/Courses` | Table of courses with the number of students in each |
| Create | `/Courses/Create` | Add a course |
| Edit | `/Courses/Edit/{id}` | Edit a course |
| Delete | `/Courses/Delete/{id}` | Confirm and delete (blocked if the course has students) |

Add **Students** and **Courses** links to the navbar in `_Layout.cshtml`.

## SQL You Will Need to Write
- Select all active students, joined with Courses to get the course name, with optional search by name or email and an optional course filter
- Select one student by id
- Insert a student
- Update a student
- Soft delete a student (update `IsActive` to 0)
- Check whether an email already exists
- Select all courses with a student count (`COUNT` with `GROUP BY`)
- Insert, update and delete a course
- Check whether a course has students before deleting it

## Expected Behaviour
- **Student list:** shows Full Name, Email, Phone, Course and Enrollment Date, with Details, Edit and Delete buttons on each row.
- **Search:** filters by name or email. The course dropdown filters by course.
- **Forms:** show validation messages under each field, and the page doesn't save if anything is invalid.
- **Duplicate email:** the form shows "A student with this email already exists."
- **Not found:** if an id doesn't exist, return the **404** page.
- **Success messages:** after create, edit or delete, show a message on the Index page using `TempData`, for example "Student added successfully."
- **Deleting a course with students:** show the error "Cannot delete a course that has students enrolled."

## Validation (on the Models)
- First name, last name, email, date of birth, gender and course are required.
- Email must be valid.
- Student must be at least 16 years old.
- Use length limits that match the database columns.
- Use the anti-forgery token on every POST form (`[ValidateAntiForgeryToken]`).

## Acceptance Criteria
- [ ] The database is created from your SQL script before any C# code is written.
- [ ] No Entity Framework is used anywhere. All data access is ADO.NET.
- [ ] Every query is parameterized.
- [ ] All student and course pages work.
- [ ] Search and the course filter work.
- [ ] No controller contains SQL.
- [ ] Validation messages show on the forms.
- [ ] Soft delete works, and deleted students don't appear in the list.
- [ ] Success and error messages show after each action.
- [ ] The navbar links to Students and Courses.

## Git
Work on branch `task-03/student-mvc`, make small commits, and open a PR to `main`.
