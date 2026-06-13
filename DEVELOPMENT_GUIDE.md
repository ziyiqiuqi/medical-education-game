# 医学三维建模教育游戏 - 开发指南

## 项目概述
本项目是一款基于 Unity 的医学教育游戏，旨在通过交互式的器官拖拽配对，帮助学生学习人体解剖学。

## 核心系统架构

### 1. 游戏管理系统 (GameManager)
- **职责**: 管理游戏全局状态、生命周期
- **主要方法**:
  - `SetGameState()`: 设置游戏状态(菜单、游戏中、暂停、完成)
  - `StartNewGame()`: 开始新游戏
  - `LoadNextLevel()`: 加载下一关
  - `AddScore()`: 增加分数

### 2. 拖拽系统 (DragDropSystem)
- **职责**: 处理器官的拖拽交互
- **功能**:
  - 监听拖拽事件 (BeginDrag, Drag, EndDrag)
  - 实时更新拖拽对象位置
  - 检查碰撞和放置有效性
  - 返回原位置或确认放置

### 3. 放置区域系统 (DropZone)
- **职责**: 定义器官的目标放置位置
- **功能**:
  - 验证拖拽的器官是否匹配
  - 触发匹配事件
  - 更新视觉反馈

### 4. 器官控制系统 (OrganController)
- **职责**: 管理单个器官的行为和属性
- **功能**:
  - 加载器官数据
  - 处理高亮显示
  - 显示器官信息

### 5. 关卡管理系统 (LevelManager)
- **职责**: 管理关卡进度和系统组织
- **功能**:
  - 加载特定关卡
  - 检查关卡完成条件
  - 自动进入下一关

### 6. UI 管理系统 (UIManager)
- **职责**: 管理用户界面显示
- **功能**:
  - 更新得分、计时器、关卡信息
  - 管理菜单和游戏界面切换
  - 处理按钮事件

### 7. 音频管理系统 (AudioManager)
- **职责**: 处理游戏音效和背景音乐
- **功能**:
  - 播放匹配成功/失败音效
  - 播放背景音乐
  - 调整音量

## 数据结构

### OrganData (器官数据)
```csharp
- OrganId: 器官唯一标识符
- OrganName: 中文名称
- OrganNameEnglish: 英文名称
- Description: 器官描述
- System: 所属系统
- CorrectPosition: 正确位置
- CorrectRotation: 正确旋转
- Points: 配对成功获得的分数
```

### Level (关卡)
```csharp
- levelNumber: 关卡编号
- systemName: 系统名称
- organIds: 需要配对的器官ID列表
- targetScore: 目标分数
- timeLimit: 时间限制
```

## 工作流程

### 游戏流程
1. 启动游戏 → 显示菜单
2. 玩家点击开始 → 加载关卡
3. LevelManager 初始化该关卡的所有 DropZone
4. 用户拖拽器官 → DragDropSystem 处理拖拽
5. 器官放入 DropZone → 检查是否匹配
6. 匹配成功 → 触发 OnMatched 事件
7. 所有器官配对完成 → 关卡完成
8. 自动加载下一关或返回菜单

### 数据流
```
OrganData (配置) 
    ↓
OrganController (器官实体)
    ↓
DragDropSystem (交互处理)
    ↓
DropZone (放置验证)
    ↓
GameManager (状态更新)
    ↓
UIManager (界面反馈)
```

## 开发任务清单

### 阶段 1: 基础框架 ✓
- [x] 游戏管理器
- [x] 拖拽系统
- [x] 器官控制系统
- [x] UI 管理器
- [x] 关卡管理器
- [x] 音频管理器

### 阶段 2: 数据与配置
- [ ] 创建 ScriptableObject 数据库
- [ ] 配置各系统的器官数据
- [ ] 创建关卡配置文件
- [ ] 建立器官数据管理工具

### 阶段 3: 美术与场景
- [ ] 导入 3D 器官模型
- [ ] 设计游戏场景
- [ ] 创建 UI 界面
- [ ] 配置材质和纹理

### 阶段 4: 功能扩展
- [ ] 实现鼠标指针反馈
- [ ] 添加音效系统集成
- [ ] 实现成就系统
- [ ] 添加玩家数据保存

