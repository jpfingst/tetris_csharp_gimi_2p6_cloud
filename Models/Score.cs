namespace TetrisApp.Models;

public class Score
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Points { get; set; }
    public int Level { get; set; }
    public int Lines { get; set; }
    public string Date { get; set; } = string.Empty;
}
