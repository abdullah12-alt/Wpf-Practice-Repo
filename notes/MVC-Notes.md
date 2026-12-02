# ASP.NET Core MVC Notes

These notes cover ASP.NET Core MVC in detail. You need them for Task 03 (Student Registration MVC app). For general .NET, HTTP and Web API topics, see [General-Notes.md](General-Notes.md). For data access, see [ADO.NET-Notes.md](ADO.NET-Notes.md).

---

## Contents
1. [What Is MVC?](#1-what-is-mvc)
2. [Request Lifecycle](#2-request-lifecycle)
3. [Project Structure](#3-project-structure)
4. [Program.cs for MVC](#4-programcs-for-mvc)
5. [Routing](#5-routing)
6. [Controllers and Actions](#6-controllers-and-actions)
7. [Action Results](#7-action-results)
8. [Models and ViewModels](#8-models-and-viewmodels)
9. [Model Binding](#9-model-binding)
10. [Validation](#10-validation)
11. [Razor Syntax](#11-razor-syntax)
12. [Layouts, ViewStart and ViewImports](#12-layouts-viewstart-and-viewimports)
13. [Partial Views and View Components](#13-partial-views-and-view-components)
14. [Tag Helpers](#14-tag-helpers)
15. [Passing Data to Views](#15-passing-data-to-views)
16. [Forms: The Create Flow](#16-forms-the-create-flow)
17. [Dropdown Lists](#17-dropdown-lists)
18. [Edit and Delete Flows](#18-edit-and-delete-flows)
19. [Search and Filter](#19-search-and-filter)
20. [Security](#20-security)
21. [Error Handling and 404 Pages](#21-error-handling-and-404-pages)
22. [Static Files and Bootstrap](#22-static-files-and-bootstrap)
23. [Filters](#23-filters)
24. [Session and Cookies](#24-session-and-cookies)
25. [MVC vs Web API vs Razor Pages](#25-mvc-vs-web-api-vs-razor-pages)
26. [Common Mistakes](#26-common-mistakes)
27. [Quick Revision](#27-quick-revision)

---

## 1. What Is MVC?
**MVC** (Model-View-Controller) is a design pattern that splits an app into three parts, so each part has one job.

| Part | Job | In our project |
|---|---|---|
| **Model** | The data and its rules | `Student`, `Course` |
| **View** | The HTML the user sees | `Views/Students/Index.cshtml` |
| **Controller** | Handles the request, calls services, chooses the view | `StudentsController` |

**ASP.NET Core MVC** is Microsoft's framework for building web apps with this pattern. The server builds the HTML and sends it to the browser (server-side rendering).

Benefits:
- **Separation of concerns:** UI, logic and data are kept apart.
- **Easier testing:** controllers and services can be tested without a browser.
- **Easier teamwork:** one person can work on views while another works on controllers.

---

## 2. Request Lifecycle
What happens when the user opens `/Students/Details/5`:

1. The browser sends `GET /Students/Details/5`.
2. The request passes through the **middleware** pipeline.
3. **Routing** matches the URL to `StudentsController.Details(5)`.
4. The DI container creates the controller and gives it `IStudentService`.
5. **Model binding** sets `id = 5`.
6. **Filters** run (if any).
7. The **action** runs and calls the service.
8. The action returns `View(student)`.
9. The **Razor view engine** finds `Views/Students/Details.cshtml` and turns it into HTML.
10. The HTML goes back through the middleware to the browser.

---

## 3. Project Structure
The **ASP.NET Core Web App (Model-View-Controller)** template creates:

| Folder or file | Purpose |
|---|---|
| `Controllers/` | Controller classes (`HomeController`) |
| `Models/` | Model and ViewModel classes (`ErrorViewModel`) |
| `Views/` | Razor views, one folder per controller |
| `Views/Home/` | Views for `HomeController` |
| `Views/Shared/` | Views used by many controllers: `_Layout`, `Error`, partials |
| `Views/_ViewStart.cshtml` | Sets the default layout |
| `Views/_ViewImports.cshtml` | Shared `@using` lines and tag helpers |
| `wwwroot/` | Static files: `css/`, `js/`, `lib/` (Bootstrap, jQuery) |
| `Program.cs` | Services and middleware |
| `appsettings.json` | Settings and connection strings |

### How MVC finds a view
For `return View();` inside `StudentsController.Edit`, MVC looks in this order:
1. `Views/Students/Edit.cshtml`
2. `Views/Shared/Edit.cshtml`

If neither exists, you get an "InvalidOperationException: The view 'Edit' was not found" error. This is called **convention over configuration**: if you follow the naming rules, MVC finds things by itself.

---

## 4. Program.cs for MVC
```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseService, CourseService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```
- `AddControllersWithViews()` adds MVC with Razor view support.
- In Development, you get the detailed error page. In Production, users see the friendly `/Home/Error` page.

---

## 5. Routing
### Conventional routing
The default route pattern:
```
{controller=Home}/{action=Index}/{id?}
```
| URL | Controller | Action | id |
|---|---|---|---|
| `/` | Home | Index | |
| `/Students` | Students | Index | |
| `/Students/Create` | Students | Create | |
| `/Students/Edit/5` | Students | Edit | 5 |

- `=Home` and `=Index` are **default values**.
- `?` means `id` is **optional**.
- Extra values become query string parameters: `/Students?search=ali`.

### Attribute routing in MVC
You can also use attributes in MVC for custom URLs:
```csharp
[Route("students/course/{courseId:int}")]
public async Task<IActionResult> ByCourse(int courseId) { ... }
```

### Route constraints
| Constraint | Matches |
|---|---|
| `{id:int}` | Whole numbers only |
| `{id:min(1)}` | 1 or more |
| `{name:alpha}` | Letters only |
| `{date:datetime}` | A date |

### Generating URLs
Never type URLs by hand in views. Use tag helpers or `Url.Action`, so links keep working if routes change:
```cshtml
<a asp-controller="Students" asp-action="Edit" asp-route-id="@student.Id">Edit</a>
```

---

## 6. Controllers and Actions
- A controller is a class that ends in `Controller` and inherits from `Controller`.
- Each **public method** is an **action** that a URL can reach.
- Use **plural** names: `StudentsController`, `CoursesController`.

```csharp
public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _studentService.GetAllAsync();
        return View(students);
    }
}
```

### HTTP method attributes
| Attribute | Action runs for |
|---|---|
| `[HttpGet]` | GET requests (the default) |
| `[HttpPost]` | POST requests (form submits) |
| `[HttpPut]`, `[HttpDelete]` | Rare in MVC, because HTML forms only send GET and POST |

### Same name, GET and POST
Forms usually have two actions with the same name:
```csharp
[HttpGet]
public IActionResult Create() { ... }        // shows the empty form

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Student student) { ... }   // saves the form
```

When both actions would have the same parameters (like Delete), use `[ActionName]`:
```csharp
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id) { ... }
```

### Other attributes
| Attribute | Does |
|---|---|
| `[NonAction]` | A public method that isn't an action |
| `[ActionName("Name")]` | Changes the action name used in URLs |

---

## 7. Action Results
| Method | Result type | Does |
|---|---|---|
| `View()` / `View(model)` | `ViewResult` | Shows a view, optionally with data |
| `View("Name", model)` | `ViewResult` | Shows a view with a different name |
| `PartialView("_Name", model)` | `PartialViewResult` | Shows a partial view only |
| `RedirectToAction("Index")` | `RedirectToActionResult` | Redirects to another action (302) |
| `RedirectToAction("Details", new { id = 5 })` | `RedirectToActionResult` | Redirect with route values |
| `Redirect("/some/url")` | `RedirectResult` | Redirects to a URL |
| `NotFound()` | `NotFoundResult` | 404 |
| `BadRequest()` | `BadRequestResult` | 400 |
| `Json(data)` | `JsonResult` | Returns JSON (for AJAX calls) |
| `Content("text")` | `ContentResult` | Returns plain text |
| `File(bytes, "application/pdf")` | `FileResult` | Returns a file download |

Return type `IActionResult` lets one action return different results:
```csharp
public async Task<IActionResult> Details(int id)
{
    var student = await _studentService.GetByIdAsync(id);
    if (student == null)
        return NotFound();

    return View(student);
}
```

Use `nameof(Index)` instead of the string `"Index"`, so the compiler catches typos:
```csharp
return RedirectToAction(nameof(Index));
```

---

## 8. Models and ViewModels
| Type | What it is |
|---|---|
| **Model / entity** | Matches a database table (`Student`) |
| **ViewModel** | Holds exactly what one view needs. It can combine several models or add extra fields |

Example: the student form needs the student fields **and** the list of courses for the dropdown:
```csharp
public class StudentFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    // ... other student fields ...

    [Required]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    public IEnumerable<SelectListItem> Courses { get; set; } = [];
}
```

When to use a ViewModel:
- The view needs data from more than one model.
- The view needs extra things like dropdown lists.
- You want to hide fields the user shouldn't change (like `IsActive`).

**In Task 03** we keep it simple: models are used directly in views, and dropdown lists go in `ViewBag`.

---

## 9. Model Binding
Model binding fills action parameters from the request automatically. In MVC, it looks at **form fields**, then **route values**, then the **query string**.

### Matching by name
The `name` of each form field must match the property name:
```html
<input name="FirstName" value="Ali" />
<input name="CourseId" value="2" />
```
```csharp
public async Task<IActionResult> Create(Student student)   // student.FirstName = "Ali", student.CourseId = 2
```
Tag helpers (`asp-for`) set the right `name` for you.

### Simple parameters
```csharp
// /Students?search=ali&courseId=2
public async Task<IActionResult> Index(string? search, int? courseId)
```
Make optional parameters **nullable** (`int?`), or a missing value becomes `0`.

### Overposting
If a model has fields the user shouldn't set (like `IsActive` or `EnrollmentDate`), a user can add them to the form by hand, and model binding will accept them. This is **overposting**.

Ways to prevent it:
- Use a **ViewModel** without those fields (best).
- Set those fields yourself in the service, ignoring what came from the form.
- Use `[Bind("FirstName,LastName,Email,...")]` to list the allowed fields.

---

## 10. Validation
### Server-side validation
Add attributes to the model:
```csharp
public class Student
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    [MinimumAge(16)]
    public DateTime DateOfBirth { get; set; }
}
```
Check it in the POST action. **Always check `ModelState.IsValid`**, even with client-side validation, because users can turn off JavaScript.
```csharp
if (!ModelState.IsValid)
    return View(student);   // shows the form again with the errors and the user's input
```

### Adding your own errors
For rules that need the database, like a duplicate email:
```csharp
if (await _studentService.EmailExistsAsync(student.Email))
{
    ModelState.AddModelError(nameof(Student.Email), "A student with this email already exists.");
    return View(student);
}
```
Use an empty string as the key (`AddModelError("", "...")`) for an error that isn't about one field. It shows in the validation summary.

### Custom validation attribute
```csharp
public class MinimumAgeAttribute : ValidationAttribute
{
    private readonly int _minimumAge;

    public MinimumAgeAttribute(int minimumAge)
    {
        _minimumAge = minimumAge;
        ErrorMessage = $"Student must be at least {minimumAge} years old.";
    }

    public override bool IsValid(object? value)
    {
        if (value is not DateTime dob) return false;
        return dob <= DateTime.Today.AddYears(-_minimumAge);
    }
}
```

### Client-side validation
The template includes **jQuery Validation**. It checks the same attributes in the browser before the form is sent, so the user sees errors instantly. Add this at the bottom of form views:
```cshtml
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
Custom attributes like `MinimumAge` only run on the server unless you write extra JavaScript. That's fine for Task 03.

### Showing errors in the view
```cshtml
<div asp-validation-summary="ModelOnly" class="text-danger"></div>   <!-- errors not tied to a field -->
<span asp-validation-for="Email" class="text-danger"></span>         <!-- error for one field -->
```
| `asp-validation-summary` value | Shows |
|---|---|
| `All` | Every error |
| `ModelOnly` | Only errors not tied to a field |
| `None` | Nothing |

---

## 11. Razor Syntax
Razor lets you write C# inside HTML in `.cshtml` files.

| Syntax | Use | Example |
|---|---|---|
| `@expression` | Output a value | `@student.FirstName` |
| `@(expression)` | Output a longer expression | `@(student.FirstName + " " + student.LastName)` |
| `@{ ... }` | C# code block | `@{ var count = Model.Count(); }` |
| `@if`, `@foreach`, `@switch` | Control flow | see below |
| `@model Type` | Sets the view's model type | `@model List<Student>` |
| `@using` | Import a namespace | `@using StudentRegistration.Mvc.Models` |
| `@* ... *@` | Razor comment (not sent to the browser) | `@* TODO *@` |
| `@:` or `<text>` | Plain text inside a code block | `@:No students found` |
| `@@` | A literal `@` | `info@@example.com` |

```cshtml
@model List<Student>

@if (!Model.Any())
{
    <p>No students found.</p>
}
else
{
    <table class="table table-striped">
        <thead>
            <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Enrolled</th>
                <th></th>
            </tr>
        </thead>
        <tbody>
            @foreach (var student in Model)
            {
                <tr>
                    <td>@student.FirstName @student.LastName</td>
                    <td>@student.Email</td>
                    <td>@student.EnrollmentDate.ToString("dd MMM yyyy")</td>
                    <td>
                        <a asp-action="Details" asp-route-id="@student.Id" class="btn btn-sm btn-info">Details</a>
                        <a asp-action="Edit" asp-route-id="@student.Id" class="btn btn-sm btn-warning">Edit</a>
                        <a asp-action="Delete" asp-route-id="@student.Id" class="btn btn-sm btn-danger">Delete</a>
                    </td>
                </tr>
            }
        </tbody>
    </table>
}
```

### HTML encoding
Razor **encodes** everything it outputs, so `<script>` typed by a user is shown as text and doesn't run. This protects against **XSS**.

`@Html.Raw(value)` turns encoding off. **Never use it with user input.**

### Display helpers
| Helper | Shows |
|---|---|
| `@Html.DisplayNameFor(m => m.FirstName)` | The label, using `[Display(Name = ...)]` |
| `@Html.DisplayFor(m => m.DateOfBirth)` | The value, formatted using `[DataType]` |

---

## 12. Layouts, ViewStart and ViewImports
### _Layout.cshtml
The **layout** is the master page. It holds the parts every page shares: the `<head>`, navbar, footer, CSS and scripts.
```cshtml
<!DOCTYPE html>
<html>
<head>
    <title>@ViewData["Title"] - Student Registration</title>
    <link rel="stylesheet" href="~/lib/bootstrap/dist/css/bootstrap.min.css" />
</head>
<body>
    <nav class="navbar navbar-expand navbar-dark bg-dark">
        <a class="navbar-brand" asp-controller="Home" asp-action="Index">Student Registration</a>
        <a class="nav-link" asp-controller="Students" asp-action="Index">Students</a>
        <a class="nav-link" asp-controller="Courses" asp-action="Index">Courses</a>
    </nav>

    <main class="container">
        @RenderBody()
    </main>

    <script src="~/lib/jquery/dist/jquery.min.js"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```
| Part | Does |
|---|---|
| `@RenderBody()` | Where each view's content goes |
| `@RenderSectionAsync("Scripts", required: false)` | Where a view's `@section Scripts { ... }` goes |
| `~/` | The root of `wwwroot` |

Set the page title from each view:
```cshtml
@{
    ViewData["Title"] = "Students";
}
```

### _ViewStart.cshtml
Runs before every view. It sets the default layout:
```cshtml
@{
    Layout = "_Layout";
}
```
A view can use a different layout, or none, by setting `Layout` itself.

### _ViewImports.cshtml
Shared lines for every view, so you don't repeat them:
```cshtml
@using StudentRegistration.Mvc
@using StudentRegistration.Mvc.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```
Without the `@addTagHelper` line, tag helpers like `asp-for` don't work.

---

## 13. Partial Views and View Components
### Partial views
A **partial view** is a reusable piece of a page. By convention, the name starts with `_`.
```cshtml
<!-- Views/Shared/_AlertMessages.cshtml -->
@if (TempData["Success"] != null)
{
    <div class="alert alert-success">@TempData["Success"]</div>
}
@if (TempData["Error"] != null)
{
    <div class="alert alert-danger">@TempData["Error"]</div>
}
```
```cshtml
<!-- Use it anywhere -->
<partial name="_AlertMessages" />
```
**In Task 03:** a good place for success and error messages, or for form fields shared by Create and Edit (`_StudentForm.cshtml`).

### View components
A **view component** is like a partial view with its own logic, for example a navbar badge that loads the number of students from a service. It has a class (inherits `ViewComponent`) and a view. Not needed for Task 03.

---

## 14. Tag Helpers
Tag helpers are `asp-` attributes that run on the server and produce the correct HTML.

| Tag helper | On | Does |
|---|---|---|
| `asp-controller`, `asp-action` | `<a>`, `<form>` | Builds the URL |
| `asp-route-id` (or any `asp-route-*`) | `<a>`, `<form>` | Adds a route or query value |
| `asp-for` | `<input>`, `<label>`, `<select>`, `<textarea>` | Binds to a model property: sets `name`, `id`, `value`, type and validation attributes |
| `asp-items` | `<select>` | Fills the dropdown options |
| `asp-validation-for` | `<span>` | Shows one field's error |
| `asp-validation-summary` | `<div>` | Shows a list of errors |
| `asp-append-version` | `<link>`, `<script>`, `<img>` | Adds a version so browsers load the newest file |
| `<partial name="...">` | | Renders a partial view |
| `<environment include="Development">` | | Shows content only in some environments |

### What `asp-for` does
```cshtml
<input asp-for="Email" class="form-control" />
```
becomes:
```html
<input class="form-control" type="email" id="Email" name="Email" value="ali@example.com"
       data-val="true" data-val-required="The Email field is required." ... />
```
It chooses the input `type` from the property type and `[DataType]` attribute: `DateTime` → `datetime-local`, `[DataType(DataType.Date)]` → `date`, `bool` → `checkbox`, `[EmailAddress]` → `email`.

### Tag helpers vs HTML helpers
| Tag helper (newer, recommended) | HTML helper (older) |
|---|---|
| `<input asp-for="Email" />` | `@Html.TextBoxFor(m => m.Email)` |
| `<label asp-for="Email"></label>` | `@Html.LabelFor(m => m.Email)` |
| `<span asp-validation-for="Email"></span>` | `@Html.ValidationMessageFor(m => m.Email)` |
| `<a asp-action="Edit" asp-route-id="1">Edit</a>` | `@Html.ActionLink("Edit", "Edit", new { id = 1 })` |

Tag helpers look like normal HTML, so they're easier to read and style.

---

## 15. Passing Data to Views
| Way | Type | Lives for | Use for |
|---|---|---|---|
| **Model** (`View(model)`) | Strongly typed | This request | The main data (recommended) |
| **ViewData** | Dictionary: `ViewData["Title"]` | This request | Small extra values like the page title |
| **ViewBag** | Dynamic: `ViewBag.Courses` | This request | Small extra values, such as dropdown lists |
| **TempData** | Dictionary | Until it's read, even across one redirect | Success messages after a redirect |

- ViewData and ViewBag share the same storage. `ViewBag.Title` and `ViewData["Title"]` are the same value.
- ViewBag and ViewData have **no compile-time checking**. A typo gives null, not an error. Prefer the model.
- TempData is stored in a cookie by default. It's deleted once read. Use `TempData.Keep()` or `TempData.Peek()` to keep it.

```csharp
TempData["Success"] = "Student added successfully.";
return RedirectToAction(nameof(Index));
```

---

## 16. Forms: The Create Flow
### Controller
```csharp
// GET: /Students/Create
[HttpGet]
public async Task<IActionResult> Create()
{
    await LoadCoursesAsync();
    return View();
}

// POST: /Students/Create
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Student student)
{
    if (await _studentService.EmailExistsAsync(student.Email))
        ModelState.AddModelError(nameof(Student.Email), "A student with this email already exists.");

    if (!ModelState.IsValid)
    {
        await LoadCoursesAsync(student.CourseId);   // the dropdown must be filled again
        return View(student);
    }

    await _studentService.CreateAsync(student);
    TempData["Success"] = "Student added successfully.";
    return RedirectToAction(nameof(Index));          // PRG pattern
}
```

### View (`Views/Students/Create.cshtml`)
```cshtml
@model Student
@{
    ViewData["Title"] = "Register Student";
}

<h2>Register Student</h2>

<form asp-action="Create" method="post">
    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

    <div class="mb-3">
        <label asp-for="FirstName" class="form-label"></label>
        <input asp-for="FirstName" class="form-control" />
        <span asp-validation-for="FirstName" class="text-danger"></span>
    </div>

    <!-- ... the other fields ... -->

    <div class="mb-3">
        <label asp-for="CourseId" class="form-label"></label>
        <select asp-for="CourseId" asp-items="ViewBag.Courses" class="form-select">
            <option value="">-- Select a course --</option>
        </select>
        <span asp-validation-for="CourseId" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Save</button>
    <a asp-action="Index" class="btn btn-secondary">Cancel</a>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

### PRG pattern (Post-Redirect-Get)
After a **successful** POST, always **redirect**. If you return a view instead, refreshing the page asks to submit the form again and can create a duplicate student. When validation **fails**, return the view so the user sees the errors and keeps their input.

---

## 17. Dropdown Lists
Use `SelectList` to turn a list of objects into dropdown options:
```csharp
private async Task LoadCoursesAsync(int? selectedCourseId = null)
{
    var courses = await _courseService.GetAllAsync();
    ViewBag.Courses = new SelectList(courses, "Id", "Name", selectedCourseId);
    //                                         value  text    selected
}
```
```cshtml
<select asp-for="CourseId" asp-items="ViewBag.Courses" class="form-select">
    <option value="">-- Select a course --</option>
</select>
```
- The empty first `<option>` makes the user choose. With `[Required]`, choosing nothing gives a validation error.
- **Reload the list every time you return the view**, including when validation fails. ViewBag is empty on the POST request.

### Gender dropdown
For a fixed list:
```cshtml
<select asp-for="Gender" class="form-select">
    <option value="">-- Select --</option>
    <option>Male</option>
    <option>Female</option>
    <option>Other</option>
</select>
```
With an enum, use `asp-items="Html.GetEnumSelectList<Gender>()"`.

---

## 18. Edit and Delete Flows
### Edit
```csharp
[HttpGet]
public async Task<IActionResult> Edit(int id)
{
    var student = await _studentService.GetByIdAsync(id);
    if (student == null) return NotFound();

    await LoadCoursesAsync(student.CourseId);
    return View(student);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Student student)
{
    if (id != student.Id) return BadRequest();

    if (!ModelState.IsValid)
    {
        await LoadCoursesAsync(student.CourseId);
        return View(student);
    }

    bool updated = await _studentService.UpdateAsync(student);
    if (!updated) return NotFound();

    TempData["Success"] = "Student updated successfully.";
    return RedirectToAction(nameof(Index));
}
```
The Edit form needs the Id in a hidden field so it's posted back:
```cshtml
<input type="hidden" asp-for="Id" />
```
When checking for a duplicate email on Edit, **exclude the student being edited**. Otherwise saving without changing the email says "already exists".

### Delete
Delete uses two steps: a GET page that asks "Are you sure?", and a POST that deletes. **Never delete on a GET request.** Links can be opened by browsers, crawlers or prefetching without the user meaning to.
```csharp
[HttpGet]
public async Task<IActionResult> Delete(int id)
{
    var student = await _studentService.GetByIdAsync(id);
    if (student == null) return NotFound();
    return View(student);
}

[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    bool deleted = await _studentService.DeleteAsync(id);   // soft delete
    if (!deleted) return NotFound();

    TempData["Success"] = "Student deleted successfully.";
    return RedirectToAction(nameof(Index));
}
```
```cshtml
<h3>Are you sure you want to delete @Model.FirstName @Model.LastName?</h3>

<form asp-action="Delete" method="post">
    <input type="hidden" asp-for="Id" />
    <button type="submit" class="btn btn-danger">Delete</button>
    <a asp-action="Index" class="btn btn-secondary">Cancel</a>
</form>
```

### Student pages summary
| Action | GET | POST | View |
|---|---|---|---|
| Index | List with search and filter | | `Index.cshtml` |
| Details | Show one | | `Details.cshtml` |
| Create | Empty form | Validate, save, redirect | `Create.cshtml` |
| Edit | Filled form | Validate, update, redirect | `Edit.cshtml` |
| Delete | Confirmation page | Soft delete, redirect | `Delete.cshtml` |

---

## 19. Search and Filter
Use a form with `method="get"`, so the search values go in the query string. The URL can then be bookmarked and shared, and refreshing doesn't resubmit anything.

```cshtml
<form asp-action="Index" method="get" class="row g-2 mb-3">
    <div class="col-md-5">
        <input type="text" name="search" value="@ViewBag.Search" class="form-control" placeholder="Search by name or email" />
    </div>
    <div class="col-md-4">
        <select name="courseId" asp-items="ViewBag.Courses" class="form-select">
            <option value="">All courses</option>
        </select>
    </div>
    <div class="col-md-3">
        <button type="submit" class="btn btn-primary">Search</button>
        <a asp-action="Index" class="btn btn-secondary">Clear</a>
    </div>
</form>
```
```csharp
public async Task<IActionResult> Index(string? search, int? courseId)
{
    var students = await _studentService.GetAllAsync(search, courseId);

    ViewBag.Search = search;
    await LoadCoursesAsync(courseId);   // keeps the chosen course selected

    return View(students);
}
```
This gives URLs like `/Students?search=ali&courseId=2`.

---

## 20. Security
### CSRF (Cross-Site Request Forgery)
Another website could trick a logged-in user's browser into posting a form to your site. **Anti-forgery tokens** stop this:
- The `<form>` tag helper adds a hidden token automatically.
- Put `[ValidateAntiForgeryToken]` on **every POST action**.
- Or apply it to the whole app: `builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));`

### XSS (Cross-Site Scripting)
A user enters `<script>` in a field, and it runs in other users' browsers. Razor **encodes output automatically**, so this is blocked, unless you use `Html.Raw` with user input.

### Overposting
Users can add extra fields to a form. Use ViewModels, `[Bind]`, or set sensitive fields on the server. See [section 9](#9-model-binding).

### SQL injection
Always use parameterized queries in services. See [ADO.NET-Notes.md](ADO.NET-Notes.md#8-parameters).

### Other habits
- Never trust client-side validation alone. Always check `ModelState.IsValid`.
- Never use GET to change data.
- Don't show exception details to users in Production.

---

## 21. Error Handling and 404 Pages
| Environment | What users see |
|---|---|
| Development | The **developer exception page**, with the full error and stack trace |
| Production | The friendly `/Home/Error` page, set by `UseExceptionHandler("/Home/Error")` |

### Not found
Return `NotFound()` when an id doesn't exist. To show a friendly page for 404s (and other status codes) instead of a blank browser error:
```csharp
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
```
Then add a `StatusCode` action and view that shows a message such as "Page not found".

### Showing errors to users
For expected problems (duplicate email, course has students), don't throw exceptions to the user. Show a friendly message with `ModelState.AddModelError` or `TempData["Error"]`.

---

## 22. Static Files and Bootstrap
- Files in `wwwroot` are served directly: `wwwroot/css/site.css` is at `/css/site.css`.
- `app.UseStaticFiles()` must be in `Program.cs`.
- `~/` in a view means the root of `wwwroot`.
- The template includes **Bootstrap** (CSS layout and components) and **jQuery** in `wwwroot/lib`.

### Bootstrap classes you'll use
| Class | Does |
|---|---|
| `container` | Centred page content with margins |
| `row`, `col-md-6` | Grid layout |
| `mb-3`, `mt-2`, `p-3` | Margin and padding |
| `form-label`, `form-control`, `form-select` | Form styling |
| `btn btn-primary`, `btn-secondary`, `btn-danger`, `btn-sm` | Buttons |
| `table table-striped table-hover` | Tables |
| `alert alert-success`, `alert-danger` | Messages |
| `text-danger` | Red text (validation errors) |
| `navbar` | Top navigation bar |

---

## 23. Filters
**Filters** run code before or after an action, without repeating it in every action.

| Filter | Runs | Example |
|---|---|---|
| Authorization | First, checks access | `[Authorize]` |
| Resource | Before model binding | Caching |
| Action | Before and after the action | Logging, checking `ModelState` |
| Exception | When an action throws | Showing an error page |
| Result | Before and after the view runs | Adding headers |

`[ValidateAntiForgeryToken]` and `[Authorize]` are both filters. Apply a filter to one action, a whole controller, or the whole app. Not needed for Task 03 beyond `[ValidateAntiForgeryToken]`.

---

## 24. Session and Cookies
HTTP is **stateless**: the server forgets you after each request. These keep data between requests:

| | Cookie | Session |
|---|---|---|
| Stored on | The browser | The server (the browser keeps only an id cookie) |
| Size | Small (about 4 KB) | Larger |
| Safe for sensitive data | No | Better |
| Setup | Built in | `AddSession()` and `UseSession()` |

TempData uses a cookie by default. Not needed for Task 03.

---

## 25. MVC vs Web API vs Razor Pages
| | MVC | Web API | Razor Pages |
|---|---|---|---|
| Returns | HTML views | JSON | HTML pages |
| Organised by | Controllers + views | Controllers | One page = `.cshtml` + `PageModel` |
| Base class | `Controller` | `ControllerBase` | `PageModel` |
| Routing | Conventional (usually) | Attribute | Folder path |
| Best for | Larger web apps with many related pages | Back ends for Angular, React or mobile apps | Simple, page-focused sites |
| Our task | Task 03 | Task 02 | |

---

## 26. Common Mistakes
| Mistake | What happens | Fix |
|---|---|---|
| View in the wrong folder or with the wrong name | "The view was not found" | `Views/{Controller}/{Action}.cshtml` |
| Missing `@addTagHelper` in `_ViewImports` | `asp-` attributes do nothing | Add the line |
| Not checking `ModelState.IsValid` | Invalid data is saved | Always check it on POST |
| Not reloading `ViewBag.Courses` after a failed POST | Dropdown is empty or throws an error | Load it before every `return View(...)` |
| Returning `View()` after a successful POST | Refresh submits the form again | `RedirectToAction` (PRG) |
| Missing hidden `Id` in the Edit form | Id is 0 on POST; nothing is updated | `<input type="hidden" asp-for="Id" />` |
| Deleting on GET | Data deleted by accident | Confirmation page + POST |
| Missing `[ValidateAntiForgeryToken]` | CSRF risk | Add it to every POST |
| Non-nullable optional parameter (`int courseId`) | Missing value becomes 0 | Use `int?` |
| Duplicate-email check doesn't exclude the current student on Edit | "Already exists" for the student's own email | Exclude the current Id |
| Missing `_ValidationScriptsPartial` | No client-side validation | Add it in `@section Scripts` |
| Using `Html.Raw` with user input | XSS risk | Let Razor encode it |
| SQL or DbContext in the controller | Breaks the layering rules | Move it to the service |

---

## 27. Quick Revision

**1. What is MVC?**
A pattern that splits an app into Model (data), View (UI) and Controller (handles requests). It keeps each part separate and easier to test.

**2. What happens when a request reaches an MVC app?**
Middleware → routing finds the controller and action → the controller is created with DI → model binding fills the parameters → filters → the action runs → the view is rendered into HTML → the response is sent.

**3. How does MVC find a view?**
It looks for `Views/{Controller}/{Action}.cshtml`, then `Views/Shared/{Action}.cshtml`.

**4. What is the default route?**
`{controller=Home}/{action=Index}/{id?}`. Home and Index are defaults, and id is optional.

**5. What is the difference between `View()` and `RedirectToAction()`?**
`View()` renders a page in the current request. `RedirectToAction()` tells the browser to make a new GET request to another action.

**6. What is the PRG pattern, and why use it?**
Post-Redirect-Get: after a successful POST, redirect to a GET page. It stops a refresh from submitting the form twice.

**7. What is a ViewModel?**
A class shaped for one view. It can combine models, add things like dropdown lists, and leave out fields the user shouldn't change.

**8. What is model binding?**
Filling action parameters from form fields, route values and the query string automatically, by matching names.

**9. What is overposting, and how do you stop it?**
A user adds extra fields to a form to set values they shouldn't. Stop it with ViewModels, `[Bind]`, or by setting sensitive fields on the server.

**10. Why check `ModelState.IsValid` when there is client-side validation?**
Client-side validation can be turned off or skipped. Server-side validation is the real protection.

**11. What is the difference between ViewData, ViewBag and TempData?**
ViewData (dictionary) and ViewBag (dynamic) pass data to the view for one request and share storage. TempData survives one redirect, so it's used for messages after PRG.

**12. What does `_Layout.cshtml` do?**
It's the master page with the shared HTML (head, navbar, footer). Each view is rendered where `@RenderBody()` is.

**13. What are `_ViewStart` and `_ViewImports` for?**
`_ViewStart` runs before every view and sets the layout. `_ViewImports` holds shared `@using` lines and the `@addTagHelper` line.

**14. What is a partial view?**
A reusable piece of a view, like a form or alert messages, included with `<partial name="..." />`.

**15. What is the difference between a partial view and a view component?**
A partial view only renders data it's given. A view component has its own class and logic, and can load its own data.

**16. What are tag helpers?**
`asp-` attributes that run on the server and produce correct HTML, such as `asp-for`, `asp-action` and `asp-validation-for`.

**17. What does `[ValidateAntiForgeryToken]` do?**
It checks the hidden token added to forms, which prevents CSRF attacks from other websites.

**18. Why should you never delete on a GET request?**
GET links can be followed by browsers, crawlers or prefetching without the user meaning to. Changes should use POST, with a confirmation page for deletes.

**19. How does Razor protect against XSS?**
It HTML-encodes everything it outputs, so user input is shown as text and never runs as script.

**20. Why use `method="get"` for the search form?**
The values go in the URL, so results can be bookmarked and shared, and refreshing doesn't resubmit a form.

**21. What is the difference between MVC, Web API and Razor Pages?**
MVC returns HTML using controllers and views. Web API returns JSON for front ends like Angular. Razor Pages pairs one page with its own `PageModel`, which suits simpler sites.

**22. What are filters?**
Code that runs before or after actions without repeating it, such as `[Authorize]`, `[ValidateAntiForgeryToken]`, logging and exception filters.
