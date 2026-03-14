using System;

/// <summary>
/// Application-layer service owning the chess domain state.
/// Pure C# — no Unity dependencies.
/// Replaces the state-management parts of the old Game.cs.
/// </summary>
public class GameService : IBoardService
{
    // ─── State Machine ────────────────────────────────────────────────────────
    public GameStateMachine StateMachine { get; private set; }

    public void SetStateMachine(GameStateMachine machine)
    {
        StateMachine = machine;
    }

    // ─── Board State ──────────────────────────────────────────────────────────
    private ChessPiece[,] positions = new ChessPiece[8, 8];
    private PlayerColor currentPlayer = PlayerColor.White;
    private bool gameOver = false;

    // ─── Events (Presentation subscribes) ────────────────────────────────────
    /// <summary>Fired when a player wins. Param = "white" or "black".</summary>
    public event Action<string> OnWinner;
    /// <summary>Fired after each turn switch.</summary>
    public event Action<PlayerColor> OnTurnChanged;

    // ─── IBoardService ────────────────────────────────────────────────────────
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
    }

    public void Winner(string playerWinner)
    {
        gameOver = true;
        OnWinner?.Invoke(playerWinner);
        StateMachine?.ChangeState(GameStateType.GameOver);
    }

    // ─── Lifecycle ────────────────────────────────────────────────────────────
    /// <summary>Called by PlayingState.Enter() to reset between games.</summary>
    public void ResetGame()
    {
        positions = new ChessPiece[8, 8];
        currentPlayer = PlayerColor.White;
        gameOver = false;
    }
}
