using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    // ─── Inspector ─────────────────────────────────────────────────────────────
    [SerializeField] private GameObject chesspiecePrefab;
    [SerializeField] private GameObject movePlatePrefab;
    [SerializeField] private GameObject checkWarningPrefab;

    // ─── Injected ──────────────────────────────────────────────────────────────
    private GameService gameService;
    private UIGame uiGame;

    // ─── GameObject tracking (mirrors domain board) ────────────────────────────
    private GameObject[,] pieceObjects = new GameObject[8, 8];

    // ─── Init (called by GameBootstrapper) ────────────────────────────────────
    public void Initialize(GameService service, UIGame ui)
    {
        gameService = service;
        uiGame = ui;

        // Subscribe to domain events
        gameService.OnWinner += HandleWinner;
        gameService.OnTurnChanged += HandleTurnChanged;
        gameService.OnCheck += HandleCheck;
    }

    // ─── Spawn ────────────────────────────────────────────────────────────────
    /// <summary>Called by GameBootstrapper after PlayingState.Enter().</summary>
    public void SpawnPieces()
    {
        // White back rank
        SpawnPiece("white_rook", 0, 0); SpawnPiece("white_knight", 1, 0);
        SpawnPiece("white_bishop", 2, 0); SpawnPiece("white_queen", 3, 0);
        SpawnPiece("white_king", 4, 0); SpawnPiece("white_bishop", 5, 0);
        SpawnPiece("white_knight", 6, 0); SpawnPiece("white_rook", 7, 0);

        // White pawns
        for (int i = 0; i < 8; i++) SpawnPiece("white_pawn", i, 1);

        // Black back rank
        SpawnPiece("black_rook", 0, 7); SpawnPiece("black_knight", 1, 7);
        SpawnPiece("black_bishop", 2, 7); SpawnPiece("black_queen", 3, 7);
        SpawnPiece("black_king", 4, 7); SpawnPiece("black_bishop", 5, 7);
        SpawnPiece("black_knight", 6, 7); SpawnPiece("black_rook", 7, 7);

        // Black pawns
        for (int i = 0; i < 8; i++) SpawnPiece("black_pawn", i, 6);
    }

    private void SpawnPiece(string pieceName, int x, int y)
    {
        GameObject obj = Instantiate(chesspiecePrefab, new Vector3(0, 0, -1), Quaternion.identity);
        Chessman cm = obj.GetComponent<Chessman>();

        cm.name = pieceName;
        cm.SetXBoard(x);
        cm.SetYBoard(y);
        cm.SetMovePlatePrefab(movePlatePrefab);
        cm.Activate(this);

        // Register in domain
        PlayerColor color = pieceName.StartsWith("white") ? PlayerColor.White : PlayerColor.Black;
        PieceType type = ParsePieceType(pieceName);
        var piece = new ChessPiece(type, color, x, y);
        gameService.SetPieceAt(piece);

        // Track GameObject
        pieceObjects[x, y] = obj;
    }

    // ─── IBoardService pass-throughs (used by Chessman / MovePlate) ───────────
    public bool PositionOnBoard(int x, int y) => gameService.PositionOnBoard(x, y);
    public string GetCurrentPlayer() => gameService.GetCurrentPlayer() == PlayerColor.White ? "white" : "black";
    public bool IsGameOver() => gameService.IsGameOver();
    private GameObject checkWarningObject;
    public void ShowCheckWarning(int x, int y)
    {
        if (checkWarningObject != null)
            Destroy(checkWarningObject);

        GameObject king = GetPosition(x, y);

        checkWarningObject = Instantiate(
            checkWarningPrefab,
            king.transform.position,
            Quaternion.identity
        );
    }

    public void ClearCheckWarning()
    {
        if (checkWarningObject != null)
            Destroy(checkWarningObject);
    }

    private void HandleCheck(int x, int y)
    {
        Debug.Log($"SHOW CHECK WARNING AT {x},{y}");
        ShowCheckWarning(x, y);
    }

    /// <summary>Returns the piece's GameObject at (x,y), or null if empty.</summary>
    public GameObject GetPosition(int x, int y) => pieceObjects[x, y];

    public void SetPosition(GameObject obj)
    {
        Chessman cm = obj.GetComponent<Chessman>();
        int x = cm.GetXBoard();
        int y = cm.GetYBoard();

        pieceObjects[x, y] = obj;

        // Keep domain board in sync
        PlayerColor color = cm.GetPlayer() == "white" ? PlayerColor.White : PlayerColor.Black;
        PieceType type = ParsePieceType(cm.name);
        gameService.SetPieceAt(new ChessPiece(type, color, x, y));
    }

    public void SetPositionEmpty(int x, int y)
    {
        pieceObjects[x, y] = null;
        gameService.ClearPosition(x, y);
    }

    public void NextTurn()
    {
        ClearCheckWarning(); // xóa cảnh báo cũ trước
        gameService.NextTurn();
    }

    public void Winner(string playerWinner)
    {
        gameService.Winner(playerWinner);
    }

    // ─── Event Handlers ───────────────────────────────────────────────────────
    private void HandleWinner(string playerWinner)
    {
        uiGame.ShowWinner(playerWinner);
    }

    private void HandleTurnChanged(PlayerColor newPlayer)
    {
        uiGame.HighlightTurn(newPlayer);
    }

    // ─── Unity Lifecycle ──────────────────────────────────────────────────────
    private void Update()
    {
        if (!gameService.IsGameOver())
        {
            gameService.UpdateTimer(Time.deltaTime);
            uiGame.UpdateClock(
                gameService.GetWhiteTime(),
                gameService.GetBlackTime()
            );
        }

        if (gameService.IsGameOver() && Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnDestroy()
    {
        if (gameService == null) return;
        gameService.OnWinner -= HandleWinner;
        gameService.OnTurnChanged -= HandleTurnChanged;
        gameService.OnCheck -= HandleCheck;
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────
    private static PieceType ParsePieceType(string pieceName)
    {
        if (pieceName.Contains("queen")) return PieceType.Queen;
        if (pieceName.Contains("king")) return PieceType.King;
        if (pieceName.Contains("rook")) return PieceType.Rook;
        if (pieceName.Contains("bishop")) return PieceType.Bishop;
        if (pieceName.Contains("knight")) return PieceType.Knight;
        return PieceType.Pawn;
    }
}
