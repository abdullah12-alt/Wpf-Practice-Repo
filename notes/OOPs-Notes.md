# OOP Notes for C# and .NET

These notes cover the object-oriented programming (OOP) concepts you need for the Student Registration tasks (WPF, Web API and MVC). Each topic has a short explanation and a small example from our project.

---

## Contents
1. [Class and Object](#1-class-and-object)
2. [Fields and Properties](#2-fields-and-properties)
3. [Constructors](#3-constructors)
4. [Access Modifiers](#4-access-modifiers)
5. [The Four Pillars of OOP](#5-the-four-pillars-of-oop)
6. [Encapsulation](#6-encapsulation)
7. [Inheritance](#7-inheritance)
8. [Polymorphism](#8-polymorphism)
9. [Abstraction and Abstract Classes](#9-abstraction-and-abstract-classes)
10. [Interfaces](#10-interfaces)
11. [Abstract Class vs Interface](#11-abstract-class-vs-interface)
12. [Static Members](#12-static-members)
13. [Value Types vs Reference Types](#13-value-types-vs-reference-types)
14. [Enums](#14-enums)
15. [Nullable Types](#15-nullable-types)
16. [Generics and Collections](#16-generics-and-collections)
17. [Exception Handling](#17-exception-handling)
18. [IDisposable and using](#18-idisposable-and-using)
19. [async and await](#19-async-and-await)
20. [LINQ](#20-linq)
21. [Attributes](#21-attributes)
22. [Dependency Injection](#22-dependency-injection)
23. [SOLID Principles](#23-solid-principles)
24. [Where Each Concept Is Used in the Project](#24-where-each-concept-is-used-in-the-project)
25. [Quick Revision](#25-quick-revision)

---

## 1. Class and Object
- A **class** is a blueprint. It describes what data something has and what it can do.
- An **object** is a real instance created from that class, using `new`.

```csharp
public class Student
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

var student = new Student { FirstName = "Ali", LastName = "Khan" };
```
`Student` is the class. `student` is an object.

---

## 2. Fields and Properties
- A **field** is a variable inside a class. Keep fields `private`.
- A **property** is how other code reads or changes that data safely, using `get` and `set`.

```csharp
public class Course
{
    private int _durationMonths;          // field

    public int DurationMonths             // property with a check
    {
        get => _durationMonths;
        set
        {
            if (value <= 0) throw new ArgumentException("Duration must be greater than 0");
            _durationMonths = value;
        }
    }

    public string Name { get; set; }      // auto-property (C# creates the field for you)
    public string FullName => $"{Name}";  // read-only computed property
}
```

---

## 3. Constructors
A **constructor** runs when an object is created. It has the same name as the class and no return type.

- **Default constructor:** takes no parameters.
- **Parameterized constructor:** takes values to set up the object.
- **Constructor chaining:** one constructor calls another with `this(...)`.
- **Base constructor:** a child class calls the parent's constructor with `base(...)`.

```csharp
public class Student
{
    public string FirstName { get; set; }
    public DateTime EnrollmentDate { get; set; }

    public Student()                       // default
    {
        EnrollmentDate = DateTime.Now;
    }

    public Student(string firstName) : this()   // chaining
    {
        FirstName = firstName;
    }
}
```

In our services, the constructor is where dependencies are received (see [Dependency Injection](#22-dependency-injection)).

---

## 4. Access Modifiers
They control **who can see** a class or member.

| Modifier | Who can access it |
|---|---|
| `public` | Everyone |
| `private` | Only the same class (the default for members) |
| `protected` | The same class and child classes |
| `internal` | Only code in the same project (assembly). The default for classes |
| `protected internal` | Same project, or child classes anywhere |
| `private protected` | Child classes, but only in the same project |

Rule of thumb: make things `private` unless they need to be wider.

---

## 5. The Four Pillars of OOP
| Pillar | One-line meaning |
|---|---|
| **Encapsulation** | Hide the data and control access to it |
| **Inheritance** | A class reuses another class's code |
| **Polymorphism** | One name, many forms |
| **Abstraction** | Show only what's needed and hide the details |

---

## 6. Encapsulation
Keep data `private` and expose it only through properties or methods that can check it. This protects the object from invalid values.

```csharp
public class Student
{
    private string _email;

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Invalid email");
            _email = value;
        }
    }
}
```
**In the project:** services hide how data is saved. The controller just calls `CreateAsync(...)` and doesn't know whether EF or ADO.NET is used underneath.

---

## 7. Inheritance
A **child (derived) class** gets the members of a **parent (base) class** and can add its own. C# allows only **one base class**, but a class can implement many interfaces.

```csharp
public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}

public class Student : Person
{
    public int CourseId { get; set; }
}
```
- `base` refers to the parent class.
- `sealed` stops a class from being inherited.
- Every class inherits from `System.Object`. That's why every object has `ToString()`, `Equals()` and `GetHashCode()`.

**In the project:** `StudentsController : Controller` (MVC) and `StudentsController : ControllerBase` (Web API) inherit helper methods like `View()`, `Ok()` and `NotFound()`.

---

## 8. Polymorphism
"Many forms": the same method name behaves differently.

### Compile-time polymorphism (method overloading)
The same method name with different parameters, in the same class.
```csharp
public Task<Student?> FindAsync(int id) { ... }
public Task<Student?> FindAsync(string email) { ... }
```

### Run-time polymorphism (method overriding)
A child class replaces a parent method marked `virtual`, using `override`.
```csharp
public class Person
{
    public virtual string GetInfo() => FullName;
}

public class Student : Person
{
    public override string GetInfo() => $"{FullName} (Course {CourseId})";
}

Person p = new Student();
p.GetInfo();   // calls the Student version
```
- `virtual`: can be overridden.
- `override`: replaces the parent version.
- `new`: hides the parent method (avoid this; it's confusing).

**In the project:** a variable of type `IStudentService` can hold any class that implements it. That's polymorphism through interfaces.

---

## 9. Abstraction and Abstract Classes
**Abstraction** means showing only *what* something does, not *how*.

An **abstract class**:
- can't be created with `new`
- can have normal methods with code **and** abstract methods with no body
- child classes must implement the abstract methods

```csharp
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public abstract string GetDisplayName();
}

public class Course : BaseEntity
{
    public string Name { get; set; }
    public override string GetDisplayName() => Name;
}
```

---

## 10. Interfaces
An **interface** is a contract. It lists *what* a class must do, and the class decides *how*.

```csharp
public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task CreateAsync(Student student);
}

public class StudentService : IStudentService
{
    public Task<List<Student>> GetAllAsync() { ... }
    public Task<Student?> GetByIdAsync(int id) { ... }
    public Task CreateAsync(Student student) { ... }
}
```
Why we use interfaces for services:
- Controllers depend on the **interface**, not the class (loose coupling).
- You can swap the implementation (for example, from EF to ADO.NET) without changing the controller.
- You can use a fake service in unit tests.

Naming convention: interface names start with `I`.

---

## 11. Abstract Class vs Interface
| | Abstract class | Interface |
|---|---|---|
| Can be created with `new` | No | No |
| Method bodies | Yes (and abstract ones) | Normally no (default methods are allowed since C# 8) |
| Fields | Yes | No |
| Constructors | Yes | No |
| How many can a class use | Only one | Many |
| Access modifiers on members | Any | Public by default |
| Use when | Classes share common code ("is a") | Classes share a capability or contract ("can do") |

---

## 12. Static Members
- A `static` member belongs to the **class itself**, not to an object.
- Call it with the class name: `ClassName.Member`.
- A `static class` can't be created with `new`, and everything in it must be static. It's good for helpers.

```csharp
public static class AgeHelper
{
    public static int CalculateAge(DateTime dob)
    {
        var age = DateTime.Today.Year - dob.Year;
        if (dob.Date > DateTime.Today.AddYears(-age)) age--;
        return age;
    }
}

int age = AgeHelper.CalculateAge(student.DateOfBirth);
```

### const vs readonly
| | `const` | `readonly` |
|---|---|---|
| Value set | When you write the code (compile time) | When declared, or in the constructor (run time) |
| Types | Simple types and `string` only | Any type |
| Static? | Always static | Per object, unless marked `static` |

```csharp
public const int MinimumAge = 16;                 // never changes
private readonly IStudentService _studentService; // set once in the constructor
```

---

## 13. Value Types vs Reference Types
| | Value type | Reference type |
|---|---|---|
| Examples | `int`, `bool`, `double`, `DateTime`, `struct`, `enum` | `class`, `string`, arrays, `List<T>`, interfaces |
| Stores | The actual value | A reference (address) to the object |
| On copy | A separate copy is made | Both variables point to the same object |
| Default value | `0`, `false`, and so on | `null` |

```csharp
var s1 = new Student { FirstName = "Ali" };
var s2 = s1;
s2.FirstName = "Sara";
// s1.FirstName is now "Sara" too, because both point to the same object
```
`string` is a reference type, but it behaves like a value type because it's **immutable** (it can't be changed after it's created). Each change creates a new string, so when building a string in a loop, use `StringBuilder` instead.

### Boxing and unboxing
- **Boxing:** putting a value type inside an `object` (a reference type).
- **Unboxing:** taking it back out with a cast.

```csharp
int count = 5;
object boxed = count;        // boxing
int unboxed = (int)boxed;    // unboxing
```
Boxing is slower, which is one reason to use generics (`List<int>`) instead of non-generic collections (`ArrayList`).

---

## 14. Enums
An **enum** is a set of named constants. It's safer than plain strings.

```csharp
public enum Gender
{
    Male,
    Female,
    Other
}

student.Gender = Gender.Male;
```

---

## 15. Nullable Types
- `int?` (short for `Nullable<int>`) means a value type that can also be `null`.
- `string?` means the string can be null (with nullable reference types turned on).
- `??` gives a fallback value: `student.Address ?? "N/A"`.
- `?.` calls a member only if the object isn't null: `student?.Email`.

**In the project:** `GetByIdAsync` returns `Student?`. If it's `null`, return **404 Not Found**. `Phone` and `Address` are nullable columns.

---

## 16. Generics and Collections
**Generics** let one class or method work with any type, with type safety. `T` is a placeholder for the type.

```csharp
List<Student> students = new List<Student>();
Dictionary<int, string> courseNames = new Dictionary<int, string>();
```

| Collection | Use |
|---|---|
| `List<T>` | Ordered list that can grow |
| `Dictionary<TKey, TValue>` | Find a value by its key |
| `HashSet<T>` | Unique values only |
| `IEnumerable<T>` | Something you can loop over (often a return type) |
| `ObservableCollection<T>` | WPF list that updates the UI automatically |

---

## 17. Exception Handling
```csharp
try
{
    await _studentService.CreateAsync(student);
}
catch (SqlException ex)
{
    // database error
}
catch (Exception ex)
{
    // any other error
}
finally
{
    // always runs (cleanup)
}
```
- Catch **specific exceptions first**, then the general `Exception`.
- `throw;` rethrows and keeps the original stack trace. `throw ex;` loses it.
- **Custom exception:** a class that inherits from `Exception`.

```csharp
public class DuplicateEmailException : Exception
{
    public DuplicateEmailException(string email)
        : base($"A student with email {email} already exists.") { }
}
```
**In the project:** the Web API's global `ExceptionMiddleware` catches unhandled errors and returns a 500. A duplicate email is turned into a **409** (API) or a form error (MVC).

---

## 18. IDisposable and using
Some objects hold resources such as database connections or files. They implement `IDisposable` and must be cleaned up with `Dispose()`. The `using` statement does that automatically, even if an error happens.

```csharp
using var connection = new SqlConnection(_connectionString);
await connection.OpenAsync();
// connection is closed and disposed automatically at the end of the block
```
**In the project (ADO.NET, Task 03):** always wrap `SqlConnection`, `SqlCommand` and `SqlDataReader` in `using`.

---

## 19. async and await
- `async` marks a method that does waiting work, such as a database call or an HTTP call.
- `await` waits for the result **without blocking** the thread.
- An async method returns `Task` (no value) or `Task<T>` (a value of type T).
- By convention, async method names end with `Async`.

```csharp
public async Task<Student?> GetByIdAsync(int id)
{
    return await _context.Students.FindAsync(id);
}
```
Avoid `.Result` and `.Wait()`, because they can freeze the app. Avoid `async void` except for WPF event handlers.

---

## 20. LINQ
**LINQ** (Language Integrated Query) lets you filter, sort and shape data in C#. With EF Core (Task 02), LINQ is turned into SQL.

```csharp
var result = students
    .Where(s => s.IsActive && s.FirstName.Contains("Ali"))
    .OrderBy(s => s.LastName)
    .Select(s => new { s.Id, FullName = s.FirstName + " " + s.LastName })
    .ToList();
```
Common methods: `Where`, `Select`, `OrderBy`, `OrderByDescending`, `FirstOrDefault`, `Any`, `Count`, `GroupBy`, `ToList`.

---

## 21. Attributes
**Attributes** add extra information to classes, methods or properties. .NET reads them at run time.

```csharp
public class Student
{
    [Required, StringLength(50)]
    public string FirstName { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) { ... }
}
```
**In the project:** validation (`[Required]`, `[EmailAddress]`), routing (`[Route]`, `[HttpGet]`, `[HttpPost]`), `[ApiController]` and `[ValidateAntiForgeryToken]`.

---

## 22. Dependency Injection
**Dependency Injection (DI)** means a class **receives** what it needs through its constructor, instead of creating it with `new`. ASP.NET Core has a built-in DI container.

```csharp
// Program.cs: register
builder.Services.AddScoped<IStudentService, StudentService>();

// Controller: receive through the constructor
public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }
}
```

### Lifetimes
| Lifetime | One instance per | Typical use |
|---|---|---|
| `AddTransient` | Every time it's requested | Small, stateless helpers |
| `AddScoped` | Each HTTP request | Services and the DbContext (our choice) |
| `AddSingleton` | The whole app | Configuration, caches |

---

## 23. SOLID Principles
| Letter | Principle | Meaning | In our project |
|---|---|---|---|
| **S** | Single Responsibility | A class should have one job | The controller handles requests; the service handles logic and data |
| **O** | Open/Closed | Open for extension, closed for changing | Add a new service class instead of editing working code |
| **L** | Liskov Substitution | A child class must be usable wherever its parent is expected | Any `IStudentService` implementation works in the controller |
| **I** | Interface Segregation | Prefer small, focused interfaces | Separate `IStudentService` and `ICourseService`, not one huge interface |
| **D** | Dependency Inversion | Depend on abstractions, not concrete classes | Controllers depend on `IStudentService`, not `StudentService` |

---

## 24. Where Each Concept Is Used in the Project
| Concept | Where you'll see it |
|---|---|
| Class and object | `Student`, `Course`, DTOs, ViewModels |
| Properties | Every model and DTO |
| Encapsulation | Services hide data access from controllers |
| Inheritance | Controllers inherit `Controller` or `ControllerBase`; `AppDbContext : DbContext` |
| Polymorphism | `IStudentService` variable holding `StudentService`; overriding `OnModelCreating` |
| Abstraction and interfaces | `IStudentService`, `ICourseService` |
| Constructors | Receiving services and the DbContext through DI |
| Static | Helper classes, `Program.Main` |
| Enums | `Gender` |
| Nullable | `Student?` return values, optional `Phone` and `Address` |
| Generics | `List<Student>`, `Task<T>`, `DbSet<Student>`, `ActionResult<T>` |
| Exceptions | Exception middleware, duplicate email handling |
| `using` and `IDisposable` | `SqlConnection` in ADO.NET (Task 03) |
| async and await | Every service and controller method |
| LINQ | EF Core queries (Task 02) |
| Attributes | Validation, routing, `[ApiController]` |
| Dependency Injection | `Program.cs` registrations and controller constructors |
| SOLID | The Controller → Service → Data layering |

---

## 25. Quick Revision

**1. What are the four pillars of OOP?**
Encapsulation (hide data behind properties and methods), Inheritance (a child class reuses a parent class), Polymorphism (one name, many forms, through overloading and overriding) and Abstraction (show what something does, hide how).

**2. What is the difference between a class and an object?**
A class is the blueprint. An object is a real instance of it, created with `new`. `Student` is a class; `new Student()` is an object.

**3. What is the difference between an abstract class and an interface?**
An abstract class can have fields, constructors and method code, and a class can inherit only one. An interface is a contract with no fields or constructors, and a class can implement many. Use an abstract class for shared code ("is a"), and an interface for a shared capability ("can do"). See [section 11](#11-abstract-class-vs-interface).

**4. What is the difference between overloading and overriding?**
Overloading: the same method name with different parameters in the same class, chosen at compile time. Overriding: a child class replaces a `virtual` parent method using `override`, chosen at run time.

**5. What do `virtual`, `override`, `sealed` and `new` do?**
`virtual` allows a method to be overridden. `override` replaces the parent version. `sealed` stops a class from being inherited, or stops a method from being overridden further. `new` hides a parent method instead of overriding it.

**6. What is the difference between value types and reference types?**
Value types (`int`, `bool`, `struct`, `enum`) store the value itself, and copying makes a separate copy. Reference types (`class`, `string`, arrays) store a reference, and copying makes both variables point to the same object.

**7. Why is `string` immutable? What is `StringBuilder` for?**
A string can't be changed after it's created, which makes it safe to share. Every change creates a new string. `StringBuilder` changes one buffer in place, so it's much faster when building a string in a loop.

**8. What are the access modifiers in C#?**
`public`, `private`, `protected`, `internal`, `protected internal` and `private protected`. See [section 4](#4-access-modifiers).

**9. What is a static class? When would you use one?**
A class that can't be created with `new` and has only static members. Use it for helpers that don't need any object data, such as `AgeHelper.CalculateAge()`.

**10. What is Dependency Injection? What are the three lifetimes?**
A class receives what it needs through its constructor instead of creating it with `new`. The lifetimes are Transient (new every time), Scoped (one per HTTP request) and Singleton (one for the whole app).

**11. What is the difference between `throw` and `throw ex`?**
`throw;` rethrows the exception and keeps the original stack trace. `throw ex;` resets the stack trace, so you lose where the error really happened. Use `throw;`.

**12. What does the `using` statement do?**
It calls `Dispose()` automatically at the end of the block, even if an error happens. It's used for objects that hold resources, such as `SqlConnection`.

**13. What is the difference between `IEnumerable` and `List`?**
`IEnumerable<T>` is an interface that only lets you loop over items, and it can be lazy (not run until you loop). `List<T>` is a concrete class that holds all items in memory and lets you add, remove and access them by index.

**14. What does `async`/`await` do? Why avoid `.Result`?**
`await` waits for slow work (database, HTTP) without blocking the thread, so the app stays responsive and the server can handle more requests. `.Result` and `.Wait()` block the thread and can cause deadlocks.

**15. Explain SOLID with examples from the project.**
S: the controller handles requests and the service handles logic. O: add a new class instead of editing working code. L: any `IStudentService` implementation works in the controller. I: separate `IStudentService` and `ICourseService`. D: controllers depend on the interface, not the concrete class. See [section 23](#23-solid-principles).

**16. Can a class inherit from more than one class?**
No. C# allows only one base class. To get similar behaviour, implement multiple interfaces.

**17. What is the difference between `const` and `readonly`?**
`const` is fixed at compile time, is always static, and works only with simple types and strings. `readonly` is set once, when declared or in the constructor, and can be any type.

**18. What is boxing and unboxing?**
Boxing puts a value type into an `object`. Unboxing casts it back out. It's slower, which is why generic collections like `List<int>` are better than `ArrayList`.
