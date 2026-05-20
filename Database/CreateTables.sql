-- Contact Management System - database setup script
-- Run in DB Browser for SQLite or use automatic setup via DatabaseSetup.Initialize()

CREATE TABLE IF NOT EXISTS Contacts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT,
    PhoneNumber TEXT,
    Email TEXT,
    Address TEXT
);

CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT UNIQUE NOT NULL,
    Password TEXT NOT NULL,
    Role TEXT NOT NULL
);

-- Default users (also inserted by app on first run if table is empty):
-- admin / 4321  (Admin)
-- user  / 1234  (User)
