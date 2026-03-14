public class ChessPiece
{
    public PieceType Type  { get; }
    public PlayerColor Color { get; }
    public int X { get; set; }
    public int Y { get; set; }

    public string PieceName => $"{Color.ToString().ToLower()}_{Type.ToString().ToLower()}";

    public ChessPiece(PieceType type, PlayerColor color, int x, int y)
    {
        Type = type;
        Color = color;
        X = x;
        Y = y;
    }
}
