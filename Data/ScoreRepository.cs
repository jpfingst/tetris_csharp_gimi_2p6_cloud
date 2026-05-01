using System.Data.SQLite;
using TetrisApp.Models;

namespace TetrisApp.Data;

public class ScoreRepository
{
    public void Save(Score score)
    {
        using var conn = Database.GetConnection();
        conn.Open();
        using var cmd = new SQLiteCommand(
            "INSERT INTO Scores (Username, Points, Level, Lines, Date) VALUES (@user, @pts, @lvl, @lines, @date)", conn);
        cmd.Parameters.AddWithValue("@user", score.Username);
        cmd.Parameters.AddWithValue("@pts", score.Points);
        cmd.Parameters.AddWithValue("@lvl", score.Level);
        cmd.Parameters.AddWithValue("@lines", score.Lines);
        cmd.Parameters.AddWithValue("@date", score.Date);
        cmd.ExecuteNonQuery();
    }

    public List<Score> GetAllOrdered()
    {
        var scores = new List<Score>();
        using var conn = Database.GetConnection();
        conn.Open();
        using var cmd = new SQLiteCommand(
            "SELECT Username, Points, Level, Lines, Date FROM Scores ORDER BY Points DESC", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            scores.Add(new Score
            {
                Username = reader.GetString(0),
                Points = reader.GetInt32(1),
                Level = reader.GetInt32(2),
                Lines = reader.GetInt32(3),
                Date = reader.GetString(4)
            });
        }
        return scores;
    }
}
