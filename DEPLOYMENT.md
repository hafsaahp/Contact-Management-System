# Deployment Guide — Contact Management System

## System requirements

| Item | Requirement |
|------|-------------|
| OS | Windows 10 or later (64-bit) |
| Runtime | .NET Framework 4.8 |
| IDE (development) | Visual Studio 2022 with **.NET desktop development** workload |
| Database | SQLite (file: `Database/db.sqlite`, created automatically) |

## Installation steps

1. Clone or copy the project folder to the target machine.
2. Open `ContactManagementSystem.sln` in Visual Studio 2022.
3. Menu: **Build → Restore NuGet Packages**.
4. Menu: **Build → Build Solution** (or press **Ctrl+Shift+B**).
5. Run with **F5** or start:
   `bin\Debug\net48\ContactManagementSystem.exe`

## Database setup

- On first run, the app creates folder `Database` next to the `.exe` and file `db.sqlite`.
- Tables are created automatically (`Contacts`, `Users`).
- Optional manual setup: run `Database/CreateTables.sql` in [DB Browser for SQLite](https://sqlitebrowser.org/).
- If an older `contacts.db` exists in the exe folder, it is copied once to `Database/db.sqlite`.

## Default login credentials

| Username | Password | Role |
|----------|----------|------|
| admin | 4321 | Admin |
| user | 1234 | User |

**Admin** can open **Manage Users**. **User** role can add/view contacts and reports only.

## Folder layout (after build)

```
ContactManagementSystem.exe
Database/
  db.sqlite          (created at runtime)
```

## Troubleshooting

- **SQLite error on startup:** Delete `Database/db.sqlite` and restart (tables will be recreated; default users re-seeded if Users table is empty).
- **NuGet restore fails:** Check internet connection; restore packages again from Visual Studio.
