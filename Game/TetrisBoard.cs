namespace TetrisApp.Game;

public class TetrisBoard
{
    public const int Width = 10;
    public const int Height = 20;
    public int[,] Grid { get; private set; } = new int[Height, Width];
    public System.Drawing.Color[,] Colors { get; private set; } = new System.Drawing.Color[Height, Width];

    public bool IsValid(Tetromino piece, int newX, int newY, int[,]? shape = null)
    {
        shape ??= piece.Shape;
        int rows = shape.GetLength(0);
        int cols = shape.GetLength(1);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (shape[r, c] == 0) continue;
                int x = newX + c;
                int y = newY + r;
                if (x < 0 || x >= Width || y >= Height) return false;
                if (y >= 0 && Grid[y, x] != 0) return false;
            }
        }
        return true;
    }

    public void LockPiece(Tetromino piece)
    {
        int rows = piece.Shape.GetLength(0);
        int cols = piece.Shape.GetLength(1);
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (piece.Shape[r, c] == 0) continue;
                int x = piece.X + c;
                int y = piece.Y + r;
                if (y >= 0 && y < Height && x >= 0 && x < Width)
                {
                    Grid[y, x] = 1;
                    Colors[y, x] = piece.Color;
                }
            }
        }
    }

    public int ClearLines()
    {
        int linesCleared = 0;
        for (int r = Height - 1; r >= 0; r--)
        {
            bool full = true;
            for (int c = 0; c < Width; c++)
            {
                if (Grid[r, c] == 0) { full = false; break; }
            }
            if (full)
            {
                linesCleared++;
                for (int rr = r; rr > 0; rr--)
                {
                    for (int c = 0; c < Width; c++)
                    {
                        Grid[rr, c] = Grid[rr - 1, c];
                        Colors[rr, c] = Colors[rr - 1, c];
                    }
                }
                for (int c = 0; c < Width; c++)
                {
                    Grid[0, c] = 0;
                    Colors[0, c] = System.Drawing.Color.Black;
                }
                r++;
            }
        }
        return linesCleared;
    }

    public void Reset()
    {
        Grid = new int[Height, Width];
        Colors = new System.Drawing.Color[Height, Width];
    }
}
