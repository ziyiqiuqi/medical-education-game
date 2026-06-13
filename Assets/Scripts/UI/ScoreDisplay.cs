using UnityEngine;
using TMPro;

/// <summary>
/// 分数显示 - 实时显示玩家分数
/// </summary>
public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    
    private int _currentScore = 0;
    private int _highScore = 0;

    private void Start()
    {
        LoadHighScore();
        UpdateDisplay();
        
        // 订阅分数改变事件
        EventManager.Instance.RegisterIntEvent(EventManager.SCORE_CHANGED, OnScoreChanged);
    }

    private void OnDestroy()
    {
        EventManager.Instance.UnregisterIntEvent(EventManager.SCORE_CHANGED, OnScoreChanged);
    }

    /// <summary>
    /// 当分数改变时
    /// </summary>
    private void OnScoreChanged(int newScore)
    {
        _currentScore = newScore;
        
        // 检查是否超过最高分
        if (_currentScore > _highScore)
        {
            _highScore = _currentScore;
            PlayerPrefs.SetInt("HighScore", _highScore);
        }
        
        UpdateDisplay();
    }

    /// <summary>
    /// 更新显示
    /// </summary>
    private void UpdateDisplay()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {_currentScore}";
        
        if (highScoreText != null)
            highScoreText.text = $"High Score: {_highScore}";
    }

    /// <summary>
    /// 加载最高分
    /// </summary>
    private void LoadHighScore()
    {
        _highScore = PlayerPrefs.GetInt("HighScore", 0);
    }
}
