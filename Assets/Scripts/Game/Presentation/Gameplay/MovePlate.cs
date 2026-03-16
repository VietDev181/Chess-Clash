using UnityEngine;

public class MovePlate : MonoBehaviour
{
    private GameController controller;
    private GameObject reference;
    private SpriteRenderer sr;

    private int matrixX;
    private int matrixY;

    public bool attack = false;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        if (attack && sr != null)
        {
            sr.color = new Color(0f, 1f, 0f, 1f);
        }
    }

    private void OnMouseUp()
    {
        if (attack)
        {
            GameObject victim = controller.GetPosition(matrixX, matrixY);
            if (victim != null)
            {
                if (victim.name == "white_king") controller.Winner("black");
                if (victim.name == "black_king") controller.Winner("white");
                Destroy(victim);
            }
        }

        Chessman cm = reference.GetComponent<Chessman>();

        controller.SetPositionEmpty(cm.GetXBoard(), cm.GetYBoard());

        cm.SetXBoard(matrixX);
        cm.SetYBoard(matrixY);
        cm.SetCoords();

        controller.SetPosition(reference);

        controller.NextTurn();

        cm.DestroyMovePlates();
    }

    public void SetController(GameController ctrl) => controller = ctrl;
    public void SetReference(GameObject obj) => reference = obj;
    public void SetCoords(int x, int y) { matrixX = x; matrixY = y; }

    public GameObject GetReference() => reference;
}
