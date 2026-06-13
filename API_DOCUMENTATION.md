# API 文档

## GameManager

### 功能
全局游戏状态管理和生命周期控制。

### 主要方法

```csharp
// 获取单例实例
public static GameManager Instance { get; }

// 设置游戏状态
public void SetGameState(GameState newState)
// 参数: GameState.Menu, Playing, Paused, GameOver, LevelComplete

// 获取当前游戏状态
public GameState GetGameState()

// 开始新游戏
public void StartNewGame()

// 加载下一关
public void LoadNextLevel()

// 返回菜单
public void ReturnToMenu()

// 暂停/取消暂停
public void TogglePause()

// 增加分数
public void AddScore(int points)

// 获取总分
public int GetTotalScore()

// 获取当前关卡
public int GetCurrentLevel()

// 设置游戏速度
public void SetGameSpeed(float speed)
```

### 使用示例

```csharp
// 启动游戏
GameManager.Instance.StartNewGame();

// 检查游戏状态
if (GameManager.Instance.GetGameState() == GameManager.GameState.Playing)
{
    // 游戏运行中
}

// 添加分数
GameManager.Instance.AddScore(10);
```

---

## DragDropSystem

### 功能
处理 UI 元素的拖拽交互。

### 主要方法

```csharp
// 检查是否正在拖拽
public bool IsDragging { get; }

// 重置到原始位置
public void ResetPosition()

// 获取原始位置
public Vector3 GetOriginalPosition()
```

### 自动事件

```csharp
// 实现 IBeginDragHandler, IDragHandler, IEndDragHandler
public void OnBeginDrag(PointerEventData eventData)
public void OnDrag(PointerEventData eventData)
public void OnEndDrag(PointerEventData eventData)
```

### 使用示例

```csharp
// 检查拖拽状态
if (dragSystem.IsDragging)
{
    Debug.Log("Currently dragging");
}

// 重置位置
dragSystem.ResetPosition();
```

---

## DropZone

### 功能
定义器官的目标放置区域。

### 主要方法

```csharp
// 检查是否可以放置
public bool AcceptDrop(DragDropSystem organ)

// 重置区域
public void Reset()

// 检查是否已匹配
public bool IsMatched()

// 获取目标器官ID
public string GetTargetOrganId()

// 获取当前放置的器官
public DragDropSystem GetCurrentOrgan()
```

### 事件

```csharp
// 器官成功放置事件
public event OnMatchDelegate OnMatched;
public delegate void OnMatchDelegate(DropZone zone, DragDropSystem organ);
```

### 使用示例

```csharp
// 订阅放置事件
dropZone.OnMatched += (zone, organ) => 
{
    Debug.Log("Organ placed successfully!");
};

// 检查是否已匹配
if (dropZone.IsMatched())
{
    Debug.Log("This zone is filled");
}
```

---

## OrganController

### 功能
管理单个器官的属性和行为。

### 主要方法

```csharp
// 高亮显示
public void Highlight()

// 取消高亮
public void Unhighlight()

// 显示器官信息
public void ShowInfo()

// 获取器官数据
public OrganData GetOrganData()

// 获取器官ID
public string GetOrganId()
```

### 事件

```csharp
// 器官被选中事件
public event OnOrganSelectedDelegate OnOrganSelected;
public delegate void OnOrganSelectedDelegate(OrganController controller);
```

### 使用示例

```csharp
// 获取器官信息
OrganData data = organController.GetOrganData();
Debug.Log($"Organ: {data.OrganName}");

// 高亮显示
organController.Highlight();

// 订阅选中事件
organController.OnOrganSelected += (ctrl) => 
{
    Debug.Log($"Selected: {ctrl.GetOrganId()}");
};
```

---

## UIManager

### 功能
管理所有用户界面元素。

### 主要方法

```csharp
// 获取单例实例
public static UIManager Instance { get; }

// 更新UI显示
public void UpdateUI()

// 显示器官信息
public void ShowOrganInfo(string organName, string description)

// 隐藏器官信息
public void HideOrganInfo()

// 显示菜单
public void ShowMenu()

// 显示游戏界面
public void ShowGameUI()

// 显示关卡完成
public void ShowLevelComplete()
```

### 使用示例

```csharp
// 更新UI
UIManager.Instance.UpdateUI();

// 显示器官信息
UIManager.Instance.ShowOrganInfo("Heart", "Main organ of circulatory system");
```

---

## LevelManager

### 功能
管理关卡进度和系统组织。

### 主要方法

```csharp
// 获取单例实例
public static LevelManager Instance { get; }

// 加载关卡
public void LoadLevel(int levelNumber)

// 获取当前关卡
public Level GetCurrentLevel()

// 获取匹配计数
public int GetMatchedCount()
```

### Level 结构

```csharp
public class Level
{
    public int levelNumber;        // 关卡编号
    public string systemName;      // 系统名称
    public string[] organIds;      // 器官ID列表
    public int targetScore;        // 目标分数
    public float timeLimit;        // 时间限制
}
```

### 使用示例

```csharp
// 加载第1关
LevelManager.Instance.LoadLevel(1);

// 获取当前关卡信息
LevelManager.Level level = LevelManager.Instance.GetCurrentLevel();
Debug.Log($"Current Level: {level.levelNumber}");
```

---

## AudioManager

### 功能
处理游戏音效和背景音乐。

### 主要方法

