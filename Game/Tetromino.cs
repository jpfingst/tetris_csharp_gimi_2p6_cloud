namespace TetrisApp.Game;

public enum PieceType { I, O, T, S, Z, J, L }

public class Tetromino
{
    public PieceType Type { get; private set; }
    public int[,] Shape { get; private set; }
    public int X { get; set; }
    public int Y { get; set; }
    public System.Drawing.Color Color { get; private set; }

    private static readonly Random Rand = new Random();

    public Tetromino(PieceType type)
    {
        Type = type;
        Shape = GetShape(type);
        Color = GetColor(type);
        X = 3;
        Y = 0;
    }

    public static Tetromino RandomPiece()
    {
        var types = (PieceType[])Enum.GetValues(typeof(PieceType));
        return new Tetromino(types[Rand.Next(types.Length)]);
    }

    public void Rotate()
    {
        int rows = Shape.GetLength(0);
        int cols = Shape.GetLength(1);
        int[,] rotated = new int[cols, rows];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                rotated[c, rows - 1 - r] = Shape[r, c];
        Shape = rotated;
    }

    public void Unrotate()
    {
        int rows = Shape.GetLength(0);
        int cols = Shape.GetLength(1);
        int[,] unrotated = new int[cols, rows];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                unrotated[cols - 1 - c, r] = Shape[r, c];
        Shape = unrotated;
    }

    private static int[,] GetShape(PieceType type)
    {
        return type switch
        {
            PieceType.I => new int[,] { { 0,0,0,0 }, { 1,1,1,1 }, { 0,0,0,0 }, { 0,0,0,0 } },
            PieceType.O => new int[,] { { 1,1 }, { 1,1 } },
            PieceType.T => new int[,] { { 0,1,0 }, { 1,1,1 }, { 0,0,0 } },
            PieceType.S => new int[,] { { 0,1,1 }, { 1,1,0 }, { 0,0,0 } },
            PieceType.Z => new int[,] { { 1,1,0 }, { 0,1,1 }, { 0,0,0 } },
            PieceType.J => new int[,] { { 1,0,0 }, { 1,1,1 }, { 0,0,0 } },
            PieceType.L => new int[,] { { 0,0,1 }, { 1,1,1 }, { 0,0,0 } },
            _ => new int[,] { { 1 } }
        };
    }

    private static System.Drawing.Color GetColor(PieceType type)
    {
        return type switch
        {
            PieceType.I => System.Drawing.Color.Cyan,
            PieceType.O => System.Drawing.Color.Yellow,
            PieceType.T => System.Drawing.Color.Purple,
            PieceType.S => System.Drawing.Color.Green,
            PieceType.Z => System.Drawing.Color.Red,
            PieceType.J => System.Drawing.Color.Blue,
            PieceType.L => System.Drawing.Color.Orange,
            _ => System.Drawing.Color.Gray
        };
    }
}
