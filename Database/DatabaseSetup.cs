using System.IO;

namespace ContactManagementSystem.Database
{
    /// <summary>
    /// One-time startup initialization for database folder and Contacts table.
    /// </summary>
    public static class DatabaseSetup
    {
        private static bool _initialized;

        /// <summary>
        /// Ensures Database folder exists and Contacts table is ready.
        /// </summary>
        public static void Initialize()
        {
            // If the database setup has already run in this session, do not run it again
            if (_initialized)
            {
                return;
            }

            // Create the database directory if it does not exist yet
            if (!Directory.Exists(DbConnection.DatabaseFolder))
            {
                Directory.CreateDirectory(DbConnection.DatabaseFolder);
            }

            MigrateLegacyDatabaseIfNeeded();

            ContactRepository contacts = new ContactRepository();
            contacts.EnsureTable();

            _initialized = true;
        }

        /// <summary>
        /// Copies old contacts.db from exe folder into Database/db.sqlite on first run.
        /// </summary>
        private static void MigrateLegacyDatabaseIfNeeded()
        {
            // If the SQLite database file already exists in the Database folder, no migration is needed
            if (File.Exists(DbConnection.DbFilePath))
            {
                return;
            }

            string legacyPath = Path.Combine(
                System.Windows.Forms.Application.StartupPath,
                "contacts.db");

            // If the legacy database file exists in the startup path, copy it to the new folder
            if (File.Exists(legacyPath))
            {
                File.Copy(legacyPath, DbConnection.DbFilePath);
            }
        }
    }
}
