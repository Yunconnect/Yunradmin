using System;
using System.Data.SQLite;
using System.IO;

namespace RadminExpress
{
    /// <summary>Creates the per-user database on first launch and preserves a legacy database when present.</summary>
    internal static class DatabaseHelper
    {
        private static string databasePath;
        private static bool initialized;

        public static string DatabasePath
        {
            get
            {
                EnsureDatabase();
                return databasePath;
            }
        }

        private static void EnsureDatabase()
        {
            if (initialized)
                return;

            string dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Yunsoft", "云联运维管理器");
            Directory.CreateDirectory(dataDirectory);
            databasePath = Path.Combine(dataDirectory, "Data.db");

            if (!File.Exists(databasePath))
            {
                string legacyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data.db");
                if (File.Exists(legacyPath) &&
                    !String.Equals(Path.GetFullPath(legacyPath), Path.GetFullPath(databasePath), StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(legacyPath, databasePath, false);
                }
            }

            using (SQLiteConnection connection = new SQLiteConnection("Data Source=" + databasePath + ";Version=3;"))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(connection))
                {
                    command.CommandText = @"CREATE TABLE IF NOT EXISTS PcLabel (
                        id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        img INTEGER,
                        LabelName TEXT,
                        sort INTEGER);
                        CREATE TABLE IF NOT EXISTS PcList (
                        id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        img INTEGER,
                        name TEXT,
                        ip TEXT NOT NULL,
                        port INTEGER NOT NULL,
                        user TEXT,
                        pass TEXT,
                        classid INTEGER,
                        title TEXT);";
                    command.ExecuteNonQuery();
                }
            }
            initialized = true;
        }
    }
}
