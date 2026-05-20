using System;
using System.Data;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Database
{
    /// <summary>
    /// All database operations for the Contacts table.
    /// </summary>
    public class ContactRepository : BaseRepository
    {
        /// <summary>
        /// Creates Contacts table if it does not exist (schema unchanged).
        /// </summary>
        public void EnsureTable()
        {
            string sql = @"CREATE TABLE IF NOT EXISTS Contacts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT,
                PhoneNumber TEXT,
                Email TEXT,
                Address TEXT
            );";
            ExecuteNonQuery(sql, null);
        }

        public int GetTotalCount()
        {
            return ExecuteScalarInt("SELECT COUNT(*) FROM Contacts;", null);
        }

        public DataTable GetAll()
        {
            return ExecuteDataTable(
                "SELECT Id, FullName, PhoneNumber, Email, Address FROM Contacts ORDER BY FullName;",
                null);
        }

        public DataTable Search(string searchText)
        {
            return ExecuteDataTable(
                @"SELECT Id, FullName, PhoneNumber, Email, Address FROM Contacts
                  WHERE FullName LIKE @search OR PhoneNumber LIKE @search
                  ORDER BY FullName;",
                cmd => cmd.Parameters.AddWithValue("@search", "%" + searchText + "%"));
        }

        public Contact GetById(int id)
        {
            DataTable table = ExecuteDataTable(
                "SELECT Id, FullName, PhoneNumber, Email, Address FROM Contacts WHERE Id = @id;",
                cmd => cmd.Parameters.AddWithValue("@id", id));

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            return MapRow(row);
        }

        public void Insert(Contact contact)
        {
            ExecuteNonQuery(
                @"INSERT INTO Contacts (FullName, PhoneNumber, Email, Address)
                  VALUES (@name, @phone, @email, @address);",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@name", contact.FullName);
                    cmd.Parameters.AddWithValue("@phone", contact.PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", contact.Email);
                    cmd.Parameters.AddWithValue("@address", contact.Address);
                });
        }

        public void Update(Contact contact)
        {
            ExecuteNonQuery(
                @"UPDATE Contacts SET
                    FullName = @name,
                    PhoneNumber = @phone,
                    Email = @email,
                    Address = @address
                  WHERE Id = @id;",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@name", contact.FullName);
                    cmd.Parameters.AddWithValue("@phone", contact.PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", contact.Email);
                    cmd.Parameters.AddWithValue("@address", contact.Address);
                    cmd.Parameters.AddWithValue("@id", contact.Id);
                });
        }

        public void Delete(int id)
        {
            ExecuteNonQuery(
                "DELETE FROM Contacts WHERE Id = @id;",
                cmd => cmd.Parameters.AddWithValue("@id", id));
        }

        public bool NameExists(string name, int excludeId = 0)
        {
            return ExecuteScalarInt(
                "SELECT COUNT(*) FROM Contacts WHERE FullName = @val AND Id != @id;",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@val", name);
                    cmd.Parameters.AddWithValue("@id", excludeId);
                }) > 0;
        }

        public bool PhoneExists(string phone, int excludeId = 0)
        {
            return ExecuteScalarInt(
                "SELECT COUNT(*) FROM Contacts WHERE PhoneNumber = @val AND Id != @id;",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@val", phone);
                    cmd.Parameters.AddWithValue("@id", excludeId);
                }) > 0;
        }

        private static Contact MapRow(DataRow row)
        {
            return new Contact
            {
                Id = Convert.ToInt32(row["Id"]),
                FullName = row["FullName"].ToString(),
                PhoneNumber = row["PhoneNumber"].ToString(),
                Email = row["Email"].ToString(),
                Address = row["Address"].ToString()
            };
        }
    }
}