```csharp
// 获取单例实例
public static AudioManager Instance { get; }

// 播放匹配成功音效
public void PlayMatchSuccess()

// 播放匹配失败音效
public void PlayMatchFail()

// 播放关卡完成音效
public void PlayLevelComplete()

// 播放游戏结束音效
public void PlayGameOver()

// 播放背景音乐
public void PlayBackgroundMusic(AudioClip clip, bool loop = true)

// 停止背景音乐
public void StopBackgroundMusic()

// 设置主音量
public void SetMasterVolume(float volume)

// 设置音乐音量
public void SetMusicVolume(float volume)

// 设置音效音量
public void SetSFXVolume(float volume)
```

### 使用示例

```csharp
// 播放成功音效
AudioManager.Instance.PlayMatchSuccess();

// 设置音量
AudioManager.Instance.SetMasterVolume(0.8f);
```

---

## EventManager

### 功能
统一管理游戏事件系统。

### 预定义事件

```csharp
public const string LEVEL_STARTED = "LevelStarted";
public const string LEVEL_COMPLETED = "LevelCompleted";
public const string ORGAN_MATCHED = "OrganMatched";
public const string ORGAN_SELECTED = "OrganSelected";
public const string SCORE_CHANGED = "ScoreChanged";
public const string GAME_PAUSED = "GamePaused";
public const string GAME_RESUMED = "GameResumed";
```

### 主要方法

```csharp
// 注册无参数事件
public void RegisterVoidEvent(string eventName, VoidDelegate callback)

// 触发无参数事件
public void TriggerVoidEvent(string eventName)

// 注册器官事件
public void RegisterOrganEvent(string eventName, OrganDelegate callback)

// 触发器官事件
public void TriggerOrganEvent(string eventName, OrganData organData)

// 注册整数事件
public void RegisterIntEvent(string eventName, IntDelegate callback)

// 触发整数事件
public void TriggerIntEvent(string eventName, int value)

// 注销事件
public void UnregisterVoidEvent(string eventName, VoidDelegate callback)
public void UnregisterOrganEvent(string eventName, OrganDelegate callback)
public void UnregisterIntEvent(string eventName, IntDelegate callback)
```

### 使用示例

```csharp
// 注册事件
EventManager.Instance.RegisterVoidEvent(
    EventManager.LEVEL_COMPLETED,
    () => Debug.Log("Level Completed!")
);

// 注册整数事件
EventManager.Instance.RegisterIntEvent(
    EventManager.SCORE_CHANGED,
    (score) => Debug.Log($"Score: {score}")
);

// 触发事件
EventManager.Instance.TriggerIntEvent(EventManager.SCORE_CHANGED, 100);
```

---

## SaveManager

### 功能
管理游戏数据的保存和加载。

### 主要方法

```csharp
// 获取单例实例
public static SaveManager Instance { get; }

// 加载游戏数据
public void LoadData()

// 保存游戏数据
public void SaveData()

// 保存关卡分数
public void SaveLevelScore(int level, int score)

// 获取关卡分数
public int GetLevelScore(int level)

// 检查关卡是否完成
public bool IsLevelCompleted(int level)

// 重置所有数据
public void ResetData()

// 获取玩家数据
public PlayerData GetPlayerData()
```

### PlayerData 结构

```csharp
public class PlayerData
{
    public int totalScore;           // 总分
    public int currentLevel;         // 当前关卡
    public int[] levelScores;        // 各关卡分数
    public bool[] levelCompleted;    // 各关卡完成状态
    public int totalPlayTime;        // 总游戏时间
}
```

### 使用示例

```csharp
// 保存分数
SaveManager.Instance.SaveLevelScore(1, 100);

// 检查是否完成
if (SaveManager.Instance.IsLevelCompleted(1))
{
    Debug.Log("Level 1 is completed!");
}

// 获取玩家数据
PlayerData data = SaveManager.Instance.GetPlayerData();
```

---

## InputManager

### 功能
统一处理玩家输入。

### 主要方法

```csharp
// 获取单例实例
public static InputManager Instance { get; }

// 检查是否点击了某个对象
public bool IsClickingObject(GameObject targetObject)

// 获取鼠标世界坐标
public Vector3 GetMouseWorldPosition()
```

### 事件

```csharp
// 暂停输入事件
public event InputDelegate OnPauseInput;

// 菜单输入事件
public event InputDelegate OnMenuInput;

public delegate void InputDelegate();
```

### 使用示例

```csharp
// 订阅暂停事件
InputManager.Instance.OnPauseInput += () => 
{
    GameManager.Instance.TogglePause();
};

// 检查点击
if (InputManager.Instance.IsClickingObject(myGameObject))
{
    Debug.Log("Clicked!");
}
```

---

## OrganData 数据结构

```csharp
public class OrganData
{
    public string OrganId { get; }              // 器官ID
    public string OrganName { get; }            // 中文名称
    public string OrganNameEnglish { get; }     // 英文名称
    public string Description { get; }          // 描述
    public string System { get; }               // 所属系统
    public Vector3 CorrectPosition { get; }     // 正确位置
    public Quaternion CorrectRotation { get; }  // 正确旋转
    public int Points { get; }                  // 积分
}
```

---

## 最佳实践

1. **使用单例模式**
   ```csharp
   // 不要直接创建管理器，使用 Instance
   GameManager.Instance.SetGameState(GameManager.GameState.Playing);
   ```

2. **事件驱动编程**
   ```csharp
   // 使用事件而不是轮询
   EventManager.Instance.RegisterIntEvent(EventManager.SCORE_CHANGED, OnScoreChanged);
   ```

3. **错误检查**
   ```csharp
   // 总是检查返回值
   OrganData data = organController.GetOrganData();
   if (data != null)
   {
       // 安全使用
   }
   ```

4. **资源清理**
   ```csharp
   // 在 OnDestroy 中注销事件
   private void OnDestroy()
   {
       EventManager.Instance.UnregisterVoidEvent(eventName, callback);
   }
   ```
