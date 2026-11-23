# WPF Practice Repo

Practice repository for internship tasks in **C#, WPF, Entity Framework and MS SQL Server**.

## Tasks

| #  | Task                                                              | Status      |
|----|-------------------------------------------------------------------|-------------|
| 01 | [Student Registration System](tasks/Task-01-Student-Registration.md) | Assigned    |

New tasks will be added to the [`tasks/`](tasks/) folder and listed above.

## Repository layout

```
Wpf-Practice-Repo/
├── tasks/                          # Task statements (read-only for the intern)
│   └── Task-01-Student-Registration.md
├── Task-01-StudentRegistration/    # Your solution for Task 01 goes here
└── README.md
```

Each task gets its **own folder** at the root of the repo, named `Task-XX-<ShortName>`, containing its Visual Studio solution (`.sln`) and projects.

## Workflow (please follow for every task)

1. **Pull the latest `main`**
   ```bash
   git checkout main
   git pull origin main
   ```
2. **Create a branch for the task**
   ```bash
   git checkout -b task-01/student-registration
   ```
3. **Commit small and often** with clear messages, e.g.
   - `Add Student entity and DbContext`
   - `Add email validation on Add Student form`
4. **Push your branch**
   ```bash
   git push -u origin task-01/student-registration
   ```
5. **Open a Pull Request** into `main` and fill in the PR template. Don't merge it yourself — it will be reviewed first.
6. Fix the review comments by pushing more commits to the same branch. The PR will be merged once it's approved.

> ⚠️ Do **not** push directly to `main`.

## Rules

- Do not commit `bin/`, `obj/`, `.vs/` or other build output. The `.gitignore` already handles this, so don't force-add these files.
- Do not commit passwords or secrets. Use **Windows Authentication / LocalDB** for the connection string, e.g.
  `Server=(localdb)\MSSQLLocalDB;Database=StudentRegistrationDb;Trusted_Connection=True;`
- Use **EF Core migrations** so the database can be recreated on any machine.
- Each task folder must have a short `README.md` that explains how to run the project (prerequisites, how to create the DB, any notes).
