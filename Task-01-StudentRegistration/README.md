# Task 01: Student Registration System

A WPF desktop application that lets school office staff register new students and look up their records. Student data is stored in a Microsoft SQL Server database, so it is kept permanently and is still available after the application is closed.

**Tech stack:** C\#, WPF, Entity Framework Core, Microsoft SQL Server (Express)

## Features

- **Add Student:** enter First Name, Last Name, Email, Phone, Date of Birth, Gender, Course and Address, then Save or Clear the form.  
- **Validation before saving:**  
  - All fields are required.  
  - Email must be in a valid format and must not already be registered (case-insensitive).  
  - Date of birth cannot be in the future.  
- **Clear feedback:** a confirmation message when a student is saved, and a clear error message when something is wrong.  
- **View Students:** a table showing ID, Full Name, Email and Course, with a Refresh button to pick up newly added records and a View Details button to open **Student Details**.  
- **Student Details:** a separate, read-only screen showing a student's complete information.  
- **Graceful error handling:** if SQL Server is stopped or unreachable, the app shows a friendly message instead of crashing.

## Prerequisites

| Requirement | Notes |
| :---- | :---- |
| Windows 10 or 11 | WPF runs on Windows only |
| Visual Studio 2022 or later | With the **.NET desktop development** workload |
| .NET SDK matching the project's target framework | The project targets `net10.0-windows` |
| SQL Server Express | Default instance name `SQLEXPRESS`; LocalDB or a full SQL Server instance also works with a changed connection string |

## Setup

### 1\. Get the code

```
git clone <repository-url>
cd <repository-folder>
git checkout task-01/student-registration
```

Open `Task-01-StudentRegistration/Task-01-StudentRegistration.sln` in Visual Studio.

### 2\. Check the connection string

The connection string is defined in `StudentContext.cs`:

```
Server=localhost\SQLEXPRESS;Database=StudentRegistrationDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True
```

### 3\. Make sure SQL Server is running

Open `services.msc` and check that **SQL Server (SQLEXPRESS)** has the status *Running*. Start it if it doesn't.

### 4\. Create the database with EF migrations

The database is created through migrations, not by hand. In Visual Studio, open **Tools → NuGet Package Manager → Package Manager Console**, make sure the default project is `Task-01-StudentRegistration`, and run:

```
Update-Database
```

This creates the `StudentRegistrationDb` database and the `Students` table, including a unique index on `Email`.

### 5\. Build and run

1. Choose **Build → Rebuild Solution** and confirm there are no errors.  
2. Press **F5** (or **Ctrl+F5** to run without the debugger).

## How to use the application

1. **Main window:** choose **Add Student** or **View Students**.  
2. **Add Student:** fill in every field and click **Save**. A confirmation message appears when the student is saved, and the form clears. Click **Clear** to empty the form without saving.  
3. **View Students:** the table lists all registered students. Click **Refresh** to reload the list after adding records.  
4. **Student Details:** select a student in the **View Students** and click **View Details** to see their full information. The details screen is view-only.

## Project structure

| File | Purpose |
| :---- | :---- |
| `Student.cs` | Student model (entity) |
| `StudentContext.cs` | EF Core `DbContext`, connection string and unique email index |
| `StudentService.cs` | Validation, duplicate-email check, saving and loading students; turns database errors into friendly messages (`StudentServiceException`) |
| `MainWindow.xaml` / `.cs` | Landing screen with navigation buttons |
| `AddStudent.xaml` / `.cs` | Add Student form |
| `ViewStudents.xaml` / `.cs` | Student list with View Details and Refresh |
| `StudentDetailsWindow.xaml` / `.cs` | Read-only student details |
| `Migrations/` | EF Core migrations that create the database schema |

## Error handling

All database access goes through `StudentService`, which catches database and connection errors and reports them as a `StudentServiceException` with a user-friendly message. The screens show that message in a dialog and keep running. This covers:

- SQL Server stopped or unreachable  
- Duplicate email addresses (checked before saving, and again by the unique index in case two saves happen at once)  
- Invalid or missing input

## Unit Tests

The ability to unit tests was also added, as it was out of scope of the task in hand, there is only a simple unit test to verify if data entry obeys the rules set.