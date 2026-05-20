# Contact Management System

Beginner **C# Windows Forms** app using **.NET Framework 4.8** and **SQLite** (one table, simple CRUD).

## Folder structure

```
ContactManagementSystem/
  Program.cs
  AppSession.cs
  Forms/              Login, Main (dashboard), Add, View, Edit, Users, Report
  Models/             Contact, User
  Database/           DbConnection, Repositories, CreateTables.sql
  Documentation/
  DEPLOYMENT.md
  REPOSITORY.txt
```

The database file **`Database/db.sqlite`** is created automatically next to the built `.exe` when you run the app.

## Student explanation PDF (English + Roman Urdu)

- **Script:** `Documentation/generate_student_pdf.py`
- **Output:** `Documentation/Contact_Management_System_Complete_Guide.pdf` (created when you run the script)
- **Dependency:** `pip install fpdf2`
- **Run** (current folder must be `ContactManagementSystem`, same level as `Documentation`):

  `python Documentation/generate_student_pdf.py`

  If your terminal is in the parent folder (repo root), use:

  `python ContactManagementSystem/Documentation/generate_student_pdf.py`

## How to run in Visual Studio

1. Install [Visual Studio 2022](https://visualstudio.microsoft.com/) with the workload **“.NET desktop development”** (includes .NET Framework 4.8 targeting pack).
2. Open Visual Studio → **File → Open → Project/Solution** → choose `ContactManagementSystem.csproj`.
3. **Build → Restore NuGet Packages** (wait for `Microsoft.Data.Sqlite` to restore).
4. Press **F5** (Start Debugging) or **Ctrl+F5** (Start Without Debugging).

If restore fails, check that you have an internet connection so NuGet can download packages.

## Default login

| Username | Password | Role |
|----------|----------|------|
| admin | 4321 | Admin |
| user | 1234 | User |

## Forms

- **LoginForm** — authentication (database Users table)
- **MainForm** — dashboard counts + navigation
- **AddContactForm** — create contact
- **ViewContactsForm** — list, search, edit, delete (confirm dialog)
- **EditContactForm** — update contact
- **UserManagementForm** — user CRUD (Admin only)
- **ContactReportForm** — print and export CSV

## Viva tips (short)

- **SQLite** is a file database; the connection string points to `contacts.db`.
- **CRUD**: Create = INSERT, Read = SELECT into `DataGridView`, Update = UPDATE, Delete = DELETE.
- **Selection**: `selectedId` stores the `Id` of the current row for update/delete.
