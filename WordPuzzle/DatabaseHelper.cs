using System.Data.SQLite;
using System.IO;

namespace WordPuzzle
{
    public static class DatabaseHelper
    {
        private static string dbFileName = "WordPuzzle.db";

        // SQLite veritabanına bağlantı oluşturur.
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(
                "Data Source=" + dbFileName +
                ";Foreign Keys=True");
        }

        // Veritabanını ve gerekli tabloları yoksa oluşturur.
        public static void CreateDatabase()
        {
            if (!File.Exists(dbFileName))
            {
                SQLiteConnection.CreateFile(dbFileName);
            }

            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS GameResults (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Level INTEGER NOT NULL,
                        Score INTEGER NOT NULL,
                        CorrectAnswers INTEGER NOT NULL,
                        WrongAnswers INTEGER NOT NULL,
                        PlayDate TEXT NOT NULL,
                        FOREIGN KEY (UserId) REFERENCES Users(Id)
                    );
                ";

                using (SQLiteCommand cmd = new SQLiteCommand())
                {
                    cmd.Connection = connection;
                    cmd.CommandText = query;
                    cmd.ExecuteNonQuery();
                }

                connection.Close();
            }
        }
    }
}