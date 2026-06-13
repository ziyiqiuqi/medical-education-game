using UnityEngine;

/// <summary>
/// 输入管理器 - 统一处理玩家输入
/// </summary>
public class InputManager : MonoBehaviour
{
    private static InputManager _instance;
    
    public static InputManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<InputManager>();
                if (_instance == null)
                {
                    GameObject inputManagerObject = new GameObject("InputManager");
                    _instance = inputManagerObject.AddComponent<InputManager>();
                }
            }
            return _instance;
        }
    }

    // 输入事件
    public delegate void InputDelegate();
    public event InputDelegate OnPauseInput;
    public event InputDelegate OnMenuInput;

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

    private void Update()
    {
        HandleInput();
    }

    /// <summary>
    /// 处理输入
    /// </summary>
    private void HandleInput()
    {
        // 暂停键
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnPauseInput?.Invoke();
        }
        
        // 菜单键（如需要）
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            OnMenuInput?.Invoke();
        }
    }

    /// <summary>
    /// 检查是否点击了某个对象
    /// </summary>
    public bool IsClickingObject(GameObject targetObject)
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit))
            {
                return hit.collider.gameObject == targetObject;
            }
        }
        return false;
    }

    /// <summary>
    /// 获取鼠标世界位置
    /// </summary>
    public Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.forward, 0);
        plane.Raycast(ray, out float distance);
        return ray.origin + ray.direction * distance;
    }
}
