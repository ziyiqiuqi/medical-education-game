using UnityEngine;

/// <summary>
/// 数据分析管理器 - 追踪用户的学习和游戏数据
/// </summary>
public class AnalyticsManager : MonoBehaviour
{
    private static AnalyticsManager _instance;
    
    public static AnalyticsManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AnalyticsManager>();
                if (_instance == null)
                {
                    GameObject analyticsManagerObject = new GameObject("AnalyticsManager");
                    _instance = analyticsManagerObject.AddComponent<AnalyticsManager>();
                }
            }
            return _instance;
        }
    }

    [System.Serializable]
    public class SessionData
    {
        public int levelNumber;
        public float sessionDuration;
        public int organsTested;
        public int correctMatches;
        public int totalMatches;
        public float accuracy;
    }

    private float _sessionStartTime;
    private SessionData _currentSession;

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
    /// 开始追踪会话
    /// </summary>
    public void StartSession(int levelNumber)
    {
        _sessionStartTime = Time.time;
        _currentSession = new SessionData
        {
            levelNumber = levelNumber,
            correctMatches = 0,
            totalMatches = 0
        };
    }

    /// <summary>
    /// 结束会话
    /// </summary>
    public void EndSession()
    {
        if (_currentSession != null)
        {
            _currentSession.sessionDuration = Time.time - _sessionStartTime;
            _currentSession.accuracy = _currentSession.totalMatches > 0 
                ? (_currentSession.correctMatches / (float)_currentSession.totalMatches) * 100f 
                : 0f;
            
            LogSessionData();
        }
    }

    /// <summary>
    /// 记录匹配
    /// </summary>
    public void LogMatch(bool correct)
    {
        if (_currentSession != null)
        {
            _currentSession.totalMatches++;
            if (correct)
                _currentSession.correctMatches++;
        }
    }

    /// <summary>
    /// 记录器官
    /// </summary>
    public void LogOrganTested()
    {
        if (_currentSession != null)
            _currentSession.organsTested++;
    }

    /// <summary>
    /// 输出会话数据
    /// </summary>
    private void LogSessionData()
    {
        Debug.Log($"=== Session Summary ===");
        Debug.Log($"Level: {_currentSession.levelNumber}");
        Debug.Log($"Duration: {_currentSession.sessionDuration:F2}s");
        Debug.Log($"Accuracy: {_currentSession.accuracy:F1}%");
        Debug.Log($"Correct Matches: {_currentSession.correctMatches}/{_currentSession.totalMatches}");
    }
}
