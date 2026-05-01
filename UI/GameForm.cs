using TetrisApp.Game;
using TetrisApp.Models;
using TetrisApp.Data;

namespace TetrisApp.UI;

public class GameForm : Form
{
    private TetrisGame _game = new TetrisGame();
    private BufferedPanel _gamePanel = null!;
    private Label _lblScore = null!;
    private Label _lblLevel = null!;
    private Label _lblLines = null!;
    private BufferedPanel _nextPanel = null!;
    private string _username;
    private ScoreRepository _scoreRepo = new ScoreRepository();

    public GameForm(string username)
    {
        _username = username;
        Text = $"Tetris - Player: {username}";
        Size = new Size(520, 700);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.Black;
        InitializeComponents();
        _game.StateChanged += OnStateChanged;
        _game.GameEnded += OnGameEnded;
        _game.Start();
    }

    private void InitializeComponents()
    {
        _gamePanel = new BufferedPanel
        {
            Location = new Point(20, 20),
            Size = new Size(300, 600),
            BackColor = Color.Black,
            BorderStyle = BorderStyle.FixedSingle
        };
        _gamePanel.Paint += GamePanel_Paint;

        _lblScore = new Label
        {
            Text = "Score: 0",
            Location = new Point(340, 20),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        _lblLevel = new Label
        {
            Text = "Level: 1",
            Location = new Point(340, 60),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        _lblLines = new Label
        {
            Text = "Lines: 0",
            Location = new Point(340, 100),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        var lblNext = new Label
        {
            Text = "Next:",
            Location = new Point(340, 150),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        _nextPanel = new BufferedPanel
        {
            Location = new Point(340, 180),
            Size = new Size(120, 120),
            BackColor = Color.Black,
            BorderStyle = BorderStyle.FixedSingle
        };
        _nextPanel.Paint += NextPanel_Paint;

        var lblControls = new Label
        {
            Text = "Controls:\n← / → Move\n↑ Rotate\n↓ Soft Drop\nSpace Hard Drop",
            Location = new Point(340, 320),
            AutoSize = true,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 10)
        };

        Controls.Add(_gamePanel);
        Controls.Add(_lblScore);
        Controls.Add(_lblLevel);
        Controls.Add(_lblLines);
        Controls.Add(lblNext);
        Controls.Add(_nextPanel);
        Controls.Add(lblControls);
    }

    private void GamePanel_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        int cellW = _gamePanel.Width / TetrisBoard.Width;
        int cellH = _gamePanel.Height / TetrisBoard.Height;

        for (int r = 0; r < TetrisBoard.Height; r++)
        {
            for (int c = 0; c < TetrisBoard.Width; c++)
            {
                var rect = new Rectangle(c * cellW, r * cellH, cellW - 1, cellH - 1);
                if (_game.Board.Grid[r, c] != 0)
                {
                    using var brush = new SolidBrush(_game.Board.Colors[r, c]);
                    g.FillRectangle(brush, rect);
                }
                else
                {
                    g.DrawRectangle(Pens.DarkGray, rect);
                }
            }
        }

        if (_game.CurrentPiece != null)
        {
            var piece = _game.CurrentPiece;
            using var brush = new SolidBrush(piece.Color);
            int rows = piece.Shape.GetLength(0);
            int cols = piece.Shape.GetLength(1);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (piece.Shape[r, c] == 0) continue;
                    int x = (piece.X + c) * cellW;
                    int y = (piece.Y + r) * cellH;
                    if (y >= 0)
                        g.FillRectangle(brush, new Rectangle(x, y, cellW - 1, cellH - 1));
                }
            }
        }
    }

    private void NextPanel_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.Black);
        if (_game.NextPiece == null) return;

        var piece = _game.NextPiece;
        int rows = piece.Shape.GetLength(0);
        int cols = piece.Shape.GetLength(1);
        int cellW = _nextPanel.Width / 4;
        int cellH = _nextPanel.Height / 4;
        using var brush = new SolidBrush(piece.Color);
        int offsetX = (4 - cols) * cellW / 2;
        int offsetY = (4 - rows) * cellH / 2;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (piece.Shape[r, c] == 0) continue;
                g.FillRectangle(brush, new Rectangle(offsetX + c * cellW, offsetY + r * cellH, cellW - 1, cellH - 1));
            }
        }
    }

    private void OnStateChanged()
    {
        _lblScore.Text = $"Score: {_game.Score}";
        _lblLevel.Text = $"Level: {_game.Level}";
        _lblLines.Text = $"Lines: {_game.Lines}";
        _gamePanel.Invalidate();
        _nextPanel.Invalidate();
    }

    private void OnGameEnded()
    {
        _scoreRepo.Save(new Score
        {
            Username = _username,
            Points = _game.Score,
            Level = _game.Level,
            Lines = _game.Lines,
            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        });

        MessageBox.Show(
            $"Game Over!\nScore: {_game.Score}\nLevel: {_game.Level}\nLines: {_game.Lines}",
            "Game Over",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        using var hs = new HighScoreForm();
        hs.ShowDialog(this);
        this.Close();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Left: _game.MoveLeft(); return true;
            case Keys.Right: _game.MoveRight(); return true;
            case Keys.Up: _game.Rotate(); return true;
            case Keys.Down: _game.MoveDown(); return true;
            case Keys.Space: _game.HardDrop(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _game.Stop();
        base.OnFormClosing(e);
    }
}
