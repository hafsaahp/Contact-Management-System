-- Contact Management System - database setup script
-- Run in DB Browser for SQLite or use automatic setup via DatabaseSetup.Initialize()

CREATE TABLE IF NOT EXISTS Contacts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT,
    PhoneNumber TEXT,
    Email TEXT,
    Address TEXT,
    Category TEXT
);