### 阶段 5: 测试与优化
- [ ] 单元测试
- [ ] 集成测试
- [ ] 性能优化
- [ ] Bug 修复

## 编码规范

### 命名规范
- 类名: PascalCase (例: `GameManager`)
- 方法名: PascalCase (例: `LoadNextLevel`)
- 私有字段: _camelCase (例: `_currentLevel`)
- 常量: UPPER_CASE (例: `MAX_ORGANS`)
- 参数: camelCase (例: `organId`)

### 代码风格
- 使用 XML 文档注释
- 每个类都需要类级注释
- 复杂逻辑添加行注释
- 保持代码的可读性和简洁性

## 集成点

### 游戏初始化流程
1. 启动场景加载所有管理器
2. GameManager 初始化
3. UIManager 加载 UI 元素
4. 显示主菜单

### 器官匹配流程
1. 用户开始拖拽 → `DragDropSystem.OnBeginDrag()`
2. 用户拖动鼠标 → `DragDropSystem.OnDrag()`
3. 用户释放鼠标 → `DragDropSystem.OnEndDrag()`
4. 检测碰撞区域 → `DropZone.AcceptDrop()`
5. 验证器官 ID → 匹配成功
6. 触发 `OnMatched` 事件 → `LevelManager` 检查完成

## 扩展建议

### 新功能实现步骤
1. 在 `Core` 文件夹中创建新的系统脚本
2. 定义接口和委托
3. 实现核心逻辑
4. 与 GameManager 集成
5. 在 UIManager 中添加 UI 反馈
6. 编写测试用例

### 器官系统扩展
需要添加新的人体系统时:
1. 在 OrganDatabase 中添加器官数据
2. 创建系统对应的 Scene
3. 在 LevelManager 中配置新关卡
4. 导入或创建对应的 3D 模型

## 常见问题

### Q: 如何添加新的器官?
A: 
1. 创建 OrganData 对象
2. 将其添加到 OrganDatabase
3. 创建对应的 3D 模型或 UI 元素
4. 创建 DropZone 放置区域
5. 配置 LevelManager 中的关卡

### Q: 如何自定义拖拽行为?
A: 修改 `DragDropSystem` 中的 `OnDrag()` 方法，可以添加:
- 物理约束
- 自定义动画
- 声音反馈
- 视觉效果

### Q: 如何添加计时系统?
A: 在 `LevelManager` 中添加:
1. 时间计数器
2. 检查超时逻辑
3. 显示剩余时间到 UIManager

## 资源文件管理

### 文件夹结构
```
Assets/
├── Scripts/          # 所有 C# 脚本
├── Models/           # 3D 模型
├── Prefabs/          # 预制件
├── Scenes/           # 场景文件
├── Materials/        # 材质
├── Textures/         # 贴图
├── Audio/            # 音效和音乐
├── UI/               # UI 图片资源
└── Resources/        # 运行时加载资源
```

### 命名规范
- 脚本文件: `SystemName.cs`
- 场景文件: `SceneName.unity`
- 预制件: `PrefabName.prefab`
- 模型文件: `ModelName.fbx` 或 `.obj`
- 音效: `SoundName.wav` 或 `.mp3`

## 调试技巧

### 常用调试命令
```csharp
// 检查游戏状态
Debug.Log($"Current State: {GameManager.Instance.GetGameState()}");

// 检查得分
Debug.Log($"Score: {GameManager.Instance.GetTotalScore()}");

// 检查器官数据
Debug.Log($"Organ: {organ.GetOrganData().OrganName}");
```

### 控制台监视
- 定期打印器官匹配状态
- 记录拖拽事件
- 监控关卡完成进度

## 下一步

1. **创建 ScriptableObject 数据库**
   - 实现 OrganDatabase editor 脚本
   - 创建器官数据配置工具

2. **导入 3D 模型**
   - 收集/制作解剖学 3D 模型
   - 优化模型性能

3. **设计美术素材**
   - 创建 UI 设计
   - 配置场景环境

4. **集成完整系统**
   - 场景搭建
   - 系统测试
