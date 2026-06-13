using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// 信息面板 - 显示器官详细信息
/// </summary>
public class InfoPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI organNameText;
    [SerializeField] private TextMeshProUGUI organEnglishNameText;
    [SerializeField] private TextMeshProUGUI systemText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button closeButton;
    
    private CanvasGroup _canvasGroup;

    private void Start()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }

        Hide();
    }

    /// <summary>
    /// 显示器官信息
    /// </summary>
    public void ShowOrganInfo(OrganData organData)
    {
        if (organData == null)
            return;

        if (organNameText != null)
            organNameText.text = organData.OrganName;
        
        if (organEnglishNameText != null)
            organEnglishNameText.text = organData.OrganNameEnglish;
        
        if (systemText != null)
            systemText.text = $"System: {organData.System}";
        
        if (descriptionText != null)
            descriptionText.text = organData.Description;

        Show();
    }

    /// <summary>
    /// 显示面板
    /// </summary>
    private void Show()
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    private void Hide()
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
        }
    }
}
