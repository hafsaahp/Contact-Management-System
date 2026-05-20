using System;
using System.Data;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Database
{
    /// <summary>
    /// All database operations for the Users table (login + user management).
    /// </summary>
    public class UserRepository : BaseRepository
    {
        /// <summary>
        /// Creates Users table and default accounts on first run.
        /// </summary>
        public void EnsureTableAndSeed()
        {
            string sql = @"CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT UNIQUE NOT NULL,
                Password TEXT NOT NULL,
                Role TEXT NOT NULL
            );";
            ExecuteNonQuery(sql, null);

            if (GetTotalCount() == 0)
            {
                Insert(new User { Username = "admin", Password = "4321", Role = "Admin" });
                Insert(new User { Username = "user", Password = "1234", Role = "User" });
            }
        }

        public int GetTotalCount()
        {
            return ExecuteScalarInt("SELECT COUNT(*) FROM Users;", null);
        }

        public User ValidateLogin(string username, string password)
        {
            DataTable table = ExecuteDataTable(
                "SELECT Id, Username, Password, Role FROM Users WHERE Username = @u AND Password = @p;",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                });

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            return new User
            {
                Id = Convert.ToInt32(row["Id"]),
                Username = row["Username"].ToString(),
                Password = row["Password"].ToString(),
                Role = row["Role"].ToString()
            };
        }

        public DataTable GetAll()
        {
            return ExecuteDataTable(
                "SELECT Id, Username, Password, Role FROM Users ORDER BY Username;",
                null);
        }

        public void Insert(User user)
        {
            ExecuteNonQuery(
                "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r);",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@u", user.Username);
                    cmd.Parameters.AddWithValue("@p", user.Password);
                    cmd.Parameters.AddWithValue("@r", user.Role);
                });
        }

        public void Update(User user)
        {
            ExecuteNonQuery(
                @"UPDATE Users SET Username = @u, Password = @p, Role = @r WHERE Id = @id;",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@u", user.Username);
                    cmd.Parameters.AddWithValue("@p", user.Password);
                    cmd.Parameters.AddWithValue("@r", user.Role);
                    cmd.Parameters.AddWithValue("@id", user.Id);
                });
        }

        public void Delete(int id)
        {
            ExecuteNonQuery(
                "DELETE FROM Users WHERE Id = @id;",
                cmd => cmd.Parameters.AddWithValue("@id", id));
        }

        public bool UsernameExists(string username, int excludeId = 0)
        {
            return ExecuteScalarInt(
                "SELECT COUNT(*) FROM Users WHERE Username = @val AND Id != @id;",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@val", username);
                    cmd.Parameters.AddWithValue("@id", excludeId);
                }) > 0;
        }
    }
}
