using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace ContactManagementSystem.Database
{
    /// <summary>
    /// Shared ADO.NET helpers for all repositories.
    /// </summary>
    public abstract class BaseRepository
    {
        /// <summary>
        /// Opens a new SQLite connection. Caller should use using block.
        /// </summary>
        protected SqliteConnection CreateConnection()
        {
            return new SqliteConnection(DbConnection.ConnectionString);
        }

        /// <summary>
        /// Runs INSERT/UPDATE/DELETE and returns rows affected.
        /// </summary>
        protected int ExecuteNonQuery(string sql, Action<SqliteCommand> bindParameters)
        {
            using (SqliteConnection conn = CreateConnection())
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    bindParameters?.Invoke(cmd);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Runs a scalar query (e.g. COUNT).
        /// </summary>
        protected int ExecuteScalarInt(string sql, Action<SqliteCommand> bindParameters)
        {
            using (SqliteConnection conn = CreateConnection())
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    bindParameters?.Invoke(cmd);
                    object result = cmd.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }

        /// <summary>
        /// Runs SELECT and loads results into a DataTable for DataGridView binding.
        /// </summary>
        protected DataTable ExecuteDataTable(string sql, Action<SqliteCommand> bindParameters)
        {
            using (SqliteConnection conn = CreateConnection())
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    bindParameters?.Invoke(cmd);
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);
                        return table;
                    }
                }
            }
        }
    }
}
