using UnityEngine;

public class Chessman : MonoBehaviour
{
    public Sprite black_queen, black_knight, black_bishop,
                  black_king, black_rook, black_pawn;
    public Sprite white_queen, white_knight, white_bishop,
                  white_king, white_rook, white_pawn;

    private GameController controller;
    private GameObject movePlatePrefab;
    private SpriteRenderer sr;

    private int xBoard = -1;
    private int yBoard = -1;
    private string player;          // "white" | "black"

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    public void Activate(GameController ctrl)
    {
        controller = ctrl;
        SetCoords();
        ApplySprite();
    }

    public void SetMovePlatePrefab(GameObject prefab) => movePlatePrefab = prefab;

    private void ApplySprite()
    {
        switch (this.name)
        {
            case "black_queen": sr.sprite = black_queen; player = "black"; break;
            case "black_knight": sr.sprite = black_knight; player = "black"; break;
            case "black_bishop": sr.sprite = black_bishop; player = "black"; break;
            case "black_king": sr.sprite = black_king; player = "black"; break;
            case "black_rook": sr.sprite = black_rook; player = "black"; break;
            case "black_pawn": sr.sprite = black_pawn; player = "black"; break;

            case "white_queen": sr.sprite = white_queen; player = "white"; break;
            case "white_knight": sr.sprite = white_knight; player = "white"; break;
            case "white_bishop": sr.sprite = white_bishop; player = "white"; break;
            case "white_king": sr.sprite = white_king; player = "white"; break;
            case "white_rook": sr.sprite = white_rook; player = "white"; break;
            case "white_pawn": sr.sprite = white_pawn; player = "white"; break;
        }
    }

    // ─── Coords ───────────────────────────────────────────────────────────────
    public void SetCoords()
    {
        float x = xBoard * 0.66f + (-2.3f);
        float y = yBoard * 0.66f + (-2.3f);
        transform.position = new Vector3(x, y, -1.0f);
    }

    public int GetXBoard() => xBoard;
    public int GetYBoard() => yBoard;
    public string GetPlayer() => player;

    public void SetXBoard(int x) => xBoard = x;
    public void SetYBoard(int y) => yBoard = y;

    // ─── Input ────────────────────────────────────────────────────────────────
    private void OnMouseUp()
    {
        if (!controller.IsGameOver() && controller.GetCurrentPlayer() == player)
        {
            DestroyMovePlates();
            InitiateMovePlates();
        }
    }

    // ─── MovePlate management ─────────────────────────────────────────────────
    public void DestroyMovePlates()
    {
        foreach (GameObject mp in GameObject.FindGameObjectsWithTag("MovePlate"))
            Destroy(mp);
    }

    public void InitiateMovePlates()
    {
        switch (this.name)
        {
            case "black_queen":
            case "white_queen":
                LineMovePlate(1, 0); LineMovePlate(0, 1);
                LineMovePlate(1, 1); LineMovePlate(-1, 0);
                LineMovePlate(0, -1); LineMovePlate(-1, -1);
                LineMovePlate(-1, 1); LineMovePlate(1, -1);
                break;
            case "black_knight":
            case "white_knight":
                LMovePlate();
                break;
            case "black_bishop":
            case "white_bishop":
                LineMovePlate(1, 1); LineMovePlate(1, -1);
                LineMovePlate(-1, 1); LineMovePlate(-1, -1);
                break;
            case "black_king":
            case "white_king":
                SurroundMovePlate();
                break;
            case "black_rook":
            case "white_rook":
                LineMovePlate(1, 0); LineMovePlate(0, 1);
                LineMovePlate(-1, 0); LineMovePlate(0, -1);
                break;
            case "black_pawn":
                PawnMovePlate(xBoard, yBoard - 1);
                break;
            case "white_pawn":
                PawnMovePlate(xBoard, yBoard + 1);
                break;
        }
    }

    // ─── Movement patterns ────────────────────────────────────────────────────
    public void LineMovePlate(int xInc, int yInc)
    {
        int x = xBoard + xInc;
        int y = yBoard + yInc;

        while (controller.PositionOnBoard(x, y) && controller.GetPosition(x, y) == null)
        {
            MovePlateSpawn(x, y);
            x += xInc;
            y += yInc;
        }

        if (controller.PositionOnBoard(x, y) &&
            controller.GetPosition(x, y).GetComponent<Chessman>().player != player)
        {
            MovePlateAttackSpawn(x, y);
        }
    }

