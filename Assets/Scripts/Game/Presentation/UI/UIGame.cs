using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGame : MonoBehaviour
{
    [SerializeField] private GameController gameController;
    [SerializeField] private AudioService audioService;
    
    public Button homeButton;
    public Button pauseButton;
    public Button settingButton;
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private TextMeshProUGUI restartText;

    private void Awake()
    {
        HideEndGameUI();
    }

    /// <summary>Called by GameController when GameService fires OnWinner.</summary>
    public void ShowWinner(string playerWinner)
    {
        winnerText.text = $"{playerWinner} is the winner";
        winnerText.enabled = true;
        restartText.enabled = true;
    }

    public void HideEndGameUI()
    {
        if (winnerText != null) winnerText.enabled = false;
        if (restartText != null) restartText.enabled = false;
    }
}
