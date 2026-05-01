namespace TetrisApp.Game;

public class TetrisGame
{
    public TetrisBoard Board { get; private set; } = new TetrisBoard();
    public Tetromino? CurrentPiece { get; private set; }
    public Tetromino? NextPiece { get; private set; }
    public int Score { get; private set; }
    public int Level { get; private set; } = 1;
    public int Lines { get; private set; }
    public bool GameOver { get; private set; }

    public event Action? StateChanged;
    public event Action? GameEnded;

    private System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();

    public TetrisGame()
    {
        _timer.Tick += (s, e) => Tick();
        Reset();
    }

    public void Reset()
    {
        Board.Reset();
        Score = 0;
        Level = 1;
        Lines = 0;
        GameOver = false;
        CurrentPiece = Tetromino.RandomPiece();
        NextPiece = Tetromino.RandomPiece();
        _timer.Interval = 800;
        _timer.Start();
        StateChanged?.Invoke();
    }

    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();

    public void Tick()
    {
        if (GameOver || CurrentPiece == null) return;
        if (!Board.IsValid(CurrentPiece, CurrentPiece.X, CurrentPiece.Y + 1))
        {
            Board.LockPiece(CurrentPiece);
            int cleared = Board.ClearLines();
            if (cleared > 0)
            {
                Lines += cleared;
                Score += cleared switch
                {
                    1 => 40 * Level,
                    2 => 100 * Level,
                    3 => 300 * Level,
                    4 => 1200 * Level,
                    _ => 0
                };
                Level = (Lines / 10) + 1;
                _timer.Interval = Math.Max(50, 800 - (Level - 1) * 75);
            }
            CurrentPiece = NextPiece;
            NextPiece = Tetromino.RandomPiece();
            if (CurrentPiece == null || !Board.IsValid(CurrentPiece, CurrentPiece.X, CurrentPiece.Y))
            {
                GameOver = true;
                _timer.Stop();
                GameEnded?.Invoke();
            }
        }
        else
        {
            CurrentPiece.Y++;
        }
        StateChanged?.Invoke();
    }

    public void MoveLeft()
    {
        if (GameOver || CurrentPiece == null) return;
        if (Board.IsValid(CurrentPiece, CurrentPiece.X - 1, CurrentPiece.Y))
            CurrentPiece.X--;
        StateChanged?.Invoke();
    }

    public void MoveRight()
    {
        if (GameOver || CurrentPiece == null) return;
        if (Board.IsValid(CurrentPiece, CurrentPiece.X + 1, CurrentPiece.Y))
            CurrentPiece.X++;
        StateChanged?.Invoke();
    }

    public void MoveDown()
    {
        if (GameOver || CurrentPiece == null) return;
        if (Board.IsValid(CurrentPiece, CurrentPiece.X, CurrentPiece.Y + 1))
        {
            CurrentPiece.Y++;
            Score += 1;
        }
        StateChanged?.Invoke();
    }

    public void Rotate()
    {
        if (GameOver || CurrentPiece == null) return;
        CurrentPiece.Rotate();
        if (!Board.IsValid(CurrentPiece, CurrentPiece.X, CurrentPiece.Y))
        {
            bool ok = false;
            foreach (int dx in new[] { -1, 1, -2, 2 })
            {
                if (Board.IsValid(CurrentPiece, CurrentPiece.X + dx, CurrentPiece.Y))
                {
                    CurrentPiece.X += dx;
                    ok = true;
                    break;
                }
            }
            if (!ok) CurrentPiece.Unrotate();
        }
        StateChanged?.Invoke();
    }

    public void HardDrop()
    {
        if (GameOver || CurrentPiece == null) return;
        while (Board.IsValid(CurrentPiece, CurrentPiece.X, CurrentPiece.Y + 1))
        {
            CurrentPiece.Y++;
            Score += 2;
        }
        StateChanged?.Invoke();
    }
}
