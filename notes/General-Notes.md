# General .NET Notes

These notes cover the general .NET and ASP.NET Core concepts you need for the Student Registration tasks: how .NET works, HTTP and REST, MVC, Web API, Entity Framework Core, and the tools we use.

Other notes in this folder:
- [OOPs-Notes.md](OOPs-Notes.md): C# and object-oriented programming
- [SQL-Notes.md](SQL-Notes.md): SQL Server queries
- [ADO.NET-Notes.md](ADO.NET-Notes.md): data access with ADO.NET
- [MVC-Notes.md](MVC-Notes.md): ASP.NET Core MVC in detail

---

## Contents
1. [.NET Overview](#1-net-overview)
2. [How .NET Runs Your Code](#2-how-net-runs-your-code)
3. [Project Files and Structure](#3-project-files-and-structure)
4. [NuGet Packages](#4-nuget-packages)
5. [HTTP Basics](#5-http-basics)
6. [HTTP Status Codes](#6-http-status-codes)
7. [REST APIs](#7-rest-apis)
8. [ASP.NET Core and Program.cs](#8-aspnet-core-and-programcs)
9. [Middleware and the Request Pipeline](#9-middleware-and-the-request-pipeline)
10. [Routing](#10-routing)
11. [The MVC Pattern](#11-the-mvc-pattern)
12. [Controllers and Action Results](#12-controllers-and-action-results)
13. [Model Binding](#13-model-binding)
14. [Validation and ModelState](#14-validation-and-modelstate)
15. [Razor Views](#15-razor-views)
16. [Passing Data to Views](#16-passing-data-to-views)
17. [Web API Specifics](#17-web-api-specifics)
18. [Swagger and OpenAPI](#18-swagger-and-openapi)
19. [Models, DTOs and ViewModels](#19-models-dtos-and-viewmodels)
20. [Layered Architecture](#20-layered-architecture)
21. [Configuration and Environments](#21-configuration-and-environments)
22. [Logging](#22-logging)
23. [CORS](#23-cors)
24. [Entity Framework Core](#24-entity-framework-core)
25. [WPF and MVVM](#25-wpf-and-mvvm)
26. [Git Workflow](#26-git-workflow)
27. [Visual Studio Tips and Debugging](#27-visual-studio-tips-and-debugging)
28. [Naming Conventions and Clean Code](#28-naming-conventions-and-clean-code)
29. [Quick Revision](#29-quick-revision)

---

## 1. .NET Overview
**.NET** is Microsoft's free, open-source platform for building apps: web, desktop, mobile, cloud and more. The main language is **C#**.

| Name | What it is |
|---|---|
| **.NET Framework** | The original version (up to 4.8). Windows only. Still used in old projects |
| **.NET Core** | The cross-platform rewrite (1.0 to 3.1) |
| **.NET 5, 6, 7, 8 ...** | The single, modern .NET. Runs on Windows, Linux and macOS |
| **LTS** | Long Term Support: supported for 3 years. Even numbers (.NET 6, 8, 10) are LTS |
| **ASP.NET Core** | The part of .NET for building web apps and APIs |
| **WPF** | Windows desktop UI framework (Task 01) |

---

## 2. How .NET Runs Your Code
1. You write **C#** code.
2. The **compiler** (Roslyn) turns it into **IL** (Intermediate Language), stored in a `.dll` or `.exe`.
3. When the app runs, the **CLR** (Common Language Runtime) uses the **JIT** (Just-In-Time) compiler to turn IL into machine code.

| Term | Meaning |
|---|---|
| **CLR** | The runtime that runs .NET code. Handles memory, security, exceptions and threads |
| **IL / CIL / MSIL** | The in-between code that every .NET language compiles to |
| **JIT** | Compiles IL to machine code while the app runs |
| **BCL** | Base Class Library: built-in classes like `string`, `List<T>`, `DateTime`, `File` |
| **Managed code** | Code run by the CLR (all normal C#) |
| **Assembly** | A compiled `.dll` or `.exe` |
| **Garbage Collector (GC)** | Frees memory from objects that are no longer used, automatically |

### Garbage collection
- The GC cleans up **memory** automatically. You don't free memory by hand.
- It does **not** close things like database connections or files. That's what `IDisposable` and `using` are for. See [OOPs-Notes.md](OOPs-Notes.md#18-idisposable-and-using).
- Memory is split into **generations** (0, 1, 2). New objects start in Gen 0. Objects that survive move up. Gen 0 is cleaned most often because most objects die young.

### Stack vs heap
| | Stack | Heap |
|---|---|---|
| Stores | Local value types, method calls | Objects (reference types) |
| Cleaned | Automatically when the method ends | By the Garbage Collector |
| Speed | Very fast | Slower |

---

## 3. Project Files and Structure
| File or folder | Purpose |
|---|---|
| `.sln` | **Solution**: a container that groups one or more projects |
| `.csproj` | **Project file**: target framework, NuGet packages and settings |
| `Program.cs` | App entry point: registers services and sets up the pipeline |
| `appsettings.json` | Settings such as connection strings and logging |
| `appsettings.Development.json` | Settings that override the above in Development |
| `Properties/launchSettings.json` | How the app starts locally (URLs, environment) |
| `wwwroot/` | Static files: CSS, JavaScript, images (MVC) |
| `Controllers/`, `Models/`, `Views/` | MVC folders |
| `bin/`, `obj/` | Build output. Never commit these to Git |

---

## 4. NuGet Packages
**NuGet** is the package manager for .NET, like npm for JavaScript.

- **In Visual Studio:** right-click the project → **Manage NuGet Packages** → **Browse**.
- **From the command line:** `dotnet add package PackageName`.
- Installed packages are listed in the `.csproj` file.
- Keep package versions matching your .NET version (8.x packages for .NET 8).

Useful `dotnet` commands:
| Command | Does |
|---|---|
| `dotnet new webapi` / `dotnet new mvc` | Create a project |
| `dotnet build` | Compile |
| `dotnet run` | Build and run |
| `dotnet test` | Run unit tests |
| `dotnet restore` | Download packages |

---

## 5. HTTP Basics
Web apps and APIs talk over **HTTP**. The browser or client sends a **request**, and the server sends back a **response**.

**A request has:**
- a **method** (GET, POST, ...)
- a **URL** (`/api/students/5`)
- **headers** (for example `Content-Type: application/json`)
- an optional **body** (the data, usually JSON)

**A response has:**
- a **status code** (200, 404, ...)
- **headers**
- an optional **body**

### HTTP methods
| Method | Purpose | Has a body | Safe (doesn't change data) | Idempotent (same result if repeated) |
|---|---|---|---|---|
| `GET` | Read data | No | Yes | Yes |
| `POST` | Create new data | Yes | No | No |
| `PUT` | Replace / update data | Yes | No | Yes |
| `PATCH` | Partly update data | Yes | No | No |
| `DELETE` | Delete data | Usually no | No | Yes |

### Query string vs route vs body
| Where | Example | Use for |
|---|---|---|
| Route | `/api/students/5` | Which item (the id) |
| Query string | `/api/students?search=ali&courseId=2` | Filters, search, sorting |
| Body | JSON in a POST or PUT | The data to save |

---

## 6. HTTP Status Codes
| Range | Meaning |
|---|---|
| **1xx** | Informational |
| **2xx** | Success |
| **3xx** | Redirect |
| **4xx** | Client error (the request was wrong) |
| **5xx** | Server error (the server failed) |

| Code | Name | Used in our project when |
|---|---|---|
| **200** | OK | A GET or PUT succeeded |
| **201** | Created | A POST created a student or course |
| **204** | No Content | An update or delete succeeded with nothing to return |
| **302** | Found (redirect) | MVC redirects to Index after saving |
| **400** | Bad Request | Validation failed |
| **401** | Unauthorized | Not logged in |
| **403** | Forbidden | Logged in, but not allowed |
| **404** | Not Found | The id doesn't exist |
| **409** | Conflict | Duplicate email, or deleting a course with students |
| **500** | Internal Server Error | An unhandled exception |

---

## 7. REST APIs
**REST** is a common style for designing web APIs.

Rules:
- Use **nouns** for URLs, not verbs: `/api/students`, not `/api/getStudents`.
- Use **plural** names: `/api/students`, `/api/courses`.
- Use the **HTTP method** to show the action.
- Return the right **status code**.
- **Stateless**: each request carries everything the server needs. The server doesn't remember earlier requests.
- Usually send and receive **JSON**.

| Action | Method and URL |
|---|---|
| List all | `GET /api/students` |
| Get one | `GET /api/students/5` |
| Create | `POST /api/students` |
| Update | `PUT /api/students/5` |
| Delete | `DELETE /api/students/5` |
| Related data | `GET /api/students/by-course/2` |

---

## 8. ASP.NET Core and Program.cs
`Program.cs` is where the app starts. It has two parts:

```csharp
var builder = WebApplication.CreateBuilder(args);

// 1. Register services (dependency injection)
builder.Services.AddControllersWithViews();          // MVC (AddControllers() for Web API)
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// 2. Set up the request pipeline (middleware)
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```
- **Before `Build()`:** add services.
- **After `Build()`:** add middleware, in the right order.

---

## 9. Middleware and the Request Pipeline
**Middleware** are steps that every request passes through, in order. Each step can do something, pass the request on with `next()`, or stop and return a response.

```
Request →  Exception handler → HTTPS redirect → Static files → Routing → CORS → Auth → Controller
Response ←        ←                  ←               ←            ←         ←      ←      ←
```

**Order matters.** For example, the exception handler must come first so it can catch errors from everything after it, and `UseCors` must come before the controllers.

| Middleware | Does |
|---|---|
| `UseExceptionHandler` / custom exception middleware | Catches errors and returns a clean response |
| `UseHttpsRedirection` | Redirects HTTP to HTTPS |
| `UseStaticFiles` | Serves files from `wwwroot` |
| `UseRouting` | Works out which endpoint matches the URL |
| `UseCors` | Allows calls from other origins (Angular) |
| `UseAuthentication` / `UseAuthorization` | Who you are / what you're allowed to do |
| `UseSwagger` / `UseSwaggerUI` | Swagger documentation |

### Custom middleware
```csharp
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error");
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { statusCode = 500, message = "An unexpected error occurred." });
        }
    }
}

// Program.cs (first in the pipeline)
app.UseMiddleware<ExceptionMiddleware>();
```

---

## 10. Routing
**Routing** connects a URL to a controller action.

### Conventional routing (MVC)
One pattern in `Program.cs` covers all controllers:
```
{controller=Home}/{action=Index}/{id?}

/Students/Edit/5   →  StudentsController.Edit(5)
/Students          →  StudentsController.Index()
```

### Attribute routing (Web API)
Routes are written on the controller and actions:
```csharp
[Route("api/[controller]")]          // api/students
public class StudentsController : ControllerBase
{
    [HttpGet]                         // GET api/students
    [HttpGet("{id:int}")]             // GET api/students/5
    [HttpGet("by-course/{courseId}")] // GET api/students/by-course/2
}
```
- `[controller]` is replaced by the controller name without "Controller".
- `{id:int}` is a **route constraint**: it only matches whole numbers.
- `{id?}` means the value is optional.

---

## 11. The MVC Pattern
**MVC** (Model-View-Controller) splits an app into the **Model** (data and rules), the **View** (the HTML the user sees) and the **Controller** (handles the request, calls services and picks the view).

After a successful form POST, redirect instead of returning a view (the **PRG pattern**), so a refresh doesn't submit the form again.

The full notes are in [MVC-Notes.md](MVC-Notes.md).

---

## 12. Controllers and Action Results
| | MVC controller | API controller |
|---|---|---|
| Base class | `Controller` | `ControllerBase` |
| Returns | HTML views | JSON data |
| Attribute | (none needed) | `[ApiController]` |
| Routing | Usually conventional | Attribute routing |

### Common results
| Method | Returns | Used in |
|---|---|---|
| `View(model)` | An HTML page | MVC |
| `RedirectToAction("Index")` | A redirect (302) | MVC |
| `PartialView()` | Part of a page | MVC |
| `Ok(data)` | 200 with JSON | API |
| `CreatedAtAction(...)` | 201 with a `Location` header | API |
| `NoContent()` | 204 | API |
| `BadRequest(...)` | 400 | API |
| `NotFound()` | 404 | Both |
| `Conflict(...)` | 409 | API |

`IActionResult` can return any of these. `ActionResult<T>` also says what data type is returned on success, which helps Swagger.

---

## 13. Model Binding
**Model binding** fills action parameters from the request automatically.

| Attribute | Reads from | Example |
|---|---|---|
| `[FromRoute]` | The URL path | `/api/students/{id}` |
| `[FromQuery]` | The query string | `?search=ali` |
| `[FromBody]` | The request body (JSON) | POST and PUT data in an API |
| `[FromForm]` | Form fields | MVC form posts |
| `[FromHeader]` | A request header | |
| `[FromServices]` | The DI container | |

With `[ApiController]`, these are mostly worked out for you: complex types come from the body, and simple types from the route or query string.

---

## 14. Validation and ModelState
Put **data annotations** on the model, DTO or ViewModel:

| Attribute | Rule |
|---|---|
| `[Required]` | Must have a value |
| `[StringLength(50)]` / `[MaxLength(50)]` | Maximum length |
| `[EmailAddress]` | Valid email |
| `[Phone]` | Valid phone number |
| `[Range(1, 120)]` | Number within a range |
| `[RegularExpression("...")]` | Must match a pattern |
| `[Compare("Password")]` | Must match another property |
| `[Display(Name = "First Name")]` | Label shown in views |

### Checking it
```csharp
// MVC: check by hand
if (!ModelState.IsValid)
    return View(model);   // shows the form again with error messages

// Add your own error (for example, duplicate email)
ModelState.AddModelError("Email", "A student with this email already exists.");
```
In a Web API with `[ApiController]`, invalid models return **400** automatically.

For rules like "at least 16 years old", write a **custom validation attribute** (inherit from `ValidationAttribute`) or implement `IValidatableObject`.

---

## 15. Razor Views
**Razor** mixes C# into HTML in `.cshtml` files. `@model` sets the view's data type, and `@` switches to C#. Razor HTML-encodes its output automatically, which protects against XSS.

`_Layout.cshtml` is the master page, `_ViewStart.cshtml` sets the layout, and `_ViewImports.cshtml` holds shared `@using` lines and tag helpers. Tag helpers (`asp-for`, `asp-action`, `asp-validation-for`) produce the correct HTML for forms and links.

See [MVC-Notes.md](MVC-Notes.md#11-razor-syntax) for Razor syntax, layouts, partial views and tag helpers.

---

## 16. Passing Data to Views
| Way | Lives for | Use for |
|---|---|---|
| **Model** (`View(model)`) | This request | The main data (recommended) |
| **ViewData** / **ViewBag** | This request | Small extra values, such as dropdown lists |
| **TempData** | Until it's read, even across a redirect | Success messages after a redirect |

See [MVC-Notes.md](MVC-Notes.md#15-passing-data-to-views) for details.

---

## 17. Web API Specifics
- Inherit from `ControllerBase` and add `[ApiController]` and `[Route("api/[controller]")]`.
- `[ApiController]` gives you automatic 400 responses for invalid models and smarter model binding.
- Return **DTOs**, never EF entities.
- Use `[ProducesResponseType]` so Swagger shows every possible response.

```csharp
[HttpGet("{id:int}")]
[ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<StudentResponseDto>> GetById(int id)
{
    var student = await _studentService.GetByIdAsync(id);
    return student is null ? NotFound() : Ok(student);
}
```

### JSON
- ASP.NET Core uses `System.Text.Json`.
- C# `PascalCase` properties become `camelCase` in JSON by default (`FirstName` → `firstName`).

---

## 18. Swagger and OpenAPI
- **OpenAPI** is a standard way to describe an API (its endpoints, inputs and outputs).
- **Swagger UI** is a web page built from that description. You can read about and **test** every endpoint in the browser.
- In .NET, the **Swashbuckle** package creates both.

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```
Open `https://localhost:<port>/swagger`. Click an endpoint, then **Try it out**, then **Execute**.

To show your `/// <summary>` comments in Swagger, turn on `GenerateDocumentationFile` in the `.csproj` and call `IncludeXmlComments` in `AddSwaggerGen`.

**Postman** is another popular tool for testing APIs.

---

## 19. Models, DTOs and ViewModels
| Type | Purpose | Used in |
|---|---|---|
| **Entity / Model** | Matches a database table | EF Core, ADO.NET |
| **DTO** (Data Transfer Object) | Shapes data going in or out of an API | Web API (Task 02) |
| **ViewModel** | Shapes data for one view | MVC |

Why not just return the entity?
- It may contain fields the client shouldn't see or change (`IsActive`, internal ids).
- Navigation properties can cause loops when converted to JSON.
- Create, update and read often need different fields.
- The API stays the same even if the database changes.

Mapping between them can be done by hand or with **AutoMapper**.

---

## 20. Layered Architecture
```
Presentation   →   Controllers, Views
Business       →   Services (logic, rules)
Data Access    →   DbContext (EF) or ADO.NET code
Database       →   SQL Server
```
Each layer talks **only to the layer below it**, through **interfaces**.

Why:
- Each layer has one job (Single Responsibility).
- You can change one layer without breaking the others. For example, Task 02 uses EF and Task 03 uses ADO.NET, but the controllers look almost the same.
- It's easier to test.

The **Repository pattern** adds one more layer between services and the database, so services don't know how data is stored.

---

## 21. Configuration and Environments
Settings are read from several places, and later ones override earlier ones:

1. `appsettings.json`
2. `appsettings.{Environment}.json` (for example `appsettings.Development.json`)
3. User secrets (development only)
4. Environment variables
5. Command-line arguments

```csharp
var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
var value = builder.Configuration["MySection:MyKey"];
```

### Environments
- Set by `ASPNETCORE_ENVIRONMENT` (in `launchSettings.json` when running locally).
- Common values: `Development`, `Staging`, `Production`.
- Check it with `app.Environment.IsDevelopment()`.
- Show Swagger and detailed errors **only in Development**.

**Never commit real passwords** to Git. Use user secrets or environment variables for them.

---

## 22. Logging
ASP.NET Core has built-in logging through `ILogger<T>`, received with DI.

```csharp
public class StudentService : IStudentService
{
    private readonly ILogger<StudentService> _logger;

    public StudentService(ILogger<StudentService> logger) => _logger = logger;

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting student {StudentId}", id);
    }
}
```

| Level | Use for |
|---|---|
| `Trace`, `Debug` | Detailed info while developing |
| `Information` | Normal events ("Student created") |
| `Warning` | Something unexpected but not broken |
| `Error` | A failure in one operation |
| `Critical` | The whole app is failing |

Use placeholders (`{StudentId}`) instead of string joining, so logs can be searched. **Serilog** is a popular library for writing logs to files and other places.

---

## 23. CORS
Browsers block a web page from calling an API on a **different origin** (a different domain, port or protocol), unless the API allows it. This is **CORS** (Cross-Origin Resource Sharing).

Angular runs on `http://localhost:4200` and the API runs on another port, so the API must allow Angular:
```csharp
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()));

app.UseCors("AllowAngular");
```
Only browsers enforce CORS. Swagger and Postman aren't affected.

---

## 24. Entity Framework Core
**EF Core** is an **ORM** (Object-Relational Mapper). It maps C# classes to database tables, so you can use LINQ instead of writing SQL. It's built on ADO.NET.

| Term | Meaning |
|---|---|
| `DbContext` | Represents a session with the database. Our `AppDbContext` |
| `DbSet<T>` | A table: `DbSet<Student> Students` |
| Entity | A class mapped to a table |
| Migration | A C# file that describes a database change |
| Navigation property | A link to related data: `student.Course`, `course.Students` |

### Development approaches
There are three ways to connect your C# classes and the database. The difference is **which one you create first**.

```
Code First:      C# classes  ──(migrations)──►  Database
Database First:  Database    ──(scaffolding)──► C# classes
Model First:     Visual diagram (.edmx) ──────►  Database + C# classes   (old EF6 only)
```

### 1. Code First
You write the C# classes first. EF creates and updates the database from them using **migrations**. Used in **Task 02**.

**Steps:**
1. Write the entity classes (`Student`, `Course`).
2. Create a `DbContext` class with a `DbSet` for each table.
3. Configure rules with **data annotations** or the **Fluent API**.
4. Add the connection string and register the DbContext in `Program.cs`.
5. Run `Add-Migration InitialCreate` to create the migration.
6. Run `Update-Database` to create the database.
7. When you change a class later, run `Add-Migration <Name>` and `Update-Database` again.

```csharp
public class Course
{
    public int Id { get; set; }                       // "Id" becomes the primary key by convention
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DurationMonths { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();   // one course, many students
}

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public int CourseId { get; set; }                 // foreign key
    public Course Course { get; set; } = null!;       // navigation property
}

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasIndex(s => s.Email).IsUnique();
        modelBuilder.Entity<Student>().Property(s => s.FirstName).HasMaxLength(50).IsRequired();

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Name = "Computer Science", Code = "CS101", DurationMonths = 48 });
    }
}
```

**Conventions** (rules EF follows without being told):
- A property named `Id` or `<ClassName>Id` is the primary key.
- An `int` primary key becomes an identity column.
- A property named `<NavigationName>Id` (like `CourseId`) is the foreign key.
- The table name comes from the `DbSet` name (`Students`).

**Data annotations vs Fluent API:**
| | Data annotations | Fluent API |
|---|---|---|
| Where | Attributes on the class (`[Required]`, `[MaxLength(50)]`) | Code in `OnModelCreating` |
| Good for | Simple rules, also used for validation | Everything, including indexes, relationships and seed data |
| Keeps classes clean | No | Yes |
| Wins if both are used | | Fluent API |

**Pros:** the database is versioned with your code, changes are easy to share with the team through Git, and you mostly work in C#.
**Cons:** less control over the exact database design, and migrations need care on shared or live databases.

### 2. Database First
You create the database first (in SQL Server), then EF **generates** the C# classes and DbContext from it. This is common when the database already exists or a DBA designs it.

**Steps:**
1. Create the database and tables in SQL Server.
2. Install `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools` and `Microsoft.EntityFrameworkCore.Design`.
3. Run the scaffold command in the Package Manager Console:
   ```
   Scaffold-DbContext "Server=(localdb)\mssqllocaldb;Database=StudentRegistrationDb;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context AppDbContext
   ```
4. Move the connection string from the generated DbContext into `appsettings.json`, and register the DbContext in `Program.cs`.
5. When the database changes, run the same command again with `-Force` to regenerate the classes.

| Scaffold option | Does |
|---|---|
| `-OutputDir Models` | Folder for the entity classes |
| `-ContextDir Data` | Folder for the DbContext |
| `-Context AppDbContext` | Name of the DbContext class |
| `-Tables Students,Courses` | Only generate these tables |
| `-DataAnnotations` | Use attributes instead of the Fluent API where possible |
| `-Force` | Overwrite existing files |

**Don't edit the generated classes**, because `-Force` overwrites your changes. The generated classes are `partial`, so add extra code in a **separate partial class file** with the same name, or use ViewModels and DTOs.

**Pros:** full control over the database design, and it works with existing databases.
**Cons:** you must regenerate after every database change, and changes are tracked in SQL scripts, not migrations.

### 3. Model First
You draw the tables and relationships in a **visual designer**, which creates an `.edmx` file. EF then generates the database and the classes from the diagram.

- Only available in the **old Entity Framework 6** (.NET Framework).
- **Not supported in EF Core.** You may still see it in older projects.

### Comparison
| | Code First | Database First | Model First |
|---|---|---|---|
| Start with | C# classes | The database | A visual diagram (`.edmx`) |
| Database created by | Migrations | You (SQL) | Generated from the diagram |
| Classes created by | You | Scaffolding | Generated from the diagram |
| Database changes | `Add-Migration` + `Update-Database` | Change the database, then scaffold again | Change the diagram |
| EF Core support | Yes | Yes | No (EF6 only) |
| Best for | New projects | Existing databases, DBA-designed databases | Old EF6 projects |
| In our tasks | Task 02 (Web API) | | |

### Data access approaches in .NET
EF Core isn't the only way to work with a database. These are the main options:

| | ADO.NET | Dapper | EF Core |
|---|---|---|---|
| What it is | Built-in, low-level data access | Small library on top of ADO.NET (a "micro-ORM") | Full ORM |
| SQL | You write it | You write it | Generated from LINQ |
| Mapping rows to objects | Manual | Automatic | Automatic |
| Change tracking and migrations | No | No | Yes |
| Speed | Fastest | Almost as fast as ADO.NET | Slightly slower |
| Amount of code | Most | Little | Least for normal CRUD |
| In our tasks | Task 03 (MVC) | | Task 02 (Web API) |

Database First doesn't always mean EF. In Task 03 we create the database first and then use **ADO.NET** with hand-written models. See [ADO.NET-Notes.md](ADO.NET-Notes.md).

### Loading related data
| Approach | How | When the data loads |
|---|---|---|
| **Eager loading** | `.Include(s => s.Course)` | In the same query (recommended) |
| **Explicit loading** | `await _context.Entry(student).Reference(s => s.Course).LoadAsync();` | Later, when you ask for it |
| **Lazy loading** | Needs the `Proxies` package and `virtual` navigation properties | Automatically, the first time you use the property |

Lazy loading is easy to misuse: looping over 100 students and reading `student.Course` can run 101 queries (the **N+1 problem**). Prefer eager loading.

### Common operations
```csharp
var all = await _context.Students.Where(s => s.IsActive).ToListAsync();
var one = await _context.Students.FindAsync(id);
var withCourse = await _context.Students.Include(s => s.Course).ToListAsync();

_context.Students.Add(student);
await _context.SaveChangesAsync();      // nothing is saved until this is called

student.FirstName = "Sara";
await _context.SaveChangesAsync();      // EF tracks changes and runs an UPDATE

_context.Students.Remove(student);
await _context.SaveChangesAsync();
```

### Things to know
- **`SaveChanges`** sends all pending changes to the database in one transaction.
- **Change tracking:** EF remembers loaded entities and works out what changed. Use `AsNoTracking()` for read-only queries, as it's faster.
- **`Include`** loads related data (eager loading). Without it, `student.Course` is null.
- **Deferred execution:** a LINQ query doesn't run until you call `ToListAsync()`, `FirstOrDefaultAsync()` and so on.
- **`IQueryable` vs `IEnumerable`:** filtering on an `IQueryable` runs in SQL. Filtering on an `IEnumerable` runs in C# memory after all rows are loaded.
- **Fluent API** (`OnModelCreating`) configures keys, relationships, indexes and seed data (`HasData`).
- Register the DbContext as **scoped** with `AddDbContext`.

### Migration commands (Package Manager Console)
| Command | Does |
|---|---|
| `Add-Migration Name` | Creates a migration from your model changes |
| `Update-Database` | Applies migrations to the database |
| `Remove-Migration` | Removes the last migration (if not applied) |
| `Scaffold-DbContext` | Creates models from an existing database |

---

## 25. WPF and MVVM
**WPF** (Windows Presentation Foundation) builds Windows desktop apps. The UI is written in **XAML**. Used in Task 01.

**MVVM** (Model-View-ViewModel) is the pattern used with WPF:

| Part | Job |
|---|---|
| **Model** | The data (`Student`) |
| **View** | The XAML screen |
| **ViewModel** | Holds the data and commands the View binds to |

| Concept | Meaning |
|---|---|
| **Data binding** | `{Binding FirstName}` connects a control to a ViewModel property |
| **INotifyPropertyChanged** | Tells the UI to refresh when a property changes |
| **ObservableCollection<T>** | A list that tells the UI when items are added or removed |
| **ICommand** | Connects a button to a ViewModel method, without code-behind |

---

## 26. Git Workflow
| Command | Does |
|---|---|
| `git clone <url>` | Copy a repo to your machine |
| `git status` | Show changed files |
| `git checkout -b task-03/student-mvc` | Create and switch to a new branch |
| `git add .` | Stage all changes |
| `git commit -m "Add Student service"` | Save a snapshot |
| `git push -u origin <branch>` | Upload your branch |
| `git pull` | Get the latest changes |
| `git log --oneline` | Show history |

### Our workflow
1. Create a branch for each task: `task-0X/short-name`.
2. Make **small commits** with clear messages ("Add Courses table script", not "changes").
3. Push the branch and open a **Pull Request** to `main`.
4. Fix the review comments, then the PR is merged.

### .gitignore
Never commit `bin/`, `obj/`, `.vs/`, or files with passwords. Use the Visual Studio `.gitignore` template (`dotnet new gitignore`).

---

## 27. Visual Studio Tips and Debugging
| Shortcut | Does |
|---|---|
| `F5` | Run with the debugger |
| `Ctrl + F5` | Run without the debugger |
| `F9` | Add or remove a breakpoint |
| `F10` | Step over (run the line) |
| `F11` | Step into (go inside the method) |
| `Shift + F11` | Step out of the method |
| `F12` | Go to definition |
| `Ctrl + .` | Quick fixes (add `using`, implement interface, ...) |
| `Ctrl + K, Ctrl + D` | Format the document |
| `Ctrl + Shift + B` | Build |
| `Ctrl + ,` | Search for a file, class or method |

### Debugging
- Set a **breakpoint**, run with **F5**, and the app pauses there.
- Hover over variables, or use the **Locals**, **Watch** and **Immediate** windows to see values.
- Right-click a breakpoint to add a **condition** (for example, `id == 5`).
- Read the **Output** window and the exception message first. It usually says exactly what went wrong.

---

## 28. Naming Conventions and Clean Code
| Item | Convention | Example |
|---|---|---|
| Class, method, property | PascalCase | `StudentService`, `GetByIdAsync`, `FirstName` |
| Interface | `I` + PascalCase | `IStudentService` |
| Local variable, parameter | camelCase | `student`, `courseId` |
| Private field | `_camelCase` | `_studentService` |
| Constant | PascalCase | `MinimumAge` |
| Async method | ends with `Async` | `CreateAsync` |
| Controller | plural + `Controller` | `StudentsController` |
| Database table | plural, PascalCase | `Students` |

### Clean code habits
- Give things clear names. `GetActiveStudentsAsync` is better than `GetData`.
- Keep methods short. Each should do one thing.
- Don't repeat code (**DRY**: Don't Repeat Yourself). Move it into a method.
- Keep it simple (**KISS**: Keep It Simple, Stupid).
- Don't build features before you need them (**YAGNI**: You Aren't Gonna Need It).
- Remove unused code and `using` lines.
- Comment **why**, not what. Good names should explain what.

---

## 29. Quick Revision

**1. What is the difference between .NET Framework and .NET (Core)?**
.NET Framework is the old, Windows-only version. .NET (Core, and .NET 5 onwards) is the modern, cross-platform, open-source version, and it's faster.

**2. What are the CLR, IL and JIT?**
C# compiles to IL. When the app runs, the CLR runs it, and the JIT compiler turns IL into machine code. The CLR also handles memory, exceptions and threads.

**3. What is the Garbage Collector?**
It frees memory from objects that are no longer used, automatically. It doesn't close connections or files, so use `using` for those.

**4. What is middleware? Why does its order matter?**
A step in the request pipeline that every request passes through. Each step runs in the order it's added, so the exception handler must come first and CORS must come before the controllers.

**5. What is the difference between `AddControllers` and `AddControllersWithViews`?**
`AddControllers` is for Web APIs only (no views). `AddControllersWithViews` adds Razor view support for MVC.

**6. What is the difference between conventional and attribute routing?**
Conventional routing uses one pattern in `Program.cs` for all controllers (MVC). Attribute routing puts the route on each controller and action (Web API).

**7. What is the difference between `Controller` and `ControllerBase`?**
`ControllerBase` has everything needed for APIs. `Controller` inherits from it and adds view support (`View()`, `ViewBag`, `TempData`).

**8. What does `[ApiController]` do?**
It returns 400 automatically for invalid models, works out binding sources, and requires attribute routing.

**9. What is model binding?**
Filling action parameters from the request (route, query string, body or form) automatically.

**10. What is the difference between ViewData, ViewBag and TempData?**
ViewData (a dictionary) and ViewBag (dynamic) pass data to the view for the current request only. TempData survives one redirect, so it's used for success messages.

**11. What is the PRG pattern?**
Post-Redirect-Get: after a successful POST, redirect to a GET page. This stops a refresh from submitting the form twice.

**12. What is the difference between PUT and PATCH?**
PUT replaces the whole item. PATCH changes only the fields you send.

**13. What is the difference between 401 and 403?**
401 means you aren't logged in. 403 means you're logged in but not allowed to do this.

**14. What is REST?**
A style for APIs: noun-based URLs, HTTP methods for actions, correct status codes, stateless requests, and usually JSON.

**15. What is a DTO, and why use one?**
An object that shapes the data going in or out of an API. It hides internal fields, avoids JSON loops, and keeps the API stable when the database changes.

**16. What is Swagger?**
A web page, generated from the OpenAPI description of an API, that documents every endpoint and lets you test them in the browser.

**17. What is CORS?**
A browser rule that blocks pages from calling an API on a different origin unless the API allows it. We allow `http://localhost:4200` for Angular.

**18. What is the difference between Code First and Database First?**
Code First: write C# classes and create the database with migrations. Database First: create the database first, then generate the classes from it.

**19. What does `SaveChanges` do?**
It sends all the changes EF has tracked (inserts, updates, deletes) to the database in one transaction.

**20. What is the difference between `IQueryable` and `IEnumerable` in EF?**
Filters on `IQueryable` are turned into SQL and run in the database. Filters on `IEnumerable` run in memory after the data is loaded, which can be much slower.

**21. What is `AsNoTracking()`?**
It tells EF not to track the loaded entities. It's faster for read-only queries.

**22. What is MVVM?**
Model-View-ViewModel, the pattern used in WPF. The View binds to the ViewModel, which holds the data and commands, so there's little code-behind.

**23. How do environments work in ASP.NET Core?**
`ASPNETCORE_ENVIRONMENT` sets the environment (Development, Staging, Production). `appsettings.{Environment}.json` overrides the base settings, and code can check `app.Environment.IsDevelopment()`.

**24. What is Model First? Is it in EF Core?**
You draw the model in a visual designer (`.edmx`), and EF generates the database and classes from it. It's only in the old EF6, not in EF Core.

**25. What is a migration?**
A C# file that describes a change to the database. `Add-Migration` creates it from your class changes, and `Update-Database` applies it.

**26. What is the difference between data annotations and the Fluent API?**
Data annotations are attributes on the class, good for simple rules. The Fluent API is code in `OnModelCreating` that can configure everything, and it wins if both are used.

**27. What is the difference between eager, explicit and lazy loading?**
Eager loads related data in the same query with `Include`. Explicit loads it later when you ask. Lazy loads it automatically when you first use the property, which can cause the N+1 problem.

**28. What is the difference between ADO.NET, Dapper and EF Core?**
ADO.NET is low-level: you write SQL and map rows yourself. Dapper also uses your SQL but maps rows for you. EF Core is a full ORM that generates SQL from LINQ and tracks changes.
