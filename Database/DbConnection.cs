using System;
using System.IO;
using System.Windows.Forms;

namespace ContactManagementSystem.Database
{
    /// <summary>
    /// Central database path helper (same pattern as sample IMS project).
    /// </summary>
    public static class DbConnection
    {
        /// <summary>
        /// Folder next to the .exe where db.sqlite is stored.
        /// </summary>
        public static string DatabaseFolder
        {
            get
            {
                return Path.Combine(Application.StartupPath, "Database");
            }
        }

        /// <summary>
        /// Full path to the SQLite database file.
        /// </summary>
        public static string DbFilePath
        {
            get
            {
                return Path.Combine(DatabaseFolder, "db.sqlite");
            }
        }

        /// <summary>
        /// SQLite ADO.NET connection string.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                return "Data Source=" + DbFilePath;
            }
        }
    }
}
