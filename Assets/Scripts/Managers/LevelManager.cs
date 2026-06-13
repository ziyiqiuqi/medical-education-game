using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 关卡管理器 - 管理不同的关卡和系统
/// </summary>
public class LevelManager : MonoBehaviour
{
    private static LevelManager _instance;
    
    public static LevelManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<LevelManager>();
                if (_instance == null)
                {
                    GameObject levelManagerObject = new GameObject("LevelManager");
                    _instance = levelManagerObject.AddComponent<LevelManager>();
                }
            }
            return _instance;
        }
    }

    [System.Serializable]
    public class Level
    {
        public int levelNumber;
        public string systemName;
        public string[] organIds;
        public int targetScore;
        public float timeLimit;
    }

    [SerializeField] private Level[] levels;
    private Level _currentLevel;
    private DropZone[] _currentDropZones;
    private int _matchedCount = 0;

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

    /// <summary>
    /// 加载关卡
    /// </summary>
    public void LoadLevel(int levelNumber)
    {
        if (levelNumber <= 0 || levelNumber > levels.Length)
        {
            Debug.LogError($"Invalid level number: {levelNumber}");
            return;
        }

        _currentLevel = levels[levelNumber - 1];
        _matchedCount = 0;
        InitializeLevel();
    }

    /// <summary>
    /// 初始化关卡
    /// </summary>
    private void InitializeLevel()
    {
        if (_currentLevel == null)
            return;

        Debug.Log($"Loading Level {_currentLevel.levelNumber}: {_currentLevel.systemName}");
        
        // 找到所有的放置区域
        _currentDropZones = FindObjectsOfType<DropZone>();
        
        // 订阅放置事件
        foreach (var zone in _currentDropZones)
        {
            zone.OnMatched -= OnOrganMatched;
            zone.OnMatched += OnOrganMatched;
        }
    }

    /// <summary>
    /// 当器官匹配时
    /// </summary>
    private void OnOrganMatched(DropZone zone, DragDropSystem organ)
    {
        _matchedCount++;
        CheckLevelCompletion();
    }

    /// <summary>
    /// 检查关卡是否完成
    /// </summary>
    private void CheckLevelCompletion()
    {
        if (_currentLevel != null && _matchedCount >= _currentLevel.organIds.Length)
        {
            LevelComplete();
        }
    }

    /// <summary>
    /// 关卡完成
    /// </summary>
    private void LevelComplete()
    {
        Debug.Log($"Level {_currentLevel.levelNumber} Complete!");
        GameManager.Instance.SetGameState(GameManager.GameState.LevelComplete);
        
        // 等待 2 秒后自动加载下一关
        Invoke(nameof(LoadNextLevel), 2f);
    }

    /// <summary>
    /// 加载下一关
    /// </summary>
    private void LoadNextLevel()
    {
        int nextLevel = _currentLevel.levelNumber + 1;
        if (nextLevel <= levels.Length)
        {
            LoadLevel(nextLevel);
            GameManager.Instance.LoadNextLevel();
        }
        else
        {
            Debug.Log("All levels completed!");
            GameManager.Instance.ReturnToMenu();
        }
    }

    public Level GetCurrentLevel() => _currentLevel;
    public int GetMatchedCount() => _matchedCount;
}
