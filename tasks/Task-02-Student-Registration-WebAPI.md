# Task 02: Student Registration Web API

## Goal
Rebuild the Student Registration backend as an **ASP.NET Core Web API** using **Controllers → Services → Entity Framework Core**, documented with **Swagger**. An Angular front end will use this API in the next task.

## Requirements
- .NET 8 Web API project that uses controllers
- Entity Framework Core with SQL Server (LocalDB is fine)
- Swagger UI enabled
- Layered structure: **Controllers**, **Services** (each with an interface), **Data** (DbContext), **Models** (entities) and **DTOs**

---

## Project Setup in Visual Studio 2022

### 1. Create the project
1. Open Visual Studio and click **Create a new project**.
2. Search for **ASP.NET Core Web API** (C#), select it and click **Next**.
3. Fill in the details:
   - **Project name:** `StudentRegistration.Api`
   - **Location:** your repo folder
   - **Solution name:** `StudentRegistration`
4. Click **Next** and choose these options:
   - **Framework:** .NET 8.0 (Long Term Support)
   - **Authentication type:** None
   - Configure for HTTPS: checked
   - Enable OpenAPI support: checked (this adds Swagger)
   - **Use controllers**: checked (make sure of this)
   - Do not use top-level statements: unchecked
5. Click **Create**.
6. Run it with **F5**. Swagger should open in the browser.
7. Delete the sample `WeatherForecastController` and the `WeatherForecast` class.

### 2. Install NuGet packages
Right-click the project, choose **Manage NuGet Packages**, open the **Browse** tab and install:
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Swashbuckle.AspNetCore` (if it isn't already there)

Pick the **8.x** versions to match .NET 8.

### 3. Create the folders
Right-click the project, choose **Add → New Folder**, and create:
```
Controllers   (already exists)
Services
Services/Interfaces
Data
Models
DTOs
DTOs/Student
DTOs/Course
Middleware
```

### 4. Add the classes
- **Models:** right-click → Add → Class: `Student`, `Course`
- **Data:** `AppDbContext`
- **DTOs/Student:** `StudentCreateDto`, `StudentUpdateDto`, `StudentResponseDto`
- **DTOs/Course:** `CourseCreateDto`, `CourseResponseDto`
- **Services/Interfaces:** right-click → Add → New Item → **Interface**: `IStudentService`, `ICourseService`
- **Services:** `StudentService`, `CourseService`
- **Controllers:** right-click → Add → Controller → **API Controller – Empty**: `StudentsController`, `CoursesController`
- **Middleware:** `ExceptionMiddleware`

### 5. Set up the database
1. Add the connection string to `appsettings.json` (LocalDB).
2. Register the DbContext, the services and CORS in `Program.cs`.
3. Open **Tools → NuGet Package Manager → Package Manager Console** and run:
   - `Add-Migration InitialCreate`
   - `Update-Database`
4. Check the database in **View → SQL Server Object Explorer**.

### 6. Run and test
Press **F5**, Swagger opens, and you can test each endpoint with **Try it out**.

---

## Rules
- Controllers only receive requests and call services. Put no logic in them and never use the DbContext there.
- Services hold all business logic and data access.
- The API accepts and returns **DTOs only**, never entities.
- Use async methods everywhere.
- Register services with dependency injection.

## Entities
**Student:** Id, FirstName, LastName, Email (unique), Phone, DateOfBirth, Gender, Address, CourseId, EnrollmentDate, IsActive

**Course:** Id, Name (unique), Code (unique), DurationMonths

**Relationship:** one Course has many Students. Seed a few courses into the database.

## Endpoints

### Students
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/students` | List students, with search, filter by course and sorting |
| GET | `/api/students/{id}` | Get one student |
| POST | `/api/students` | Register a new student |
| PUT | `/api/students/{id}` | Update a student |
| DELETE | `/api/students/{id}` | Soft delete a student |
| GET | `/api/students/by-course/{courseId}` | Students in a course |

### Courses
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/courses` | List all courses |
| GET | `/api/courses/{id}` | Get one course |
| POST | `/api/courses` | Create a course |
| PUT | `/api/courses/{id}` | Update a course |
| DELETE | `/api/courses/{id}` | Delete a course (not allowed if it has students) |

## Expected Responses

### GET `/api/students?search=ali&courseId=1&sortBy=firstName&sortDir=asc`
All query parameters are optional.

**200 OK**
```json
[
  {
    "id": 1,
    "firstName": "Ali",
    "lastName": "Khan",
    "fullName": "Ali Khan",
    "email": "ali.khan@example.com",
    "phone": "03001234567",
    "dateOfBirth": "2004-05-12",
    "gender": "Male",
    "address": "Lahore",
    "courseId": 1,
    "courseName": "Computer Science",
    "enrollmentDate": "2026-11-26T10:30:00Z"
  }
]
```

### GET `/api/students/{id}`
- **200 OK**: a single student object (same shape as one item above)
- **404 Not Found**:
```json
{ "statusCode": 404, "message": "Student with id 99 was not found." }
```

### POST `/api/students`
**Request body**
```json
{
  "firstName": "Ali",
  "lastName": "Khan",
  "email": "ali.khan@example.com",
  "phone": "03001234567",
  "dateOfBirth": "2004-05-12",
  "gender": "Male",
  "address": "Lahore",
  "courseId": 1
}
```
- **201 Created**: the created student object, plus a `Location` header pointing to `/api/students/{id}`
- **400 Bad Request** (validation failed):
```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": ["The Email field is not a valid e-mail address."],
    "FirstName": ["The FirstName field is required."]
  }
}
```
- **409 Conflict**:
```json
{ "statusCode": 409, "message": "A student with this email already exists." }
```

### PUT `/api/students/{id}`
- **204 No Content**: updated successfully (no body)
- **400 / 404 / 409**: same shapes as above

### DELETE `/api/students/{id}`
- **204 No Content**: student soft deleted
- **404 Not Found**: student doesn't exist

### GET `/api/students/by-course/{courseId}`
- **200 OK**: an array of student objects
- **404 Not Found**: course doesn't exist

### GET `/api/courses`
**200 OK**
```json
[
  { "id": 1, "name": "Computer Science", "code": "CS101", "durationMonths": 48, "studentCount": 12 },
  { "id": 2, "name": "Business Administration", "code": "BA101", "durationMonths": 48, "studentCount": 5 }
]
```

### GET `/api/courses/{id}`
- **200 OK**: a single course object
- **404 Not Found**

### POST `/api/courses`
**Request body**
```json
{ "name": "Software Engineering", "code": "SE101", "durationMonths": 48 }
```
- **201 Created**: the created course object
- **400 Bad Request**: validation errors
- **409 Conflict**: name or code already exists

### PUT `/api/courses/{id}`
- **204 No Content**, or **400 / 404 / 409**

### DELETE `/api/courses/{id}`
- **204 No Content**: deleted
- **404 Not Found**
- **409 Conflict**:
```json
{ "statusCode": 409, "message": "Cannot delete a course that has students enrolled." }
```

### Any unhandled error
**500 Internal Server Error** (from the exception middleware, with no stack trace):
```json
{ "statusCode": 500, "message": "An unexpected error occurred. Please try again later." }
```

> Use the same error shape (`statusCode` + `message`) for 404, 409 and 500. 400 uses the built-in ASP.NET Core validation format.

## Validation and Status Codes
- Required fields, a valid email, length limits, and a minimum age of 16
- **200** OK, **201** Created, **204** No Content
- **400** for invalid input, **404** when a record isn't found
- **409** for a duplicate email, or for deleting a course that has students
- **500** handled by global exception middleware, with a clean error message and no stack trace

## Swagger
- Swagger UI opens at `/swagger`.
- Every endpoint has a summary and shows its possible response codes.
- Every endpoint can be tested from Swagger.

## Other
- Use EF Core migrations to create the database.
- Keep the connection string in `appsettings.json`.
- Enable CORS for the Angular app (`http://localhost:4200`).

## Acceptance Criteria
- [ ] The project runs and Swagger opens.
- [ ] Every endpoint works with correct status codes.
- [ ] No controller uses the DbContext directly.
- [ ] Only DTOs go in and out of the API.
- [ ] Migrations and seed data work.
- [ ] Search, filter by course and sorting work.
- [ ] Soft delete works, and inactive students are hidden from lists.

## Bonus
- AutoMapper
- FluentValidation
- Unit tests for the services
- Logging (Serilog)

## Git
Work on branch `task-02/student-api`, make small commits, and open a PR to `main`.
