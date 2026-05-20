# Contact Management System

Simple **C# Windows Forms** app with **single login** and **SQLite** contact storage.

## Folder structure

```
ContactManagementSystem/
  Program.cs
  Forms/              Login, Main, Add, View, Edit
  Models/             Contact
  Database/           DbConnection, Repositories, CreateTables.sql
  DEPLOYMENT.md
  REPOSITORY.txt
```

Database file: **`Database/db.sqlite`** (created automatically on first run).

## Login (single user)

| Username | Password |
|----------|----------|
| admin | admin123 |

## Forms

- **LoginForm** — single application login
- **MainForm** — menu + total contact count
- **AddContactForm** — add contact
- **ViewContactsForm** — list, search, edit, delete
- **EditContactForm** — update contact

## How to run in Visual Studio

1. Open `ContactManagementSystem.sln` in Visual Studio 2022 (.NET desktop development workload).
2. **Build → Restore NuGet Packages**
3. Press **F5**

## Student explanation PDF

If present: `Documentation/generate_student_pdf.py` → run to regenerate guide.
