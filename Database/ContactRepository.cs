using System;
using System.Data;
using Microsoft.Data.Sqlite;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Database
{
    /// <summary>
    /// Performs database operations (CRUD: Create, Read, Update, Delete) for the Contacts table.
    /// Inherits basic SQLite execution methods from BaseRepository.
    /// </summary>
    public class ContactRepository : BaseRepository
    {
        // Standard categories predefined for this application
        public static readonly string[] DefaultCategories =
        {
            "Family", "Friends", "Work", "Emergency", "Others"
        };

        /// <summary>
        /// Creates the Contacts table if it doesn't exist yet in the database.
        /// Also handles database updates (adds 'Category' column if migrating from an older database version).
        /// </summary>
        public void EnsureTable()
        {
            string sql = @"CREATE TABLE IF NOT EXISTS Contacts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT,
                PhoneNumber TEXT,
                Email TEXT,
                Address TEXT,
                Category TEXT
            );";
            
            // Execute the schema creation query
            ExecuteNonQuery(sql, null);
            
            // Check and append Category column if it is missing
            EnsureCategoryColumn();
        }

        /// <summary>
        /// Schema update utility. Scans column definitions using PRAGMA table_info.
        /// If 'Category' is missing, alters the table to add it with a default value of 'Others'.
        /// </summary>
        private void EnsureCategoryColumn()
        {
            bool hasCategory = false;
            
            // We read the schema metadata directly using SqliteDataReader to avoid DataTable schema conflicts
            using (SqliteConnection conn = CreateConnection())
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand("PRAGMA table_info(Contacts);", conn))
                {
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // "name" contains the name of each column in the table
                            string colName = "";
                            if (reader["name"] != null && reader["name"] != DBNull.Value)
                            {
                                colName = reader["name"].ToString();
                            }

                            if (string.Equals(colName, "Category", StringComparison.OrdinalIgnoreCase))
                            {
                                hasCategory = true;
                                break;
                            }
                        }
                    }
                }
            }

            // If the column does not exist (e.g. database created by an older version), add it
            if (!hasCategory)
            {
                ExecuteNonQuery(
                    "ALTER TABLE Contacts ADD COLUMN Category TEXT DEFAULT 'Others';",
                    null);
            }
        }

        /// <summary>
        /// Gets the total number of contacts stored in the database.
        /// </summary>
        public int GetTotalCount()
        {
            return ExecuteScalarInt("SELECT COUNT(*) FROM Contacts;", null);
        }

        /// <summary>
        /// Retrieves all contacts from the database sorted alphabetically by Full Name.
        /// </summary>
        public DataTable GetAll()
        {
            return ExecuteDataTable(
                "SELECT Id, FullName, PhoneNumber, Email, Address, Category FROM Contacts ORDER BY FullName;",
                null);
        }

        /// <summary>
        /// Searches contacts by keyword (matching Name, Phone, or Category) and filters by category if requested.
        /// </summary>
        /// <param name="searchText">Keyword to search for.</param>
        /// <param name="categoryFilter">Specific category to filter by (or 'All Categories' to skip filtering).</param>
        public DataTable Search(string searchText, string categoryFilter)
        {
            string pattern = "%" + searchText + "%";
            
            // Check if we need to filter by a specific category (exclude empty, null, or 'All Categories')
            bool filterByCategory = false;
            if (!string.IsNullOrWhiteSpace(categoryFilter))
            {
                if (categoryFilter != "All Categories")
                {
                    filterByCategory = true;
                }
            }

            if (filterByCategory)
            {
                // SQL query with double filters: Category constraint and wildcards (LIKE) for text matching
                return ExecuteDataTable(
                    @"SELECT Id, FullName, PhoneNumber, Email, Address, Category FROM Contacts
                      WHERE Category = @category
                        AND (FullName LIKE @search OR PhoneNumber LIKE @search OR Category LIKE @search)
                      ORDER BY FullName;",
                    cmd =>
                    {
                        // Bind values to parameters to prevent SQL injection attacks
                        cmd.Parameters.AddWithValue("@search", pattern);
                        cmd.Parameters.AddWithValue("@category", categoryFilter);
                    });
            }

            // General search query without category filter
            return ExecuteDataTable(
                @"SELECT Id, FullName, PhoneNumber, Email, Address, Category FROM Contacts
                  WHERE FullName LIKE @search OR PhoneNumber LIKE @search OR Category LIKE @search
                  ORDER BY FullName;",
                cmd => cmd.Parameters.AddWithValue("@search", pattern));
        }

        /// <summary>
        /// Finds a single contact by its unique ID.
        /// </summary>
        public Contact GetById(int id)
        {
            DataTable table = ExecuteDataTable(
                "SELECT Id, FullName, PhoneNumber, Email, Address, Category FROM Contacts WHERE Id = @id;",
                cmd => cmd.Parameters.AddWithValue("@id", id));

            if (table.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = table.Rows[0];
            return MapRow(row);
        }

        /// <summary>
        /// Inserts a new contact record into the database.
        /// </summary>
        public void Insert(Contact contact)
        {
            ExecuteNonQuery(
                @"INSERT INTO Contacts (FullName, PhoneNumber, Email, Address, Category)
                  VALUES (@name, @phone, @email, @address, @category);",
                cmd =>
                {
                    // If Category is null, default it to "Others"
                    string categoryValue = "Others";
                    if (contact.Category != null)
                    {
                        categoryValue = contact.Category;
                    }

                    cmd.Parameters.AddWithValue("@name", contact.FullName);
                    cmd.Parameters.AddWithValue("@phone", contact.PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", contact.Email);
                    cmd.Parameters.AddWithValue("@address", contact.Address);
                    cmd.Parameters.AddWithValue("@category", categoryValue);
                });
        }

        /// <summary>
        /// Updates an existing contact record matching the unique ID.
        /// </summary>
        public void Update(Contact contact)
        {
            ExecuteNonQuery(
                @"UPDATE Contacts SET
                    FullName = @name,
                    PhoneNumber = @phone,
                    Email = @email,
                    Address = @address,
                    Category = @category
                  WHERE Id = @id;",
                cmd =>
                {
                    // If Category is null, default it to "Others"
                    string categoryValue = "Others";
                    if (contact.Category != null)
                    {
                        categoryValue = contact.Category;
                    }

                    cmd.Parameters.AddWithValue("@name", contact.FullName);
                    cmd.Parameters.AddWithValue("@phone", contact.PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", contact.Email);
                    cmd.Parameters.AddWithValue("@address", contact.Address);
                    cmd.Parameters.AddWithValue("@category", categoryValue);
                    cmd.Parameters.AddWithValue("@id", contact.Id);
                });
        }

        /// <summary>
        /// Deletes a contact record matching the specified ID.
        /// </summary>
        public void Delete(int id)
        {
            ExecuteNonQuery(
                "DELETE FROM Contacts WHERE Id = @id;",
                cmd => cmd.Parameters.AddWithValue("@id", id));
        }

        /// <summary>
        /// Checks if a Full Name is already registered to prevent duplicates.
        /// Can exclude a specific contact ID when updating an existing entry.
        /// </summary>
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

        /// <summary>
        /// Checks if a Phone Number is already registered to prevent duplicate contacts.
        /// Can exclude a specific contact ID when updating an existing entry.
        /// </summary>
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

        /// <summary>
        /// Helper mapping method: Translates a database row (DataRow) into a strongly typed Contact object.
        /// </summary>
        private static Contact MapRow(DataRow row)
        {
            Contact contact = new Contact();
            
            // Map each field from the database row to the contact object properties
            contact.Id = Convert.ToInt32(row["Id"]);
            contact.FullName = row["FullName"].ToString();
            contact.PhoneNumber = row["PhoneNumber"].ToString();
            contact.Email = row["Email"].ToString();
            contact.Address = row["Address"].ToString();

            // Check if the 'Category' column exists in the database table and has a valid value
            if (row.Table.Columns.Contains("Category") && row["Category"] != DBNull.Value)
            {
                contact.Category = row["Category"].ToString();
            }
            else
            {
                contact.Category = "Others";
            }

            return contact;
        }
    }
}
