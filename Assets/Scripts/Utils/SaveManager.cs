using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 保存管理器 - 管理游戏数据的保存和加载
/// </summary>
public class SaveManager : MonoBehaviour
{
    private static SaveManager _instance;
    
    public static SaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<SaveManager>();
                if (_instance == null)
                {
                    GameObject saveManagerObject = new GameObject("SaveManager");
                    _instance = saveManagerObject.AddComponent<SaveManager>();
                }
            }
            return _instance;
        }
    }

    [System.Serializable]
    public class PlayerData
    {
        public int totalScore;
        public int currentLevel;
        public int[] levelScores;
        public bool[] levelCompleted;
        public int totalPlayTime;
    }

    private const string SAVE_KEY = "MedicalGameSave";
    private PlayerData _playerData;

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
        LoadData();
    }

    /// <summary>
    /// 加载游戏数据
    /// </summary>
    public void LoadData()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);
            _playerData = JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            _playerData = new PlayerData
            {
                totalScore = 0,
                currentLevel = 1,
                levelScores = new int[10],
                levelCompleted = new bool[10],
                totalPlayTime = 0
            };
        }
    }

    /// <summary>
    /// 保存游戏数据
    /// </summary>
    public void SaveData()
    {
        _playerData.totalScore = GameManager.Instance.GetTotalScore();
        _playerData.currentLevel = GameManager.Instance.GetCurrentLevel();
        
        string json = JsonUtility.ToJson(_playerData);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
        
        Debug.Log("Game data saved!");
    }

    /// <summary>
    /// 保存关卡分数
    /// </summary>
    public void SaveLevelScore(int level, int score)
    {
        if (level > 0 && level <= _playerData.levelScores.Length)
        {
            _playerData.levelScores[level - 1] = score;
            _playerData.levelCompleted[level - 1] = true;
        }
        SaveData();
    }

    /// <summary>
    /// 获取关卡分数
    /// </summary>
    public int GetLevelScore(int level)
    {
        if (level > 0 && level <= _playerData.levelScores.Length)
            return _playerData.levelScores[level - 1];
        return 0;
    }

    /// <summary>
    /// 检查关卡是否完成
    /// </summary>
    public bool IsLevelCompleted(int level)
    {
        if (level > 0 && level <= _playerData.levelCompleted.Length)
            return _playerData.levelCompleted[level - 1];
        return false;
    }

    /// <summary>
    /// 重置所有数据
    /// </summary>
    public void ResetData()
    {
        _playerData = new PlayerData
        {
            totalScore = 0,
            currentLevel = 1,
            levelScores = new int[10],
            levelCompleted = new bool[10],
            totalPlayTime = 0
        };
        PlayerPrefs.DeleteKey(SAVE_KEY);
        Debug.Log("Game data reset!");
    }

    public PlayerData GetPlayerData() => _playerData;
}
