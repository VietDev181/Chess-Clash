using System;

public class GameService : IBoardService
{
    private float whiteTime = 600f;
    private float blackTime = 600f;
    // ─── State Machine ────────────────────────────────────────────────────────
    public GameStateMachine StateMachine { get; private set; }

    public void SetStateMachine(GameStateMachine machine)
    {
        StateMachine = machine;
    }

    private ChessPiece[,] positions = new ChessPiece[8, 8];
    private PlayerColor currentPlayer = PlayerColor.White;
    private bool gameOver = false;
    public event Action<string> OnWinner;
    public event Action<PlayerColor> OnTurnChanged;
    public event Action<int,int> OnCheck;

    public float GetWhiteTime() => whiteTime;
    public float GetBlackTime() => blackTime;

    public bool PositionOnBoard(int x, int y)
        => x >= 0 && y >= 0 && x < 8 && y < 8;

    public ChessPiece GetPieceAt(int x, int y)
        => positions[x, y];

    public void SetPieceAt(ChessPiece piece)
        => positions[piece.X, piece.Y] = piece;

    public void ClearPosition(int x, int y)
        => positions[x, y] = null;

    public PlayerColor GetCurrentPlayer() => currentPlayer;
    public bool IsGameOver() => gameOver;

    public void NextTurn()
    {
        currentPlayer = currentPlayer == PlayerColor.White
            ? PlayerColor.Black
            : PlayerColor.White;

        OnTurnChanged?.Invoke(currentPlayer);
        CheckForCheck(currentPlayer);
    }

    public void UpdateTimer(float deltaTime)
    {
        if (gameOver) return;

        if (currentPlayer == PlayerColor.White)
            whiteTime -= deltaTime;
        else
            blackTime -= deltaTime;

        if (whiteTime <= 0)
        {
            Winner("black");
        }

        if (blackTime <= 0)
        {
            Winner("white");
        }
    }

    public void Winner(string playerWinner)
    {
        gameOver = true;
        OnWinner?.Invoke(playerWinner);
        StateMachine?.ChangeState(GameStateType.GameOver);
    }

    public void ResetGame()
    {
        positions = new ChessPiece[8, 8];
        currentPlayer = PlayerColor.White;
        gameOver = false;
    }

    public void CheckForCheck(PlayerColor kingColor)
    {
        ChessPiece king = null;

        for (int x = 0; x < 8; x++)
        for (int y = 0; y < 8; y++)
        {
            var piece = positions[x, y];

            if (piece != null &&
                piece.Type == PieceType.King &&
                piece.Color == kingColor)
            {
                king = piece;
                break;
            }
        }

        if (king == null) return;

        if (IsSquareAttacked(king.X, king.Y, kingColor))
        {
            UnityEngine.Debug.Log("CHECK!");
            OnCheck?.Invoke(king.X, king.Y); // 👈 cảnh báo chiếu
        }
    }

    private bool IsSquareAttacked(int x, int y, PlayerColor kingColor)
    {
        for (int i = 0; i < 8; i++)
        for (int j = 0; j < 8; j++)
        {
            var piece = positions[i, j];

            if (piece == null) continue;
            if (piece.Color == kingColor) continue;

            if (CanPieceAttack(piece, x, y))
                return true;
        }

        return false;
    }

    private bool CanPieceAttack(ChessPiece piece, int targetX, int targetY)
    {
        int dx = targetX - piece.X;
        int dy = targetY - piece.Y;

        switch (piece.Type)
        {
            case PieceType.Rook:
                if (dx == 0 || dy == 0)
                    return IsPathClear(piece.X, piece.Y, targetX, targetY);
                return false;

            case PieceType.Bishop:
                if (Math.Abs(dx) == Math.Abs(dy))
                    return IsPathClear(piece.X, piece.Y, targetX, targetY);
                return false;

            case PieceType.Queen:
                if (dx == 0 || dy == 0 || Math.Abs(dx) == Math.Abs(dy))
                    return IsPathClear(piece.X, piece.Y, targetX, targetY);
                return false;

            case PieceType.Knight:
                return (Math.Abs(dx) == 2 && Math.Abs(dy) == 1) ||
                    (Math.Abs(dx) == 1 && Math.Abs(dy) == 2);

            case PieceType.Pawn:
                return Math.Abs(dx) == 1 &&
                    dy == (piece.Color == PlayerColor.White ? 1 : -1);

            case PieceType.King:
                return Math.Abs(dx) <= 1 && Math.Abs(dy) <= 1;
        }

        return false;
    }

    private bool IsPathClear(int startX, int startY, int targetX, int targetY)
    {
        int dx = Math.Sign(targetX - startX);
        int dy = Math.Sign(targetY - startY);

        int x = startX + dx;
        int y = startY + dy;

        while (x != targetX || y != targetY)
        {
            if (positions[x, y] != null)
                return false;

            x += dx;
            y += dy;
        }

        return true;
    }
}
