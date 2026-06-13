using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 菜单场景管理器 - ��理主菜单场景
/// </summary>
public class MenuSceneManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button creditsButton;
    
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;

    private void Start()
    {
        InitializeButtons();
        GameManager.Instance.SetGameState(GameManager.GameState.Menu);
    }

    /// <summary>
    /// 初始化按钮
    /// </summary>
    private void InitializeButtons()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartGame);
        
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettings);
        
        if (exitButton != null)
            exitButton.onClick.AddListener(OnExit);
        
        if (creditsButton != null)
            creditsButton.onClick.AddListener(OnCredits);
    }

    /// <summary>
    /// 开始游戏
    /// </summary>
    private void OnStartGame()
    {
        GameManager.Instance.StartNewGame();
    }

    /// <summary>
    /// 打开设置
    /// </summary>
    private void OnSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    /// <summary>
    /// 打开制作人员
    /// </summary>
    private void OnCredits()
    {
        if (creditsPanel != null)
            creditsPanel.SetActive(true);
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    private void OnExit()
    {
        SaveManager.Instance.SaveData();
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
