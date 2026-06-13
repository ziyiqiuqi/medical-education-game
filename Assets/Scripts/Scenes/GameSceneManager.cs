using UnityEngine;

/// <summary>
/// 游戏场景管理器 - 管理游戏场景的初始化和运行
/// </summary>
public class GameSceneManager : MonoBehaviour
{
    [SerializeField] private int levelNumber = 1;
    
    private LevelManager _levelManager;
    private GameManager _gameManager;
    private UIManager _uiManager;

    private void Start()
    {
        InitializeScene();
    }

    /// <summary>
    /// 初始化场景
    /// </summary>
    private void InitializeScene()
    {
        _gameManager = GameManager.Instance;
        _levelManager = LevelManager.Instance;
        _uiManager = UIManager.Instance;

        // 加载关卡
        _levelManager.LoadLevel(levelNumber);
        
        // 设置游戏状态
        _gameManager.SetGameState(GameManager.GameState.Playing);
        _uiManager.ShowGameUI();
        
        Debug.Log($"Game Scene Initialized - Level {levelNumber}");
    }

    /// <summary>
    /// 返回菜单
    /// </summary>
    public void ReturnToMenu()
    {
        SaveManager.Instance.SaveData();
        _gameManager.ReturnToMenu();
    }
}
