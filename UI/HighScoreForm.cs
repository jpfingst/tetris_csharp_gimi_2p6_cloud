using TetrisApp.Data;

namespace TetrisApp.UI;

public class HighScoreForm : Form
{
    private ListView _listView = null!;
    private ScoreRepository _repo = new ScoreRepository();

    public HighScoreForm()
    {
        Text = "High Scores";
        Size = new Size(500, 500);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        InitializeComponents();
        LoadScores();
    }

    private void InitializeComponents()
    {
        var lblTitle = new Label
        {
            Text = "🎮 High Scores 🎮",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(150, 20)
        };

        _listView = new ListView
        {
            Location = new Point(30, 70),
            Size = new Size(420, 320),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true
        };
        _listView.Columns.Add("Rank", 50);
        _listView.Columns.Add("Player", 120);
        _listView.Columns.Add("Score", 80);
        _listView.Columns.Add("Level", 60);
        _listView.Columns.Add("Lines", 60);
        _listView.Columns.Add("Date", 110);

        var btnClose = new Button
        {
            Text = "Back to Login",
            Location = new Point(180, 410),
            Size = new Size(130, 40)
        };
        btnClose.Click += (s, e) => this.Close();

        Controls.Add(lblTitle);
        Controls.Add(_listView);
        Controls.Add(btnClose);
    }

    private void LoadScores()
    {
        var scores = _repo.GetAllOrdered();
        int rank = 1;
        foreach (var s in scores)
        {
            var item = new ListViewItem(rank.ToString());
            item.SubItems.Add(s.Username);
            item.SubItems.Add(s.Points.ToString());
            item.SubItems.Add(s.Level.ToString());
            item.SubItems.Add(s.Lines.ToString());
            item.SubItems.Add(s.Date);
            _listView.Items.Add(item);
            rank++;
        }
    }
}
