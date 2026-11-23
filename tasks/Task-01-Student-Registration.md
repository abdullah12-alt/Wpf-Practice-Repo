# Task 01: Student Registration System

**Assigned to:** Hamza
**Branch:** `task-01/student-registration`
**Solution folder:** `Task-01-StudentRegistration/`
**Tech stack:** C#, WPF, Entity Framework (Core), MS SQL Server

---

## Background
A small school currently keeps student records on paper. This makes the records slow to search, easy to lose, and hard to keep organized. The school wants a simple desktop application where office staff can register new students and look up their information whenever they need it.

## Objective
Develop a desktop application using **C#, WPF, Entity Framework, and MS SQL Server** that lets users **add new students** and **view saved student records**.

## Scope
The application will support two core operations:

1. **Create:** Enter a new student's details through a form and save them to the database.
2. **Retrieve:** View a list of all registered students and open any student's complete details.

## Functional Requirements

### 1. Add Student
- The user can enter the student's First Name, Last Name, Email, Phone, Date of Birth, Gender, Course, and Address.
- The user can save the record or clear the form.
- The system checks the input before saving:
  - Required fields cannot be empty.
  - Email must be in a valid format and must not already exist.
  - Date of birth cannot be in the future.
- The system shows a confirmation message when a record is saved successfully, and an error message when it isn't.

### 2. View Students
- The system shows all registered students in a table with their ID, full name, email, and course.
- The user can refresh the list to see newly added records.

### 3. Student Details
- When the user selects a student from the list, the system shows that student's complete information on a separate screen.
- The details are view-only.

### 4. Navigation
- From the main window, the user can move between "Add Student" and "View Students."

## Non-Functional Requirements
- The interface should be simple, clean, and easy for non-technical staff to use.
- The application should handle errors gracefully and must not crash, for example when the database is unavailable.
- Student data must be stored permanently and stay available after the application is closed.

## Expected Outcome
A working desktop application that reliably saves student records to a database and lets staff quickly view the full list of students and each student's details.

---

## Submission Checklist
Before opening the Pull Request, make sure that:

- [ ] All code is inside `Task-01-StudentRegistration/` and the solution builds with no errors.
- [ ] The database is created through **EF migrations** (`Update-Database`), not manually.
- [ ] Add Student: all fields, Save and Clear work.
- [ ] Validation: required fields, email format, duplicate email, and future date of birth are all handled.
- [ ] Success and error messages are shown to the user.
- [ ] View Students: the table shows ID, Full Name, Email and Course, and Refresh works.
- [ ] Student Details: opens on a separate screen and is read-only.
- [ ] Navigation between Add Student and View Students works from the main window.
- [ ] The app does **not** crash when SQL Server is stopped or unreachable. It shows a friendly error instead.
- [ ] `Task-01-StudentRegistration/README.md` explains how to set up and run the project.
- [ ] Screenshots of each screen are attached to the PR.

## Bonus (optional)
- Use the **MVVM** pattern (ViewModels and `ICommand`) instead of code-behind.
- Add search/filter on the View Students screen.
- Show validation errors next to each field (`INotifyDataErrorInfo`).
