using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 关卡选择器 - 显示可用的关卡和玩家进度
/// </summary>
public class LevelSelector : MonoBehaviour
{
    [SerializeField] private Transform levelButtonsContainer;
    [SerializeField] private Button levelButtonPrefab;
    [SerializeField] private int totalLevels = 5;

    private void Start()
    {
        CreateLevelButtons();
    }

    /// <summary>
    /// 创建关卡按钮
    /// </summary>
    private void CreateLevelButtons()
    {
        SaveManager saveManager = SaveManager.Instance;
        
        for (int i = 1; i <= totalLevels; i++)
        {
            Button button = Instantiate(levelButtonPrefab, levelButtonsContainer);
            int levelNumber = i;
            
            // 设置按钮文字
            TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = $"Level {i}";
                
                // 如果关卡已完成，添加完成标记
                if (saveManager.IsLevelCompleted(i))
                {
                    buttonText.text += " ✓";
                }
            }
            
            // 设置按钮交互性
            if (i > saveManager.GetPlayerData().currentLevel + 1)
            {
                button.interactable = false;
            }
            else
            {
                button.onClick.AddListener(() => SelectLevel(levelNumber));
            }
        }
    }

    /// <summary>
    /// 选择关卡
    /// </summary>
    private void SelectLevel(int levelNumber)
    {
        LevelManager.Instance.LoadLevel(levelNumber);
        GameManager.Instance.StartNewGame();
    }
}