    public void LMovePlate()
    {
        PointMovePlate(xBoard + 1, yBoard + 2);
        PointMovePlate(xBoard - 1, yBoard + 2);
        PointMovePlate(xBoard + 2, yBoard + 1);
        PointMovePlate(xBoard + 2, yBoard - 1);
        PointMovePlate(xBoard + 1, yBoard - 2);
        PointMovePlate(xBoard - 1, yBoard - 2);
        PointMovePlate(xBoard - 2, yBoard + 1);
        PointMovePlate(xBoard - 2, yBoard - 1);
    }

    public void SurroundMovePlate()
    {
        PointMovePlate(xBoard, yBoard + 1);
        PointMovePlate(xBoard, yBoard - 1);
        PointMovePlate(xBoard - 1, yBoard);
        PointMovePlate(xBoard - 1, yBoard - 1);
        PointMovePlate(xBoard - 1, yBoard + 1);
        PointMovePlate(xBoard + 1, yBoard);
        PointMovePlate(xBoard + 1, yBoard - 1);
        PointMovePlate(xBoard + 1, yBoard + 1);
    }

    public void PointMovePlate(int x, int y)
    {
        if (!controller.PositionOnBoard(x, y)) return;

        GameObject cp = controller.GetPosition(x, y);
        if (cp == null)
            MovePlateSpawn(x, y);
        else if (cp.GetComponent<Chessman>().player != player)
            MovePlateAttackSpawn(x, y);
    }

    public void PawnMovePlate(int x, int y)
    {
        if (!controller.PositionOnBoard(x, y)) return;

        // ── Forward 1 square ─────────────────────────────────────────────────
        if (controller.GetPosition(x, y) == null)
        {
            MovePlateSpawn(x, y);

            // ── Forward 2 squares on first move ──────────────────────────────
            bool isFirstMove = (player == "white" && yBoard == 1) ||
                               (player == "black" && yBoard == 6);

            if (isFirstMove)
            {
                int yTwo = (player == "white") ? yBoard + 2 : yBoard - 2;
                if (controller.PositionOnBoard(x, yTwo) && controller.GetPosition(x, yTwo) == null)
                    MovePlateSpawn(x, yTwo);
            }
        }

        // ── Diagonal attacks ─────────────────────────────────────────────────
        if (controller.PositionOnBoard(x + 1, y) &&
            controller.GetPosition(x + 1, y) != null &&
            controller.GetPosition(x + 1, y).GetComponent<Chessman>().player != player)
        {
            MovePlateAttackSpawn(x + 1, y);
        }

        if (controller.PositionOnBoard(x - 1, y) &&
            controller.GetPosition(x - 1, y) != null &&
            controller.GetPosition(x - 1, y).GetComponent<Chessman>().player != player)
        {
            MovePlateAttackSpawn(x - 1, y);
        }
    }

    // ─── MovePlate spawning ───────────────────────────────────────────────────
    public void MovePlateSpawn(int matrixX, int matrixY)
    {
        Vector3 pos = BoardToWorld(matrixX, matrixY);
        GameObject mp = Instantiate(movePlatePrefab, pos, Quaternion.identity);
        var mps = mp.GetComponent<MovePlate>();
        mps.SetController(controller);
        mps.SetReference(gameObject);
        mps.SetCoords(matrixX, matrixY);
    }

    public void MovePlateAttackSpawn(int matrixX, int matrixY)
    {
        Vector3 pos = BoardToWorld(matrixX, matrixY);
        GameObject mp = Instantiate(movePlatePrefab, pos, Quaternion.identity);
        var mps = mp.GetComponent<MovePlate>();
        mps.attack = true;
        mps.SetController(controller);
        mps.SetReference(gameObject);
        mps.SetCoords(matrixX, matrixY);
    }

    private static Vector3 BoardToWorld(int x, int y)
        => new Vector3(x * 0.66f + (-2.3f), y * 0.66f + (-2.3f), -3.0f);
}
