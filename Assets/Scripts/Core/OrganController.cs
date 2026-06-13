using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 器官控制器 - 管理单个器官的行为
/// </summary>
public class OrganController : MonoBehaviour
{
    [SerializeField] private string organId;
    private OrganData _organData;
    
    private Button _button;
    private Image _image;
    private DragDropSystem _dragDropSystem;
    
    // 事件回调
    public delegate void OnOrganSelectedDelegate(OrganController controller);
    public event OnOrganSelectedDelegate OnOrganSelected;

    private void Start()
    {
        // 初始化组件
        _button = GetComponent<Button>();
        _image = GetComponent<Image>();
        _dragDropSystem = GetComponent<DragDropSystem>();
        
        if (_button != null)
        {
            _button.onClick.AddListener(OnOrganClicked);
        }
        
        // 加载器官数据
        LoadOrganData();
    }

    /// <summary>
    /// 从数据库加载器官数据
    /// </summary>
    private void LoadOrganData()
    {
        // 在实际项目中，应该从 ScriptableObject 数据库加载
        // 这里是示例
        _organData = new OrganData(
            organId,
            "Sample Organ",
            "Sample Organ EN",
            "This is a sample organ description",
            "Respiratory System",
            Vector3.zero,
            Quaternion.identity,
            10
        );
    }

    /// <summary>
    /// 当器官被点击时
    /// </summary>
    private void OnOrganClicked()
    {
        OnOrganSelected?.Invoke(this);
    }

    /// <summary>
    /// 高亮显示该器官
    /// </summary>
    public void Highlight()
    {
        if (_image != null)
        {
            _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, 1f);
        }
    }

    /// <summary>
    /// 取消高亮显示
    /// </summary>
    public void Unhighlight()
    {
        if (_image != null)
        {
            _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, 0.8f);
        }
    }

    /// <summary>
    /// 显示器官信息
    /// </summary>
    public void ShowInfo()
    {
        if (_organData != null)
        {
            Debug.Log($"Organ: {_organData.OrganName}\n" +
                      $"English: {_organData.OrganNameEnglish}\n" +
                      $"System: {_organData.System}\n" +
                      $"Description: {_organData.Description}");
        }
    }

    public OrganData GetOrganData() => _organData;
    public string GetOrganId() => organId;
}
