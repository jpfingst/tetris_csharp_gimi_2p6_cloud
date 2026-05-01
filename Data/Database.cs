using System.Data.SQLite;

namespace TetrisApp.Data;

public static class Database
{
    private const string DbFile = "tetris.db";
    private static readonly string ConnectionString = $"Data Source={DbFile};Version=3;";

    public static SQLiteConnection GetConnection()
    {
        return new SQLiteConnection(ConnectionString);
    }

    public static void Initialize()
    {
        if (!File.Exists(DbFile))
        {
            SQLiteConnection.CreateFile(DbFile);
        }

        using var conn = GetConnection();
        conn.Open();

        string createUsers = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT UNIQUE NOT NULL,
                PasswordHash TEXT NOT NULL
            );";

        string createScores = @"
            CREATE TABLE IF NOT EXISTS Scores (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL,
                Points INTEGER NOT NULL,
                Level INTEGER NOT NULL,
                Lines INTEGER NOT NULL,
                Date TEXT NOT NULL
            );";

        using var cmd1 = new SQLiteCommand(createUsers, conn);
        cmd1.ExecuteNonQuery();

        using var cmd2 = new SQLiteCommand(createScores, conn);
        cmd2.ExecuteNonQuery();
    }
}
