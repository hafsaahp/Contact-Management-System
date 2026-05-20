-- SQLite: Contacts table for Contact Management System
-- Run this in DB Browser for SQLite if you want to create the table manually.
-- The app also creates this table automatically on first run.

CREATE TABLE IF NOT EXISTS Contacts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT,
    PhoneNumber TEXT,
    Email TEXT,
    Address TEXT,
    Category TEXT
);
