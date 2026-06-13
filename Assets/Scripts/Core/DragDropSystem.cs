using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 拖拽系统 - 处理器官的拖拽交互
/// </summary>
public class DragDropSystem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Transform _originalParent;
    private Vector3 _originalPosition;
    private CanvasGroup _canvasGroup;
    
    private bool _isDragging = false;
    private Vector3 _dragOffset;

    public bool IsDragging => _isDragging;

    private void Start()
    {
        // 确保有 CanvasGroup 组件用于透明度控制
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GameManager.Instance.GetGameState() != GameManager.GameState.Playing)
            return;

        _isDragging = true;
        _originalParent = transform.parent;
        _originalPosition = transform.position;
        
        // 降低透明度表示正在拖拽
        _canvasGroup.alpha = 0.7f;
        
        // 将其移到最上层
        transform.SetAsLastSibling();
        
        // 计算拖拽偏移
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform.parent,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPointerPosition
        );
        
        _dragOffset = transform.position - (Vector3)localPointerPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform.parent,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPointerPosition
        );
        
        transform.position = (Vector3)localPointerPosition + _dragOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;
        _canvasGroup.alpha = 1f;
        
        // 检查是否与目标区域碰撞
        RaycastResult[] results = new RaycastResult[10];
        GraphicRaycaster raycaster = FindObjectOfType<GraphicRaycaster>();
        
        if (raycaster != null)
        {
            EventSystem.current.RaycastAll(eventData, results);
            
            foreach (RaycastResult result in results)
            {
                DropZone dropZone = result.gameObject.GetComponent<DropZone>();
                if (dropZone != null && dropZone.AcceptDrop(this))
                {
                    return; // 成功放置
                }
            }
        }
        
        // 未成功放置，返回原位置
        ResetPosition();
    }

    public void ResetPosition()
    {
        transform.position = _originalPosition;
        transform.SetParent(_originalParent);
    }

    public Vector3 GetOriginalPosition() => _originalPosition;
}
