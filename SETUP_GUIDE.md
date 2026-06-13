# 项目设置指南

## 初始化 Unity 项目

### 1. 创建基础文件夹结构
在 `Assets` 目录下创建以下文件夹：

```
Assets/
├── Scripts/
│   ├── Core/
│   ├── UI/
│   ├── Managers/
│   ├── Utils/
│   └── Scenes/
├── Models/
│   ├── Organs/
│   └── Anatomical/
├── Prefabs/
├── Scenes/
├── Materials/
├── Textures/
├── Audio/
│   ├── Music/
│   └── SFX/
├── UI/
│   └── Images/
├── Resources/
└── Editor/
```

### 2. Canvas 和 UI 设置

#### 创建主 Canvas
1. 在场景中右键 → UI → Canvas
2. 设置 Canvas Scaler：
   - UI Scale Mode: Scale with Screen Size
   - Reference Resolution: 1920 x 1080
   - Match: 0.5

#### 创建必要的 UI 面板

**菜单面板 (MenuPanel)**
```
MenuPanel (Panel)
├── Title (TextMeshPro)
├── StartButton (Button)
├── SettingsButton (Button)
├── CreditsButton (Button)
└── ExitButton (Button)
```

**游戏界面 (GamePanel)**
```
GamePanel (Panel)
├── Header
│   ├── ScoreText (TextMeshPro)
│   ├── LevelText (TextMeshPro)
│   └── TimerText (TextMeshPro)
├── GameArea
│   ├── OrganContainer (Panel)
│   └── DropZonesContainer (Panel)
├── Footer
│   ├── PauseButton (Button)
│   └── MenuButton (Button)
└── InfoPanel (Panel)
    ├── OrganName (TextMeshPro)
    ├── OrganDescription (TextMeshPro)
    └── CloseButton (Button)
```

**暂停面板 (PausePanel)**
```
PausePanel (Panel)
├── Title (TextMeshPro)
├── ResumeButton (Button)
└── MainMenuButton (Button)
```

### 3. 游戏对象和组件配置

#### 添加 Managers 到场景
1. 创建空对象 "Managers"
2. 添加以下脚本作为组件：
   - GameManager
   - UIManager
   - LevelManager
   - AudioManager
   - EventManager
   - SaveManager
   - InputManager
   - AnalyticsManager

#### 器官预制件 (Prefab) 创建
1. 创建 UI Button 作为基础
2. 添加 Image 组件（显示器官图片）
3. 添加 Button 组件
4. 添加 DragDropSystem 脚本
5. 添加 OrganController 脚本
6. 在 Hierarchy 中右键 → Prefab → Save as Prefab
7. 保存到 `Assets/Prefabs/Organs/`

示例器官预制件配置：
```
OrganPrefab (Button)
├── Image (设置器官图片)
├── DragDropSystem (脚本)
├── OrganController (脚本)
│   └── organId: "lung_left" (设置器官ID)
└── CanvasGroup
```

#### 放置区域 (DropZone) 创建
1. 创建 UI Panel
2. 设置合适的大小和位置
3. 添加 Image 组件（显示放置区域）
4. 添加 DropZone 脚本
5. 配置目标器官 ID

```
DropZone (Panel)
├── Image (绿色半透明背景)
├── DropZone (脚本)
│   └── targetOrganId: "lung_left"
└── GraphicRaycaster (自动添加)
```

### 4. 音频配置

#### 创建 AudioSource
1. 创建空对象 "AudioManager"
2. 添加两个 AudioSource 组件：
   - 第一个：设为 Background Music
   - 第二个：设为 SFX

#### 分配音频文件
在 Inspector 中分配以下音频：
- matchSuccessClip: 匹配成功音效
- matchFailClip: 匹配失败音效
- levelCompleteClip: 关卡完成音效
- gameOverClip: 游戏结束音效

### 5. 场景设置

#### 菜单场景 (MenuScene.unity)
1. 创建 Canvas
2. 添加 MenuSceneManager 脚本
3. 配置菜单 UI
4. 添加背景

#### 游戏场景 (GameScene.unity)
1. 创建 Canvas
2. 添加 GameSceneManager 脚本
3. 配置游戏 UI
4. 创建器官和放置区域
5. 添加 Managers

### 6. 项目设置

#### Build Settings
1. 打开 File → Build Settings
2. 添加场景：
   - Scene 0: MenuScene
   - Scene 1: GameScene

#### Player Settings
1. 编辑 Project Settings → Player
2. 设置：
   - Company Name: Your Company
   - Product Name: Medical Education Game
   - Default Icon
   - Splash Image (可选)

### 7. 器官和关卡数据��置

#### OrganSystems.json
文件位置: `Assets/Resources/OrganSystems.json`

配置所有器官数据，包括：
- 器官 ID
- 中英文名称
- 描述
- 所属系统
- 积分

#### LevelConfigs.json
文件位置: `Assets/Resources/LevelConfigs.json`

配置关卡信息，包括：
- 关卡编号
- 系统名称
- 需要配对的器官列表
- 目标分数
- 时间限制
- 难度

### 8. 脚本验证检查表

- [ ] GameManager 能正确访问
- [ ] UIManager 连接到所有 UI 元素
- [ ] LevelManager 初始化
- [ ] AudioManager 分配所有音频
- [ ] EventManager 注册
- [ ] SaveManager 配置保存路径
- [ ] InputManager 处理输入
- [ ] 所有 Prefab 配置正确
- [ ] 场景在 Build Settings 中注册
- [ ] JSON 数据文件有效

## 快速启动

### 开发流程
1. 打开 MenuScene.unity
2. 按 Play
3. 点击 "Start Game"
4. 开始测试游戏逻辑

### 调试技巧
1. 使用 Debug.Log() 输出信息到 Console
2. 在 Console 窗口查看日志
3. 使用 Pause 按钮暂停游戏调试
4. 使用 Step 按钮逐帧推进

## 常见问题排查

### 按钮无响应
- 检查 Canvas 是否有 GraphicRaycaster
- 检查 EventSystem 是否存在于场景
- 确认按钮的 On Click 事件已配置

### 拖拽不工作
- 确认物体有 DragDropSystem 脚本
- 检查 RectTransform 设置
- 验证 CanvasGroup 组件存在

### 音频不播放
- 检查 AudioSource 是否启用
- 验证音频文件格式正确
- 检查音量设置是否为 0

### 数据不保存
- 确认 SaveManager 已初始化
- 检查 PlayerPrefs 权限
- 验证 JSON 格式正确

## 下一步

1. **制作 3D 模型或美术素材**
   - 导入器官 3D 模型
   - 创建 UI 美术资源
   - 设计游戏场景

2. **录制和添加音效**
   - 添加背景音乐
   - 录制/购买音效
   - 集成到游戏中

3. **测试和优化**
   - 进行性能测试
   - 修复 Bug
   - 优化用户体验

4. **构建和发布**
   - 构建 Windows/Mac 版本
   - 测试打包的版本
   - 发布到应用商店（如需）
