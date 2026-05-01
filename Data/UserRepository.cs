using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;
using TetrisApp.Models;

namespace TetrisApp.Data;

public class UserRepository
{
    public bool Register(string username, string password)
    {
        string hash = HashPassword(password);
        using var conn = Database.GetConnection();
        conn.Open();
        using var cmd = new SQLiteCommand(
            "INSERT INTO Users (Username, PasswordHash) VALUES (@user, @hash)", conn);
        cmd.Parameters.AddWithValue("@user", username);
        cmd.Parameters.AddWithValue("@hash", hash);
        try
        {
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (SQLiteException)
        {
            return false;
        }
    }

    public bool Validate(string username, string password)
    {
        string hash = HashPassword(password);
        using var conn = Database.GetConnection();
        conn.Open();
        using var cmd = new SQLiteCommand(
            "SELECT COUNT(*) FROM Users WHERE Username = @user AND PasswordHash = @hash", conn);
        cmd.Parameters.AddWithValue("@user", username);
        cmd.Parameters.AddWithValue("@hash", hash);
        long count = (long)cmd.ExecuteScalar()!;
        return count > 0;
    }

    private static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
