using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 事件管理器 - 统一管理游戏中的所有事件
/// </summary>
public class EventManager : MonoBehaviour
{
    private static EventManager _instance;
    
    public static EventManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EventManager>();
                if (_instance == null)
                {
                    GameObject eventManagerObject = new GameObject("EventManager");
                    _instance = eventManagerObject.AddComponent<EventManager>();
                }
            }
            return _instance;
        }
    }

    // 事件委托定义
    public delegate void VoidDelegate();
    public delegate void OrganDelegate(OrganData organData);
    public delegate void IntDelegate(int value);

    // 事件字典
    private Dictionary<string, VoidDelegate> _voidEvents = new Dictionary<string, VoidDelegate>();
    private Dictionary<string, OrganDelegate> _organEvents = new Dictionary<string, OrganDelegate>();
    private Dictionary<string, IntDelegate> _intEvents = new Dictionary<string, IntDelegate>();

    // 预定义的事件
    public const string LEVEL_STARTED = "LevelStarted";
    public const string LEVEL_COMPLETED = "LevelCompleted";
    public const string ORGAN_MATCHED = "OrganMatched";
    public const string ORGAN_SELECTED = "OrganSelected";
    public const string SCORE_CHANGED = "ScoreChanged";
    public const string GAME_PAUSED = "GamePaused";
    public const string GAME_RESUMED = "GameResumed";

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

    /// <summary>
    /// 注册无参数事件
    /// </summary>
    public void RegisterVoidEvent(string eventName, VoidDelegate callback)
    {
        if (!_voidEvents.ContainsKey(eventName))
            _voidEvents[eventName] = null;
        
        _voidEvents[eventName] += callback;
    }

    /// <summary>
    /// 触发无参数事件
    /// </summary>
    public void TriggerVoidEvent(string eventName)
    {
        if (_voidEvents.ContainsKey(eventName) && _voidEvents[eventName] != null)
        {
            _voidEvents[eventName].Invoke();
        }
    }

    /// <summary>
    /// 注册器官事件
    /// </summary>
    public void RegisterOrganEvent(string eventName, OrganDelegate callback)
    {
        if (!_organEvents.ContainsKey(eventName))
            _organEvents[eventName] = null;
        
        _organEvents[eventName] += callback;
    }

    /// <summary>
    /// 触发器官事件
    /// </summary>
    public void TriggerOrganEvent(string eventName, OrganData organData)
    {
        if (_organEvents.ContainsKey(eventName) && _organEvents[eventName] != null)
        {
            _organEvents[eventName].Invoke(organData);
        }
    }

    /// <summary>
    /// 注册整数事件
    /// </summary>
    public void RegisterIntEvent(string eventName, IntDelegate callback)
    {
        if (!_intEvents.ContainsKey(eventName))
            _intEvents[eventName] = null;
        
        _intEvents[eventName] += callback;
    }

    /// <summary>
    /// 触发整数事件
    /// </summary>
    public void TriggerIntEvent(string eventName, int value)
    {
        if (_intEvents.ContainsKey(eventName) && _intEvents[eventName] != null)
        {
            _intEvents[eventName].Invoke(value);
        }
    }

    /// <summary>
    /// 注销无参数事件
    /// </summary>
    public void UnregisterVoidEvent(string eventName, VoidDelegate callback)
    {
        if (_voidEvents.ContainsKey(eventName))
            _voidEvents[eventName] -= callback;
    }

    /// <summary>
    /// 注销器官事件
    /// </summary>
    public void UnregisterOrganEvent(string eventName, OrganDelegate callback)
    {
        if (_organEvents.ContainsKey(eventName))
            _organEvents[eventName] -= callback;
    }

    /// <summary>
    /// 注销整数事件
    /// </summary>
    public void UnregisterIntEvent(string eventName, IntDelegate callback)
    {
        if (_intEvents.ContainsKey(eventName))
            _intEvents[eventName] -= callback;
    }
}
