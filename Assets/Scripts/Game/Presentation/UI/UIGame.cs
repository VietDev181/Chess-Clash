using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGame : MonoBehaviour
{
    [SerializeField] private GameController gameController;
    [SerializeField] private AudioService audioService;
    
    public Button homeButton;
    public Button pauseButton;
    public Button settingButton;
    public Button resumeButton;
    public Button resumeSettingButton;
    public Button replayButton;
    public Button replayWinGameButton;

    [Header("UI Texts")]
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private TextMeshProUGUI restartText;

    [Header("UI Slider")]
    [SerializeField] private Slider whiteTimerSlider;
    [SerializeField] private Slider blackTimerSlider;

    [SerializeField] private Image whiteSliderFill;
    [SerializeField] private Image blackSliderFill;

    private float maxTime = 600f;

    [Header("UI Panel")]
    public GameObject pausePanel;
    public GameObject setttingPanel;
    public GameObject winGamePanel;

    private void Start()
    {
        Time.timeScale = 1f;
        audioService.PlayGameBGM();
        
        homeButton.onClick.AddListener(OnHomeGame);
        pauseButton.onClick.AddListener(OnPauseGame);
        settingButton.onClick.AddListener(OnSettingGame);
        resumeButton.onClick.AddListener(OnResumeGame);
        resumeSettingButton.onClick.AddListener(OnResumeGame);
        replayButton.onClick.AddListener(OnReplayGame);
        replayWinGameButton.onClick.AddListener(OnReplayGame);

        whiteTimerSlider.maxValue = maxTime;
        blackTimerSlider.maxValue = maxTime;

        whiteTimerSlider.value = maxTime;
        blackTimerSlider.value = maxTime;

        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        winGamePanel.SetActive(false);

        HighlightTurn(PlayerColor.White);
    }

    private void OnHomeGame()
    {
        audioService.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }

    private void OnPauseGame()
    {
        audioService.PlayClick();
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    private void OnSettingGame()
    {
        audioService.PlayClick();
        Time.timeScale = 0f;
        setttingPanel.SetActive(true);
    }

    private void OnResumeGame()
    {
        audioService.PlayClick();
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
    }

    private void OnReplayGame()
    {
        Time.timeScale = 1f;
        audioService.PlayClick();
        audioService.PlayGameBGM();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void UpdateClock(float white, float black)
    {
        whiteTimerSlider.value = white;
        blackTimerSlider.value = black;

        winnerText.text = $"{FormatTime(white)}  |  {FormatTime(black)}";
    }

    public void HighlightTurn(PlayerColor player)
    {
        if (player == PlayerColor.White)
        {
            whiteSliderFill.color = Color.white;
            blackSliderFill.color = new Color(0.4f, 0.4f, 0.4f);
        }
        else
        {
            blackSliderFill.color = Color.white;
            whiteSliderFill.color = new Color(0.4f, 0.4f, 0.4f);
        }
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    public void ShowWinner(string playerWinner)
    {
        audioService.PlayGameOverBGM();
        Time.timeScale = 0f;
        winGamePanel.SetActive(true);
        winnerText.text = $"{playerWinner} is the winner";
    }
}
