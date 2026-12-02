# SQL Notes for SQL Server and ADO.NET

These notes cover the SQL you need for the Student Registration tasks, especially Task 03 (MVC with ADO.NET). The examples use SQL Server (T-SQL) and our `Students` and `Courses` tables.

---

## Contents
1. [Database Basics](#1-database-basics)
2. [SQL Command Types](#2-sql-command-types)
3. [Data Types](#3-data-types)
4. [Creating Databases and Tables](#4-creating-databases-and-tables)
5. [Constraints](#5-constraints)
6. [INSERT, UPDATE and DELETE](#6-insert-update-and-delete)
7. [SELECT](#7-select)
8. [Filtering with WHERE](#8-filtering-with-where)
9. [Sorting, TOP and DISTINCT](#9-sorting-top-and-distinct)
10. [Working with NULL](#10-working-with-null)
11. [Aggregate Functions and GROUP BY](#11-aggregate-functions-and-group-by)
12. [Joins](#12-joins)
13. [Subqueries and EXISTS](#13-subqueries-and-exists)
14. [Built-in Functions](#14-built-in-functions)
15. [CASE](#15-case)
16. [Views](#16-views)
17. [Stored Procedures](#17-stored-procedures)
18. [Indexes](#18-indexes)
19. [Transactions](#19-transactions)
20. [Normalization](#20-normalization)
21. [Soft Delete](#21-soft-delete)
22. [SQL Injection and Parameters](#22-sql-injection-and-parameters)
23. [ADO.NET](#23-adonet)
24. [Where Each Concept Is Used in the Project](#24-where-each-concept-is-used-in-the-project)
25. [Quick Revision](#25-quick-revision)

---

## 1. Database Basics
- A **database** stores data in an organised way.
- A **relational database** stores data in **tables** made of **rows** (records) and **columns** (fields). Tables are linked to each other with keys.
- **SQL** (Structured Query Language) is the language used to work with relational databases.
- **SQL Server** is Microsoft's database. Its version of SQL is called **T-SQL**.
- **LocalDB** is a small version of SQL Server for development. It comes with Visual Studio.

| Term | Meaning | Example |
|---|---|---|
| Table | A set of related data | `Students` |
| Row / record | One item | One student |
| Column / field | One piece of data for every row | `Email` |
| Primary key | Uniquely identifies each row | `Id` |
| Foreign key | Links a row to a row in another table | `Students.CourseId` → `Courses.Id` |

---

## 2. SQL Command Types
| Type | Full name | Commands | Purpose |
|---|---|---|---|
| **DDL** | Data Definition Language | `CREATE`, `ALTER`, `DROP`, `TRUNCATE` | Define structure (tables, columns) |
| **DML** | Data Manipulation Language | `INSERT`, `UPDATE`, `DELETE` | Change data |
| **DQL** | Data Query Language | `SELECT` | Read data |
| **DCL** | Data Control Language | `GRANT`, `REVOKE` | Permissions |
| **TCL** | Transaction Control Language | `BEGIN TRAN`, `COMMIT`, `ROLLBACK` | Transactions |

---

## 3. Data Types
| SQL Server type | Stores | C# type |
|---|---|---|
| `int` | Whole numbers | `int` |
| `bigint` | Large whole numbers | `long` |
| `decimal(p, s)` | Exact decimals (money) | `decimal` |
| `float` | Approximate decimals | `double` |
| `bit` | 0 or 1 | `bool` |
| `nvarchar(n)` | Text up to n characters (Unicode) | `string` |
| `varchar(n)` | Text up to n characters (non-Unicode) | `string` |
| `nvarchar(max)` | Very long text | `string` |
| `date` | Date only | `DateTime` / `DateOnly` |
| `datetime` / `datetime2` | Date and time | `DateTime` |

Use `nvarchar` for names and text so any language works (for example Urdu names).

---

## 4. Creating Databases and Tables
```sql
CREATE DATABASE StudentRegistrationMvcDb;
GO

USE StudentRegistrationMvcDb;
GO

CREATE TABLE Courses
(
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    Name           NVARCHAR(100) NOT NULL UNIQUE,
    Code           NVARCHAR(20)  NOT NULL UNIQUE,
    DurationMonths INT           NOT NULL CHECK (DurationMonths > 0)
);
```
- `IDENTITY(1,1)` makes SQL Server create the Id automatically, starting at 1 and going up by 1.
- `GO` separates batches in SSMS and SQL scripts.

Writing the `Students` table yourself is part of Task 03.

### Changing a table
```sql
ALTER TABLE Students ADD MiddleName NVARCHAR(50) NULL;   -- add a column
ALTER TABLE Students DROP COLUMN MiddleName;             -- remove a column
DROP TABLE Students;                                     -- delete the whole table
```

---

## 5. Constraints
Constraints are rules that keep the data correct.

| Constraint | What it does | Example |
|---|---|---|
| `PRIMARY KEY` | Unique and not null; identifies each row | `Id` |
| `FOREIGN KEY` | Value must exist in another table | `CourseId` → `Courses(Id)` |
| `UNIQUE` | No duplicate values | `Email` |
| `NOT NULL` | Value is required | `FirstName` |
| `DEFAULT` | Value used when none is given | `IsActive BIT DEFAULT 1` |
| `CHECK` | Value must pass a condition | `DurationMonths > 0` |

```sql
CourseId INT NOT NULL
    CONSTRAINT FK_Students_Courses FOREIGN KEY REFERENCES Courses(Id),
EnrollmentDate DATETIME NOT NULL DEFAULT GETDATE()
```
Naming constraints (like `FK_Students_Courses`) makes error messages easier to understand.

---

## 6. INSERT, UPDATE and DELETE
```sql
-- Insert one row
INSERT INTO Courses (Name, Code, DurationMonths)
VALUES ('Computer Science', 'CS101', 48);

-- Insert several rows
INSERT INTO Courses (Name, Code, DurationMonths)
VALUES ('Software Engineering', 'SE101', 48),
       ('Business Administration', 'BA101', 48);

-- Update
UPDATE Courses
SET DurationMonths = 36
WHERE Id = 3;

-- Delete
DELETE FROM Courses
WHERE Id = 3;
```
**Always use `WHERE` with `UPDATE` and `DELETE`.** Without it, every row in the table is changed or deleted.

### Getting the new Id after an insert
```sql
INSERT INTO Courses (Name, Code, DurationMonths)
VALUES ('Data Science', 'DS101', 24);

SELECT CAST(SCOPE_IDENTITY() AS INT);   -- returns the Id just created
```

### DELETE vs TRUNCATE vs DROP
| | `DELETE` | `TRUNCATE` | `DROP` |
|---|---|---|---|
| Removes | Some or all rows | All rows | The whole table |
| `WHERE` allowed | Yes | No | No |
| Resets identity | No | Yes | Table is gone |
| Can be rolled back | Yes | Yes (inside a transaction) | Yes (inside a transaction) |
| Speed | Slower (row by row) | Fast | Fast |

---

## 7. SELECT
```sql
SELECT * FROM Students;                            -- all columns (avoid in real code)

SELECT Id, FirstName, LastName, Email
FROM Students;                                     -- only the columns you need

SELECT FirstName + ' ' + LastName AS FullName      -- alias with AS
FROM Students AS s;
```
In application code, list the columns you need instead of using `*`. It's faster and won't break if columns are added.

### Order a query runs in
SQL is written in one order but runs in another:

`FROM` → `WHERE` → `GROUP BY` → `HAVING` → `SELECT` → `ORDER BY` → `TOP`

That's why you can't use a `SELECT` alias inside `WHERE`.

---

## 8. Filtering with WHERE
| Operator | Example |
|---|---|
| `=`, `<>`, `>`, `<`, `>=`, `<=` | `WHERE CourseId = 1` |
| `AND`, `OR`, `NOT` | `WHERE IsActive = 1 AND CourseId = 1` |
| `BETWEEN` | `WHERE DateOfBirth BETWEEN '2000-01-01' AND '2005-12-31'` |
| `IN` | `WHERE CourseId IN (1, 2, 3)` |
| `LIKE` | `WHERE FirstName LIKE 'Al%'` |
| `IS NULL` / `IS NOT NULL` | `WHERE Phone IS NULL` |

### LIKE wildcards
| Pattern | Matches |
|---|---|
| `'Al%'` | Starts with "Al" |
| `'%khan'` | Ends with "khan" |
| `'%ali%'` | Contains "ali" anywhere |
| `'_li'` | Any one character, then "li" |

### Search by name or email
```sql
SELECT Id, FirstName, LastName, Email
FROM Students
WHERE IsActive = 1
  AND (FirstName LIKE '%' + @Search + '%'
       OR LastName LIKE '%' + @Search + '%'
       OR Email    LIKE '%' + @Search + '%');
```
Put brackets around `OR` conditions when mixing them with `AND`, or the result will be wrong.

### Optional filters
To make a filter optional, let it pass when the parameter is null:
```sql
WHERE (@CourseId IS NULL OR CourseId = @CourseId)
```

---

## 9. Sorting, TOP and DISTINCT
```sql
SELECT FirstName, LastName
FROM Students
ORDER BY LastName ASC, FirstName ASC;   -- ASC is the default; DESC for reverse

SELECT TOP 5 FirstName, EnrollmentDate
FROM Students
ORDER BY EnrollmentDate DESC;           -- 5 newest students

SELECT DISTINCT Gender
FROM Students;                          -- each value once
```

---

## 10. Working with NULL
- `NULL` means "no value" or "unknown". It is **not** 0 and not an empty string.
- Compare with `IS NULL` or `IS NOT NULL`. **`= NULL` never works.**
- `ISNULL(Phone, 'N/A')` returns 'N/A' when Phone is null.
- `COALESCE(Phone, Address, 'N/A')` returns the first value that isn't null.

```sql
SELECT FirstName, ISNULL(Phone, 'N/A') AS Phone
FROM Students;
```
In ADO.NET, a database null comes back as `DBNull.Value`, not `null`. See [ADO.NET-Notes.md](ADO.NET-Notes.md#11-handling-null-dbnull).

---

## 11. Aggregate Functions and GROUP BY
| Function | Returns |
|---|---|
| `COUNT(*)` | Number of rows |
| `SUM(col)` | Total |
| `AVG(col)` | Average |
| `MIN(col)` / `MAX(col)` | Smallest / largest |

```sql
SELECT COUNT(*) AS ActiveStudents
FROM Students
WHERE IsActive = 1;
```

### GROUP BY
Groups rows so the aggregate runs once per group. Every column in `SELECT` must either be in `GROUP BY` or inside an aggregate.

```sql
SELECT CourseId, COUNT(*) AS StudentCount
FROM Students
WHERE IsActive = 1
GROUP BY CourseId;
```

### HAVING
`WHERE` filters rows **before** grouping. `HAVING` filters groups **after** grouping.
```sql
SELECT CourseId, COUNT(*) AS StudentCount
FROM Students
GROUP BY CourseId
HAVING COUNT(*) > 5;   -- only courses with more than 5 students
```

---

## 12. Joins
Joins combine rows from two tables using a related column.

| Join | Returns |
|---|---|
| `INNER JOIN` | Only rows that match in both tables |
| `LEFT JOIN` | All rows from the left table, plus matches from the right (or NULL) |
| `RIGHT JOIN` | All rows from the right table, plus matches from the left (or NULL) |
| `FULL JOIN` | All rows from both tables |
| `CROSS JOIN` | Every combination of rows (rarely needed) |

```sql
-- Students with their course name
SELECT s.Id, s.FirstName, s.LastName, c.Name AS CourseName
FROM Students s
INNER JOIN Courses c ON s.CourseId = c.Id
WHERE s.IsActive = 1;
```

```sql
-- Every course, including courses with no students
SELECT c.Id, c.Name, COUNT(s.Id) AS StudentCount
FROM Courses c
LEFT JOIN Students s ON s.CourseId = c.Id AND s.IsActive = 1
GROUP BY c.Id, c.Name;
```
With a `LEFT JOIN`, use `COUNT(s.Id)`, not `COUNT(*)`. `COUNT(*)` would count 1 for a course with no students.

---

## 13. Subqueries and EXISTS
A **subquery** is a query inside another query.
```sql
-- Students in the course with code CS101
SELECT FirstName, LastName
FROM Students
WHERE CourseId = (SELECT Id FROM Courses WHERE Code = 'CS101');
```

### EXISTS
Checks whether at least one row exists. It's fast because it stops at the first match.
```sql
-- Does this email already exist?
IF EXISTS (SELECT 1 FROM Students WHERE Email = @Email)
    SELECT 1
ELSE
    SELECT 0;
```
Useful in the project for the duplicate email check and for "does this course have students" before deleting a course.

---

## 14. Built-in Functions
### String functions
| Function | Example | Result |
|---|---|---|
| `LEN` | `LEN('Ali')` | 3 |
| `UPPER` / `LOWER` | `UPPER('ali')` | ALI |
| `LTRIM` / `RTRIM` / `TRIM` | `TRIM('  Ali  ')` | Ali |
| `SUBSTRING` | `SUBSTRING('Computer', 1, 4)` | Comp |
| `CONCAT` | `CONCAT(FirstName, ' ', LastName)` | Ali Khan |
| `REPLACE` | `REPLACE('CS-101', '-', '')` | CS101 |

`CONCAT` treats NULL as an empty string, but `+` turns the whole result into NULL.

### Date functions
| Function | Example | Use |
|---|---|---|
| `GETDATE()` | `GETDATE()` | Current date and time |
| `DATEADD` | `DATEADD(YEAR, -16, GETDATE())` | Add or subtract time |
| `DATEDIFF` | `DATEDIFF(YEAR, DateOfBirth, GETDATE())` | Difference between dates |
| `YEAR`, `MONTH`, `DAY` | `YEAR(EnrollmentDate)` | Part of a date |
| `FORMAT` | `FORMAT(EnrollmentDate, 'dd-MMM-yyyy')` | Display format |

`DATEDIFF(YEAR, ...)` only counts year boundaries, so it can be off by one. To check "at least 16 years old", compare dates instead: `DateOfBirth <= DATEADD(YEAR, -16, GETDATE())`.

---

## 15. CASE
`CASE` is SQL's if/else.
```sql
SELECT FirstName,
       CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
FROM Students;
```

---

## 16. Views
A **view** is a saved `SELECT` that you can query like a table. It doesn't store data itself.
```sql
CREATE VIEW vw_ActiveStudents AS
SELECT s.Id, s.FirstName, s.LastName, s.Email, c.Name AS CourseName
FROM Students s
INNER JOIN Courses c ON s.CourseId = c.Id
WHERE s.IsActive = 1;
GO

SELECT * FROM vw_ActiveStudents;
```
Use views to reuse a complex query or to hide columns.

---

## 17. Stored Procedures
A **stored procedure** is saved SQL code with parameters that runs on the server.
```sql
CREATE PROCEDURE sp_GetStudentById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.Id, s.FirstName, s.LastName, s.Email, c.Name AS CourseName
    FROM Students s
    INNER JOIN Courses c ON s.CourseId = c.Id
    WHERE s.Id = @Id AND s.IsActive = 1;
END
GO

EXEC sp_GetStudentById @Id = 1;
```
- `SET NOCOUNT ON` stops the "(1 row affected)" messages.
- Change an existing one with `ALTER PROCEDURE`, or use `CREATE OR ALTER PROCEDURE`.

Benefits: reusable, parameters protect against SQL injection, SQL Server can reuse the execution plan, and the SQL stays in one place.

| | Stored procedure | Function |
|---|---|---|
| Returns | Zero or more result sets | One value or one table |
| Can change data | Yes | No |
| Used inside `SELECT` | No | Yes |
| Called with | `EXEC` | Inside a query |

---

## 18. Indexes
An **index** makes searching faster, like the index at the back of a book. It makes `INSERT`, `UPDATE` and `DELETE` a little slower, because the index must be updated too.

| Type | Meaning |
|---|---|
| **Clustered** | Sorts the actual table rows. Only one per table. The primary key gets one by default |
| **Non-clustered** | A separate lookup structure. Many per table |
| **Unique** | Also prevents duplicates. `UNIQUE` constraints create one |

```sql
CREATE NONCLUSTERED INDEX IX_Students_CourseId
ON Students (CourseId);
```
Good columns to index: foreign keys and columns used often in `WHERE`, `JOIN` or `ORDER BY`.

---

## 19. Transactions
A **transaction** groups several statements so that **all succeed or none do**.
```sql
BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE Students SET CourseId = 2 WHERE CourseId = 3;
    DELETE FROM Courses WHERE Id = 3;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
```

### ACID
| Letter | Property | Meaning |
|---|---|---|
| **A** | Atomicity | All or nothing |
| **C** | Consistency | Data stays valid (constraints are respected) |
| **I** | Isolation | Transactions running at the same time don't interfere |
| **D** | Durability | Once committed, the data is saved, even after a crash |

---

## 20. Normalization
**Normalization** means organising tables to avoid repeated data.

| Normal form | Rule |
|---|---|
| **1NF** | Each column holds one value; no repeating groups |
| **2NF** | 1NF, and every column depends on the whole primary key |
| **3NF** | 2NF, and no column depends on another non-key column |

**In the project:** the course name isn't stored in every student row. `Students` stores only `CourseId`, and the name lives once in `Courses`. If a course is renamed, only one row changes.

---

## 21. Soft Delete
A **soft delete** marks a row as deleted instead of removing it.
```sql
UPDATE Students
SET IsActive = 0
WHERE Id = @Id;
```
Then every list query must include `WHERE IsActive = 1`.

Why: you keep history, you can undo a delete, and foreign key links don't break.

---

## 22. SQL Injection and Parameters
**SQL injection** happens when user input is joined into a SQL string, so the user can run their own SQL.

```csharp
// NEVER do this
var sql = "SELECT * FROM Students WHERE Email = '" + email + "'";
// If email is:  ' OR 1=1 --
// the query returns every student
```

```csharp
// ALWAYS do this
var sql = "SELECT Id, FirstName FROM Students WHERE Email = @Email";
command.Parameters.AddWithValue("@Email", email);
```
With parameters, the input is always treated as a value, never as SQL code.

---

## 23. ADO.NET
**ADO.NET** is how C# sends the SQL in these notes to SQL Server. You write the SQL, run it with a `SqlCommand`, and read the results with a `SqlDataReader`.

The full notes are in [ADO.NET-Notes.md](ADO.NET-Notes.md). They cover connections, parameters, the execute methods, reading rows, `DBNull`, stored procedures, transactions and error handling.

---

## 24. Where Each Concept Is Used in the Project
| Concept | Where you'll see it |
|---|---|
| `CREATE TABLE`, constraints | `Database/CreateDatabase.sql` (Task 03) |
| Primary and foreign keys | `Students.CourseId` → `Courses.Id` |
| `UNIQUE` | Student email, course name and code |
| `DEFAULT` | `IsActive`, `EnrollmentDate` |
| `INSERT`, `UPDATE` | Create and Edit pages |
| Soft delete | Deleting a student |
| `LIKE` | Search box |
| Optional `WHERE` | Course dropdown filter |
| `INNER JOIN` | Student list with course name |
| `LEFT JOIN`, `COUNT`, `GROUP BY` | Course list with student count |
| `EXISTS` | Duplicate email check, deleting a course with students |
| `SCOPE_IDENTITY()` | Getting the new Id after an insert |
| Parameters | Every query |
| `SqlDataReader` | Every list and details page |
| `DBNull.Value` | `Phone` and `Address` |

---

## 25. Quick Revision

**1. What is the difference between a primary key and a unique key?**
Both prevent duplicates. A table has only one primary key and it can't be NULL. A table can have many unique keys, and in SQL Server each can allow one NULL.

**2. What is a foreign key?**
A column whose value must exist in another table's primary key. It links tables and stops invalid data, such as a student in a course that doesn't exist.

**3. What is the difference between DELETE, TRUNCATE and DROP?**
`DELETE` removes chosen rows and can use `WHERE`. `TRUNCATE` removes all rows quickly and resets the identity. `DROP` removes the whole table. See [section 6](#6-insert-update-and-delete).

**4. What is the difference between WHERE and HAVING?**
`WHERE` filters rows before grouping. `HAVING` filters groups after `GROUP BY` and can use aggregates like `COUNT(*)`.

**5. What is the difference between INNER JOIN and LEFT JOIN?**
`INNER JOIN` returns only matching rows. `LEFT JOIN` returns every row from the left table, with NULLs where there's no match.

**6. Why does `= NULL` not work?**
NULL means "unknown", so comparing anything to it gives unknown, not true. Use `IS NULL` or `IS NOT NULL`.

**7. What is the difference between a clustered and a non-clustered index?**
A clustered index sorts the table's rows themselves, so there's only one per table. A non-clustered index is a separate structure that points to the rows, and there can be many.

**8. What is a stored procedure, and why use one?**
Saved SQL with parameters that runs on the server. It's reusable, protects against SQL injection, and SQL Server can reuse its execution plan.

**9. What is the difference between a stored procedure and a function?**
A procedure can change data and return several result sets, and is called with `EXEC`. A function returns one value or table, can't change data, and can be used inside `SELECT`.

**10. What is a view?**
A saved `SELECT` you can query like a table. It doesn't store data.

**11. What is a transaction? What does ACID mean?**
A group of statements that all succeed or all fail. ACID means Atomicity, Consistency, Isolation and Durability.

**12. What is normalization?**
Organising tables to remove repeated data. 1NF: one value per column. 2NF: columns depend on the whole key. 3NF: no column depends on another non-key column.

**13. What is SQL injection, and how do you prevent it?**
Attacking a database by putting SQL inside user input. Prevent it with parameterized queries or stored procedures. Never join user input into a SQL string.

**14. What is `SCOPE_IDENTITY()`?**
It returns the last identity value created in the current scope, so you get the Id of the row you just inserted. Prefer it over `@@IDENTITY`, which can return an Id created by a trigger.

**15. What is the difference between `char`, `varchar` and `nvarchar`?**
`char(n)` is fixed length. `varchar(n)` is variable length, non-Unicode. `nvarchar(n)` is variable length and Unicode, so it supports any language.

**16. What is soft delete?**
Marking a row as deleted (`IsActive = 0`) instead of removing it. It keeps history and allows undo, but every query must filter out inactive rows.

**17. What is the difference between `COUNT(*)` and `COUNT(column)`?**
`COUNT(*)` counts all rows. `COUNT(column)` counts only rows where that column isn't NULL. This matters with `LEFT JOIN`.
