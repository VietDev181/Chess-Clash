public interface IBoardService
{
    bool PositionOnBoard(int x, int y);
    ChessPiece GetPieceAt(int x, int y);
    void SetPieceAt(ChessPiece piece);
    void ClearPosition(int x, int y);

    PlayerColor GetCurrentPlayer();
    bool IsGameOver();
    void NextTurn();
    void Winner(string playerWinner);
}
