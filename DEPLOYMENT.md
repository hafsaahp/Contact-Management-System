# Deployment Guide — Contact Management System

## System requirements

| Item | Requirement |
|------|-------------|
| OS | Windows 10 or later (64-bit) |
| Runtime | .NET Framework 4.8 |
| IDE (development) | Visual Studio 2022 with **.NET desktop development** workload |
| Database | SQLite (`Database/db.sqlite`, created automatically) |

## Installation steps

1. Copy the project folder to the target machine.
2. Open `ContactManagementSystem.sln` in Visual Studio 2022.
3. **Build → Restore NuGet Packages**
4. **Build → Build Solution**
5. Run `bin\Debug\net48\ContactManagementSystem.exe` or press **F5**

## Database setup

- On first run, the app creates `Database/db.sqlite` and the **Contacts** table.
- Optional: run `Database/CreateTables.sql` in DB Browser for SQLite.
- Legacy `contacts.db` in the exe folder is copied once if `db.sqlite` does not exist.

## Login credentials (single user)

| Username | Password |
|----------|----------|
| admin | admin123 |

There is no role-based access — one login for the whole application.

## Troubleshooting

- **SQLite error:** Delete `Database/db.sqlite` and restart (Contacts table is recreated).
- **NuGet restore fails:** Check internet connection and restore packages again.
