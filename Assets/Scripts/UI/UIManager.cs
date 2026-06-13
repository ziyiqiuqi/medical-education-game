using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI 管理器 - 管理游戏的用户界面
/// </summary>
public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    
    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<UIManager>();
            }
            return _instance;
        }
    }

    // 游戏中 UI 元素
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI organInfoText;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button menuButton;
    
    // 菜单 UI 元素
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button startButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    private float _gameTimer = 0f;
    private int _displayedScore = 0;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void Start()
    {
        InitializeButtons();
        UpdateUI();
    }

    private void Update()
    {
        if (GameManager.Instance.GetGameState() == GameManager.GameState.Playing)
        {
            _gameTimer += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    /// <summary>
    /// 初始化按钮事件
    /// </summary>
    private void InitializeButtons()
    {
        if (startButton != null)
            startButton.onClick.AddListener(() => GameManager.Instance.StartNewGame());
        
        if (pauseButton != null)
            pauseButton.onClick.AddListener(() => TogglePause());
        
        if (resumeButton != null)
            resumeButton.onClick.AddListener(() => TogglePause());
        
        if (menuButton != null || mainMenuButton != null)
        {
            Button btn = menuButton != null ? menuButton : mainMenuButton;
            btn.onClick.AddListener(() => GameManager.Instance.ReturnToMenu());
        }
    }

    /// <summary>
    /// 切换暂停状态
    /// </summary>
    private void TogglePause()
    {
        GameManager.Instance.TogglePause();
        
        if (pausePanel != null)
        {
            pausePanel.SetActive(GameManager.Instance.GetGameState() == GameManager.GameState.Paused);
        }
    }

    /// <summary>
    /// 更新 UI 显示
    /// </summary>
    public void UpdateUI()
    {
        UpdateScoreDisplay();
        UpdateLevelDisplay();
    }

    /// <summary>
    /// 更新分数显示
    /// </summary>
    private void UpdateScoreDisplay()
    {
        int currentScore = GameManager.Instance.GetTotalScore();
        if (currentScore != _displayedScore && scoreText != null)
        {
            _displayedScore = currentScore;
            scoreText.text = $"Score: {_displayedScore}";
        }
    }

    /// <summary>
    /// 更新关卡显示
    /// </summary>
    private void UpdateLevelDisplay()
    {
        if (levelText != null)
        {
            levelText.text = $"Level: {GameManager.Instance.GetCurrentLevel()}";
        }
    }

    /// <summary>
    /// 更新计时器显示
    /// </summary>
    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int minutes = (int)(_gameTimer / 60);
            int seconds = (int)(_gameTimer % 60);
            timerText.text = $"Time: {minutes:00}:{seconds:00}";
        }
    }

    /// <summary>
    /// 显示器官信息
    /// </summary>
    public void ShowOrganInfo(string organName, string description)
    {
        if (organInfoText != null)
        {
            organInfoText.text = $"<b>{organName}</b>\n{description}";
        }
    }

    /// <summary>
    /// 隐藏器官信息
    /// </summary>
    public void HideOrganInfo()
    {
        if (organInfoText != null)
        {
            organInfoText.text = "";
        }
    }

    /// <summary>
    /// 显示游戏完成消息
    /// </summary>
    public void ShowLevelComplete()
    {
        if (gamePanel != null)
            gamePanel.SetActive(false);
        
        // 这里可以显示一个特殊的完成面板
    }

    /// <summary>
    /// 显示菜单
    /// </summary>
    public void ShowMenu()
    {
        if (menuPanel != null)
            menuPanel.SetActive(true);
        if (gamePanel != null)
            gamePanel.SetActive(false);
    }

    /// <summary>
    /// 显示游戏界面
    /// </summary>
    public void ShowGameUI()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);
        if (gamePanel != null)
            gamePanel.SetActive(true);
    }
}
