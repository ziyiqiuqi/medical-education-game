using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 放置区域 - 器官的目标位置
/// </summary>
public class DropZone : MonoBehaviour
{
    [SerializeField] private string targetOrganId;
    [SerializeField] private float acceptanceThreshold = 0.5f;
    
    private Image _zoneImage;
    private bool _isMatched = false;
    private DragDropSystem _currentOrgan;
    
    // 事件回调
    public delegate void OnMatchDelegate(DropZone zone, DragDropSystem organ);
    public event OnMatchDelegate OnMatched;

    private void Start()
    {
        _zoneImage = GetComponent<Image>();
        if (_zoneImage == null)
        {
            _zoneImage = gameObject.AddComponent<Image>();
            _zoneImage.color = new Color(0, 1, 0, 0.3f); // 半透明绿色
        }
    }

    /// <summary>
    /// 检查是否可以接受该器官
    /// </summary>
    public bool AcceptDrop(DragDropSystem organ)
    {
        if (_isMatched)
            return false;

        // 获取器官的 ID 并验证
        OrganController organController = organ.GetComponent<OrganController>();
        if (organController != null && organController.GetOrganData().OrganId == targetOrganId)
        {
            PlaceOrgan(organ);
            return true;
        }

        return false;
    }

    /// <summary>
    /// 放置器官到该区域
    /// </summary>
    private void PlaceOrgan(DragDropSystem organ)
    {
        _currentOrgan = organ;
        _isMatched = true;
        
        // 移动器官到该位置
        organ.transform.SetParent(transform);
        organ.transform.localPosition = Vector3.zero;
        
        // 改变视觉效果表示匹配成功
        _zoneImage.color = new Color(0, 1, 0, 0.6f); // 更深的绿色
        
        // 禁用拖拽功能
        organ.GetComponent<DragDropSystem>().enabled = false;
        
        // 获取积分
        OrganController organController = organ.GetComponent<OrganController>();
        if (organController != null)
        {
            GameManager.Instance.AddScore(organController.GetOrganData().Points);
        }
        
        // 触发事件
        OnMatched?.Invoke(this, organ);
    }

    /// <summary>
    /// 重置该区域
    /// </summary>
    public void Reset()
    {
        if (_currentOrgan != null)
        {
            _currentOrgan.GetComponent<DragDropSystem>().enabled = true;
        }
        
        _isMatched = false;
        _currentOrgan = null;
        _zoneImage.color = new Color(0, 1, 0, 0.3f);
    }

    public bool IsMatched() => _isMatched;
    public string GetTargetOrganId() => targetOrganId;
    public DragDropSystem GetCurrentOrgan() => _currentOrgan;
}
