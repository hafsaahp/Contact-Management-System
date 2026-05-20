using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace ContactManagementSystem.Database
{
    /// <summary>
    /// Base class containing helper methods for SQLite database operations.
    /// Inheriting from this class allows other repositories to easily perform queries.
    /// </summary>
    public abstract class BaseRepository
    {
        /// <summary>
        /// Creates a new connection to the SQLite database.
        /// The caller must wrap this in a 'using' statement to ensure it is closed properly.
        /// </summary>
        protected SqliteConnection CreateConnection()
        {
            return new SqliteConnection(DbConnection.ConnectionString);
        }

        /// <summary>
        /// Executes INSERT, UPDATE, or DELETE queries.
        /// Returns the number of database rows affected.
        /// </summary>
        /// <param name="sql">The SQL statement to execute.</param>
        /// <param name="bindParameters">Action delegate to bind parameter values to prevent SQL injection.</param>
        protected int ExecuteNonQuery(string sql, Action<SqliteCommand> bindParameters)
        {
            // 'using' ensures the connection and command are closed and disposed automatically
            using (SqliteConnection conn = CreateConnection())
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    // Bind parameters if they exist (e.g., name, phone number, etc.)
                    if (bindParameters != null)
                    {
                        bindParameters(cmd);
                    }
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Executes a query that returns a single/scalar value (e.g., COUNT(*)).
        /// </summary>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="bindParameters">Action delegate to bind parameter values.</param>
        protected int ExecuteScalarInt(string sql, Action<SqliteCommand> bindParameters)
        {
            using (SqliteConnection conn = CreateConnection())
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    // Check if there are parameters to bind to prevent SQL injection
                    if (bindParameters != null)
                    {
                        bindParameters(cmd);
                    }
                    object result = cmd.ExecuteScalar();
                    
                    // Convert result to int safely (handles null or database values)
                    return Convert.ToInt32(result);
                }
            }
        }

        /// <summary>
        /// Executes a SELECT query and loads all returned records into a DataTable.
        /// Used for displaying lists of data in UI controls like DataGridView.
        /// </summary>
        /// <param name="sql">The SELECT query to execute.</param>
        /// <param name="bindParameters">Action delegate to bind parameters (e.g., search text).</param>
        protected DataTable ExecuteDataTable(string sql, Action<SqliteCommand> bindParameters)
        {
            using (SqliteConnection conn = CreateConnection())
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    // Check if there are search or filter parameters to bind
                    if (bindParameters != null)
                    {
                        bindParameters(cmd);
                    }
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        
                        // Loads row data and column schema from SqliteDataReader into memory
                        table.Load(reader);
                        return table;
                    }
                }
            }
        }
    }
}
