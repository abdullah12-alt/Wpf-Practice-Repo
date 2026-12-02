# ADO.NET Notes

These notes cover how to use ADO.NET to work with SQL Server from C#. You need them for Task 03 (MVC with ADO.NET). For the SQL itself, see [SQL-Notes.md](SQL-Notes.md).

---

## Contents
1. [What Is ADO.NET?](#1-what-is-adonet)
2. [Connected vs Disconnected](#2-connected-vs-disconnected)
3. [Package and Namespaces](#3-package-and-namespaces)
4. [Connection Strings](#4-connection-strings)
5. [SqlConnection](#5-sqlconnection)
6. [Connection Pooling](#6-connection-pooling)
7. [SqlCommand](#7-sqlcommand)
8. [Parameters](#8-parameters)
9. [The Three Execute Methods](#9-the-three-execute-methods)
10. [SqlDataReader](#10-sqldatareader)
11. [Handling NULL (DBNull)](#11-handling-null-dbnull)
12. [Getting the New Id After an Insert](#12-getting-the-new-id-after-an-insert)
13. [Stored Procedures](#13-stored-procedures)
14. [Disconnected: DataAdapter, DataSet and DataTable](#14-disconnected-dataadapter-dataset-and-datatable)
15. [Transactions](#15-transactions)
16. [Async Methods](#16-async-methods)
17. [Error Handling](#17-error-handling)
18. [Using ADO.NET in the Project](#18-using-adonet-in-the-project)
19. [Common Mistakes](#19-common-mistakes)
20. [ADO.NET vs Entity Framework](#20-adonet-vs-entity-framework)
21. [Quick Revision](#21-quick-revision)

---

## 1. What Is ADO.NET?
**ADO.NET** is the part of .NET that lets C# code talk to a database. You write the SQL yourself, send it to the database, and read the results back into C# objects.

Entity Framework is built on top of ADO.NET. With ADO.NET you work one level lower, which gives you full control over the SQL.

The basic flow is always the same:
1. Open a **connection** to the database.
2. Create a **command** with SQL and **parameters**.
3. **Execute** the command.
4. **Read** the results (if any) and map them to C# objects.
5. **Close** the connection (done automatically with `using`).

---

## 2. Connected vs Disconnected
ADO.NET has two ways of working:

| | Connected | Disconnected |
|---|---|---|
| Main classes | `SqlConnection`, `SqlCommand`, `SqlDataReader` | `SqlDataAdapter`, `DataSet`, `DataTable` |
| Connection | Stays open while you read | Opens, fills the data, closes |
| Reading | One row at a time, forward only | All rows are loaded into memory |
| Speed and memory | Fast, low memory | Slower, uses more memory |
| Use when | Reading data into models (most cases) | Working with data offline, or binding a whole table |

**In our project, use the connected way** (`SqlDataReader`). It's faster and maps neatly to our models.

---

## 3. Package and Namespaces
Install the NuGet package **`Microsoft.Data.SqlClient`**.

```csharp
using Microsoft.Data.SqlClient;   // SqlConnection, SqlCommand, SqlDataReader, SqlParameter
using System.Data;                // CommandType, SqlDbType, DataTable
```

`System.Data.SqlClient` is the older package. Use `Microsoft.Data.SqlClient` for new projects.

---

## 4. Connection Strings
A **connection string** tells ADO.NET where the database is and how to log in.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=StudentRegistrationMvcDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

| Part | Meaning |
|---|---|
| `Server` | The SQL Server instance (`(localdb)\mssqllocaldb` for LocalDB) |
| `Database` | The database name |
| `Trusted_Connection=True` | Log in with your Windows account |
| `User Id` / `Password` | Log in with a SQL Server account instead |
| `TrustServerCertificate=True` | Accept the local server's certificate (development only) |

- In JSON, the backslash must be doubled: `\\`.
- Keep the connection string in `appsettings.json`, never hard-coded in a class.
- Read it with `IConfiguration`:

```csharp
_connectionString = configuration.GetConnectionString("DefaultConnection");
```

---

## 5. SqlConnection
`SqlConnection` represents one connection to the database.

```csharp
using var connection = new SqlConnection(_connectionString);
await connection.OpenAsync();
// ... run commands ...
// connection closes automatically at the end of the method
```

- **Always use `using`.** It closes the connection even if an error happens.
- Open the connection **as late as possible** and close it **as early as possible**.
- Create a **new connection in each method**. Don't keep one connection in a field and share it.

### Two forms of `using`
```csharp
// Statement form: closes at the end of the braces
using (var connection = new SqlConnection(_connectionString))
{
    await connection.OpenAsync();
}

// Declaration form (C# 8+): closes at the end of the method
using var connection = new SqlConnection(_connectionString);
```

---

## 6. Connection Pooling
Opening a real connection to SQL Server is slow. ADO.NET keeps a **pool** of open connections and reuses them.

- When you call `Open()`, ADO.NET gives you a connection from the pool.
- When you call `Close()` or `Dispose()`, the connection goes **back to the pool**. It isn't really closed.
- Pooling is on by default. You don't need to do anything.
- Connections are pooled per **exact connection string**, so always use the same one.

This is why creating a new `SqlConnection` in every method is cheap and correct. If you forget to close connections, the pool runs out and the app fails with a timeout error.

---

## 7. SqlCommand
`SqlCommand` holds the SQL to run, the connection to use, and the parameters.

```csharp
const string sql = "SELECT Id, Name FROM Courses WHERE Id = @Id";

using var command = new SqlCommand(sql, connection);
command.Parameters.AddWithValue("@Id", id);
```

| Property | Meaning |
|---|---|
| `CommandText` | The SQL, or the stored procedure name |
| `CommandType` | `Text` (default) or `StoredProcedure` |
| `Connection` | The connection to run on |
| `Parameters` | The parameter values |
| `CommandTimeout` | Seconds to wait before giving up (default 30) |
| `Transaction` | The transaction this command belongs to |

---

## 8. Parameters
Parameters send values to SQL **safely**. They prevent SQL injection, because the value is always treated as data, never as SQL code.

```csharp
// WRONG: SQL injection risk
var sql = "SELECT Id FROM Students WHERE Email = '" + email + "'";

// RIGHT
var sql = "SELECT Id FROM Students WHERE Email = @Email";
command.Parameters.AddWithValue("@Email", email);
```

### AddWithValue vs Add
```csharp
// Quick: SQL Server guesses the type from the C# value
command.Parameters.AddWithValue("@Email", email);

// Exact: you set the type and size
command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
```
`AddWithValue` is fine for learning. `Add` with an explicit type is better in real projects, because a wrong guess can make queries slower.

### Common SqlDbType values
| SQL Server type | `SqlDbType` |
|---|---|
| `int` | `SqlDbType.Int` |
| `nvarchar(n)` | `SqlDbType.NVarChar` |
| `bit` | `SqlDbType.Bit` |
| `date` | `SqlDbType.Date` |
| `datetime` | `SqlDbType.DateTime` |
| `decimal` | `SqlDbType.Decimal` |

### Parameters with LIKE
Put the `%` in the value or in the SQL, never by joining strings into the SQL:
```csharp
// Option 1: in the value
command.Parameters.AddWithValue("@Search", "%" + search + "%");
// SQL: WHERE FirstName LIKE @Search

// Option 2: in the SQL
// SQL: WHERE FirstName LIKE '%' + @Search + '%'
command.Parameters.AddWithValue("@Search", search);
```

### Optional parameters
For an optional filter, send `DBNull.Value` when there's no value:
```csharp
command.Parameters.AddWithValue("@CourseId", (object?)courseId ?? DBNull.Value);
// SQL: WHERE (@CourseId IS NULL OR CourseId = @CourseId)
```

---

## 9. The Three Execute Methods
| Method | Use for | Returns |
|---|---|---|
| `ExecuteReaderAsync()` | `SELECT` that returns rows | `SqlDataReader` |
| `ExecuteNonQueryAsync()` | `INSERT`, `UPDATE`, `DELETE` | `int`: number of rows affected |
| `ExecuteScalarAsync()` | One single value (`COUNT`, `EXISTS`, new Id) | `object` (cast it) |

### ExecuteNonQuery
```csharp
const string sql = "UPDATE Students SET IsActive = 0 WHERE Id = @Id";

using var connection = new SqlConnection(_connectionString);
using var command = new SqlCommand(sql, connection);
command.Parameters.AddWithValue("@Id", id);

await connection.OpenAsync();
int rowsAffected = await command.ExecuteNonQueryAsync();

return rowsAffected > 0;   // false means the student wasn't found
```

### ExecuteScalar
```csharp
const string sql = "SELECT COUNT(1) FROM Students WHERE Email = @Email AND Id <> @Id";

command.Parameters.AddWithValue("@Email", email);
command.Parameters.AddWithValue("@Id", excludeId);   // 0 when creating

await connection.OpenAsync();
int count = (int)await command.ExecuteScalarAsync();

bool emailExists = count > 0;
```
`ExecuteScalar` returns only the **first column of the first row**. It returns `null` if there are no rows.

---

## 10. SqlDataReader
`SqlDataReader` reads the result **one row at a time, forward only**. The connection must stay open while reading.

```csharp
using var reader = await command.ExecuteReaderAsync();

while (await reader.ReadAsync())          // moves to the next row; false when done
{
    int id = reader.GetInt32(reader.GetOrdinal("Id"));
    string name = reader.GetString(reader.GetOrdinal("Name"));
}
```

### Ways to read a column
| Way | Example | Notes |
|---|---|---|
| Typed getter + ordinal | `reader.GetString(reader.GetOrdinal("Name"))` | Recommended: type-safe and clear |
| Indexer by name | `(string)reader["Name"]` | Short, but needs a cast |
| Typed getter + position | `reader.GetString(1)` | Fast, but breaks if column order changes |
| Generic getter | `reader.GetFieldValue<string>("Name")` | Type-safe, works for any type |

### Typed getters
| C# type | Getter |
|---|---|
| `int` | `GetInt32` |
| `long` | `GetInt64` |
| `string` | `GetString` |
| `bool` | `GetBoolean` |
| `DateTime` | `GetDateTime` |
| `decimal` | `GetDecimal` |

### Reading one row
For "get by id", use `if` instead of `while`:
```csharp
if (await reader.ReadAsync())
{
    return MapCourse(reader);
}
return null;   // not found → the controller returns 404
```

### Mapping helper
Put the mapping in one private method and reuse it, so every query maps rows the same way:
```csharp
private static Course MapCourse(SqlDataReader reader) => new Course
{
    Id = reader.GetInt32(reader.GetOrdinal("Id")),
    Name = reader.GetString(reader.GetOrdinal("Name")),
    Code = reader.GetString(reader.GetOrdinal("Code")),
    DurationMonths = reader.GetInt32(reader.GetOrdinal("DurationMonths"))
};
```

### Multiple result sets
One command can return more than one `SELECT`. Move to the next one with `NextResultAsync()`:
```csharp
while (await reader.ReadAsync()) { /* first SELECT */ }
await reader.NextResultAsync();
while (await reader.ReadAsync()) { /* second SELECT */ }
```

---

## 11. Handling NULL (DBNull)
In ADO.NET, a NULL from the database is **`DBNull.Value`**, not C# `null`.

### Reading
Calling `GetString` on a NULL column throws an exception. Check first with `IsDBNull`:
```csharp
int phoneIndex = reader.GetOrdinal("Phone");
string? phone = reader.IsDBNull(phoneIndex) ? null : reader.GetString(phoneIndex);
```

### Writing
Sending C# `null` as a parameter value fails. Convert it to `DBNull.Value`:
```csharp
command.Parameters.AddWithValue("@Phone", (object?)student.Phone ?? DBNull.Value);
command.Parameters.AddWithValue("@Address", (object?)student.Address ?? DBNull.Value);
```

**In the project:** `Phone` and `Address` are nullable columns, so they need this on both read and write.

---

## 12. Getting the New Id After an Insert

### Option 1: SCOPE_IDENTITY()
```csharp
const string sql = @"
    INSERT INTO Courses (Name, Code, DurationMonths)
    VALUES (@Name, @Code, @DurationMonths);
    SELECT CAST(SCOPE_IDENTITY() AS INT);";

int newId = (int)await command.ExecuteScalarAsync();
```

### Option 2: OUTPUT INSERTED
```csharp
const string sql = @"
    INSERT INTO Courses (Name, Code, DurationMonths)
    OUTPUT INSERTED.Id
    VALUES (@Name, @Code, @DurationMonths);";

int newId = (int)await command.ExecuteScalarAsync();
```
Both work. Use `ExecuteScalar`, not `ExecuteNonQuery`, because you want the value back.

---

## 13. Stored Procedures
Set `CommandType` to `StoredProcedure` and use the procedure name as the command text.

```csharp
using var command = new SqlCommand("sp_GetStudentById", connection);
command.CommandType = CommandType.StoredProcedure;
command.Parameters.AddWithValue("@Id", id);

using var reader = await command.ExecuteReaderAsync();
```

### Output parameters
A stored procedure can send values back through `OUTPUT` parameters:
```sql
CREATE PROCEDURE sp_AddCourse
    @Name NVARCHAR(100),
    @Code NVARCHAR(20),
    @DurationMonths INT,
    @NewId INT OUTPUT
AS
BEGIN
    INSERT INTO Courses (Name, Code, DurationMonths)
    VALUES (@Name, @Code, @DurationMonths);

    SET @NewId = SCOPE_IDENTITY();
END
```
```csharp
var newIdParam = new SqlParameter("@NewId", SqlDbType.Int)
{
    Direction = ParameterDirection.Output
};
command.Parameters.Add(newIdParam);

await command.ExecuteNonQueryAsync();
int newId = (int)newIdParam.Value;
```

| `ParameterDirection` | Meaning |
|---|---|
| `Input` | Value goes into the procedure (default) |
| `Output` | Value comes back from the procedure |
| `InputOutput` | Both |
| `ReturnValue` | The procedure's `RETURN` value |

Stored procedures are optional in Task 03. Plain parameterized SQL is fine.

---

## 14. Disconnected: DataAdapter, DataSet and DataTable
| Class | Meaning |
|---|---|
| `SqlDataAdapter` | Runs a command and fills a `DataTable` or `DataSet` |
| `DataTable` | One in-memory table (rows and columns) |
| `DataSet` | A group of `DataTable`s, optionally with relations |
| `DataRow` | One row in a `DataTable` |

```csharp
using var connection = new SqlConnection(_connectionString);
using var adapter = new SqlDataAdapter("SELECT Id, Name FROM Courses", connection);

var table = new DataTable();
adapter.Fill(table);   // opens and closes the connection by itself

foreach (DataRow row in table.Rows)
{
    int id = (int)row["Id"];
    string name = (string)row["Name"];
}
```
This is common in older WinForms and WPF apps. For our MVC project, `SqlDataReader` with models is the better choice.

---

## 15. Transactions
Use a transaction when several commands must **all succeed or all fail**.

```csharp
using var connection = new SqlConnection(_connectionString);
await connection.OpenAsync();

using var transaction = connection.BeginTransaction();
try
{
    using var cmd1 = new SqlCommand("UPDATE Students SET CourseId = @NewId WHERE CourseId = @OldId", connection, transaction);
    cmd1.Parameters.AddWithValue("@NewId", newCourseId);
    cmd1.Parameters.AddWithValue("@OldId", oldCourseId);
    await cmd1.ExecuteNonQueryAsync();

    using var cmd2 = new SqlCommand("DELETE FROM Courses WHERE Id = @OldId", connection, transaction);
    cmd2.Parameters.AddWithValue("@OldId", oldCourseId);
    await cmd2.ExecuteNonQueryAsync();

    transaction.Commit();
}
catch
{
    transaction.Rollback();
    throw;
}
```
Every command in the transaction must be given the **same connection and the transaction object**.

---

## 16. Async Methods
Use the async versions in web apps so the server isn't blocked while waiting for the database.

| Sync | Async |
|---|---|
| `Open()` | `OpenAsync()` |
| `ExecuteReader()` | `ExecuteReaderAsync()` |
| `ExecuteNonQuery()` | `ExecuteNonQueryAsync()` |
| `ExecuteScalar()` | `ExecuteScalarAsync()` |
| `Read()` | `ReadAsync()` |

Always `await` them, and don't use `.Result` or `.Wait()`.

---

## 17. Error Handling
Database errors throw a **`SqlException`**. Its `Number` property tells you what went wrong.

| Number | Meaning | What to do in the project |
|---|---|---|
| **2627** | Unique or primary key constraint violated | Show "A student with this email already exists." |
| **2601** | Duplicate key in a unique index | Same as 2627 |
| **547** | Foreign key (or check) constraint violated | For example, deleting a course that has students |
| **-2** | Timeout | Log it and show a general error |

```csharp
try
{
    await command.ExecuteNonQueryAsync();
}
catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
{
    throw new DuplicateEmailException(student.Email);
}
```
Checking for duplicates with a query first gives a nicer message, but keep the `UNIQUE` constraint and the catch as well. Two users could submit the same email at the same moment.

---

## 18. Using ADO.NET in the Project

### Where the code goes
```
Controller  →  calls  →  IStudentService  →  StudentService (ADO.NET + SQL)  →  SQL Server
```
- Controllers never contain SQL or ADO.NET code.
- Each service reads the connection string through `IConfiguration`.
- Register services in `Program.cs` with `AddScoped`.

### Service setup
```csharp
public class CourseService : ICourseService
{
    private readonly string _connectionString;

    public CourseService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }
}
```
```csharp
// Program.cs
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IStudentService, StudentService>();
```

### A full method, step by step
```csharp
public async Task<Course?> GetByIdAsync(int id)
{
    const string sql = "SELECT Id, Name, Code, DurationMonths FROM Courses WHERE Id = @Id";   // 1. SQL with parameter

    using var connection = new SqlConnection(_connectionString);                             // 2. connection
    using var command = new SqlCommand(sql, connection);                                     // 3. command
    command.Parameters.AddWithValue("@Id", id);                                              // 4. parameter

    await connection.OpenAsync();                                                            // 5. open
    using var reader = await command.ExecuteReaderAsync();                                   // 6. execute

    return await reader.ReadAsync() ? MapCourse(reader) : null;                              // 7. map or null
}                                                                                            // 8. auto close
```

### Writing multi-line SQL
Use a verbatim string (`@"..."`) or a raw string literal (`"""..."""`) so the SQL is easy to read:
```csharp
const string sql = """
    SELECT s.Id, s.FirstName, s.LastName, c.Name AS CourseName
    FROM Students s
    INNER JOIN Courses c ON s.CourseId = c.Id
    WHERE s.IsActive = 1
    """;
```

---

## 19. Common Mistakes
| Mistake | Problem | Fix |
|---|---|---|
| Joining user input into SQL | SQL injection | Always use parameters |
| No `using` on the connection | Connections leak; the pool runs out | Wrap connection, command and reader in `using` |
| Sharing one connection in a field | Errors when two requests run together | Create a new connection in each method |
| Calling `GetString` on a NULL column | `SqlNullValueException` | Check `IsDBNull` first |
| Passing C# `null` as a parameter | Error: parameter not supplied | Use `DBNull.Value` |
| Using `ExecuteNonQuery` for a `SELECT` | You get no rows back | Use `ExecuteReader` or `ExecuteScalar` |
| Reading after the connection closes | `InvalidOperationException` | Read everything inside the `using` block |
| `SELECT *` | Slower; breaks when columns change | List the columns you need |
| Hard-coded connection string | Hard to change; may leak passwords | Put it in `appsettings.json` |
| Forgetting `WHERE IsActive = 1` | Deleted students show up | Add it to every student list query |

---

## 20. ADO.NET vs Entity Framework
| | ADO.NET | Entity Framework Core |
|---|---|---|
| SQL | You write it | Generated from LINQ |
| Mapping rows to objects | Manual | Automatic |
| Speed | Fastest | Slightly slower |
| Amount of code | More | Less |
| Control over SQL | Full | Less |
| Database changes | Edit SQL scripts | Migrations (Code First) or scaffolding (Database First) |
| Learning value | Shows how data access really works | Faster to build with |
| Used in | Task 03 (MVC) | Task 02 (Web API) |

**Dapper** is a popular middle option. It's a small library on top of ADO.NET: you still write the SQL, but it maps rows to objects for you.

---

## 21. Quick Revision

**1. What is ADO.NET?**
The part of .NET used to connect to a database, run SQL and read the results. You write the SQL and map the results yourself.

**2. What is the difference between connected and disconnected ADO.NET?**
Connected (`SqlDataReader`) keeps the connection open and reads one row at a time, so it's fast and uses little memory. Disconnected (`SqlDataAdapter` and `DataTable`) loads all data into memory and closes the connection.

**3. What are the main ADO.NET classes?**
`SqlConnection`, `SqlCommand`, `SqlParameter`, `SqlDataReader`, `SqlDataAdapter`, `DataSet` and `DataTable`.

**4. What is the difference between `ExecuteReader`, `ExecuteNonQuery` and `ExecuteScalar`?**
`ExecuteReader` returns rows. `ExecuteNonQuery` runs insert, update or delete and returns the number of rows affected. `ExecuteScalar` returns the first column of the first row.

**5. What is connection pooling?**
ADO.NET reuses open connections instead of creating new ones. Closing a connection returns it to the pool. It's on by default and makes opening connections fast.

**6. Why use `using` with `SqlConnection`?**
It closes the connection and returns it to the pool automatically, even if an error happens. Without it, connections leak and the pool runs out.

**7. How do you prevent SQL injection in ADO.NET?**
Use parameters (`@Email`) with `command.Parameters`, or stored procedures. Never join user input into a SQL string.

**8. What is the difference between `AddWithValue` and `Add`?**
`AddWithValue` lets SQL Server guess the type from the C# value. `Add` lets you set the exact `SqlDbType` and size, which is safer and can be faster.

**9. What is `DBNull.Value`?**
How ADO.NET represents a database NULL. Check for it with `IsDBNull` when reading, and send it instead of C# `null` when writing.

**10. How do you get the Id of a newly inserted row?**
Add `SELECT CAST(SCOPE_IDENTITY() AS INT)` or `OUTPUT INSERTED.Id` to the insert, and run it with `ExecuteScalar`.

**11. How do you call a stored procedure?**
Set `command.CommandType = CommandType.StoredProcedure`, use the procedure name as the command text, and add parameters.

**12. What is an output parameter?**
A parameter with `Direction = ParameterDirection.Output`. The stored procedure sets its value, and you read `parameter.Value` after the command runs.

**13. What is the difference between `DataSet` and `DataTable`?**
A `DataTable` is one in-memory table. A `DataSet` holds several `DataTable`s and the relations between them.

**14. How do you use a transaction in ADO.NET?**
Call `connection.BeginTransaction()`, pass the transaction to every command, then call `Commit()` if all succeed or `Rollback()` if any fail.

**15. How do you detect a duplicate value error?**
Catch `SqlException` and check `ex.Number`. 2627 and 2601 mean a unique or primary key violation. 547 means a foreign key violation.

**16. Why create a new `SqlConnection` in every method?**
Connections aren't safe to share between requests running at the same time. Thanks to pooling, creating a new one is cheap.

**17. When would you choose ADO.NET over Entity Framework?**
When you need full control over the SQL, the best performance, or you work with existing stored procedures. EF is quicker to write for normal CRUD.
