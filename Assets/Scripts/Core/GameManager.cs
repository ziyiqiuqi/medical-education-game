using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 游戏管理器 - 管理游戏的全局状态和生命周期
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject gameManagerObject = new GameObject("GameManager");
                    _instance = gameManagerObject.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    // 游戏状态
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver,
        LevelComplete
    }

    private GameState _currentGameState = GameState.Menu;
    
    [SerializeField] private float gameSpeed = 1f;
    private int currentLevel = 1;
    private int totalScore = 0;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SetGameState(GameState.Menu);
    }

    /// <summary>
    /// 设置游戏状态
    /// </summary>
    public void SetGameState(GameState newState)
    {
        _currentGameState = newState;
        
        switch (_currentGameState)
        {
            case GameState.Playing:
                Time.timeScale = gameSpeed;
                break;
            case GameState.Paused:
                Time.timeScale = 0;
                break;
            case GameState.Menu:
            case GameState.GameOver:
            case GameState.LevelComplete:
                Time.timeScale = 1f;
                break;
        }
    }

    public GameState GetGameState()
    {
        return _currentGameState;
    }

    /// <summary>
    /// 开始新游戏
    /// </summary>
    public void StartNewGame()
    {
        currentLevel = 1;
        totalScore = 0;
        SetGameState(GameState.Playing);
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// 加载下一关
    /// </summary>
    public void LoadNextLevel()
    {
        currentLevel++;
        SetGameState(GameState.Playing);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// 返回菜单
    /// </summary>
    public void ReturnToMenu()
    {
        SetGameState(GameState.Menu);
        SceneManager.LoadScene("MenuScene");
    }

    /// <summary>
    /// 暂停/取消暂停游戏
    /// </summary>
    public void TogglePause()
    {
        if (_currentGameState == GameState.Playing)
        {
            SetGameState(GameState.Paused);
        }
        else if (_currentGameState == GameState.Paused)
        {
            SetGameState(GameState.Playing);
        }
    }

    /// <summary>
    /// 添加分数
    /// </summary>
    public void AddScore(int points)
    {
        totalScore += points;
        Debug.Log($"Score: {totalScore}");
    }

    public int GetTotalScore() => totalScore;
    public int GetCurrentLevel() => currentLevel;
    
    public void SetGameSpeed(float speed)
    {
        gameSpeed = speed;
        if (_currentGameState == GameState.Playing)
        {
            Time.timeScale = gameSpeed;
        }
    }
}
