# 🚀 项目运行指南 - 医学三维建模教育游戏

## 📋 前置要求

### 系统要求
- **操作系统**: Windows 10+ / macOS 10.13+ / Linux
- **硬件**: 
  - CPU: Intel i5 或 AMD Ryzen 5 及以上
  - 内存: 8GB 以上
  - 磁盘空间: 10GB 以上
  - GPU: 支持 DirectX 11 或更高版本

### 软件要求
- **Unity 版本**: 2022.3 LTS 或更高
- **Git**: 最新版本
- **Visual Studio** 或 **Visual Studio Code** (可选但推荐)

---

## 🔧 第一步：环境配置

### 1.1 安装 Unity Hub

1. **下载 Unity Hub**
   - 访问 https://unity.com/download
   - 点击 "Unity Hub" 下载
   - 按照提示安装

2. **在 Unity Hub 中安装 Unity 编辑器**
   - 打开 Unity Hub
   - 点击左侧 "Installs"
   - 点击 "Install Editor"
   - 选择 "2022.3.0f1" LTS 版本
   - 点击 "Install"
   - 等待安装完成 (约 5-10 分钟)

### 1.2 安装 Git

1. **下载 Git**
   - 访问 https://git-scm.com/download
   - 选择您的操作系统下载
   - 按照提示安装

2. **验证安装**
   ```bash
   git --version
   ```

### 1.3 安装代码编辑器 (可选)

**选项 A: Visual Studio**
- 下载: https://visualstudio.microsoft.com/
- 选择 "Community" 免费版本
- 安装时选择 ".NET 桌面开发" 工作负载

**选项 B: Visual Studio Code**
- 下载: https://code.visualstudio.com/
- 安装 "C#" 扩展
- 安装 "Unity Tools" 扩展

---

## 📥 第二步：克隆项目

### 2.1 使用 Git 克隆

1. **打开命令行/终端**
   - Windows: 按 `Win + R`，输入 `cmd` 或 `PowerShell`
   - Mac: 打开 "终端" 应用
   - Linux: 打开终端

2. **克隆项目**
   ```bash
   # 进入您想要保存项目的目录
   cd D:\Projects  # Windows 示例
   # 或
   cd ~/Projects   # Mac/Linux 示例
   
   # 克隆项目
   git clone https://github.com/ziyiqiuqi/medical-education-game.git
   
   # 进入项目文件夹
   cd medical-education-game
   ```

3. **验证克隆成功**
   ```bash
   # 应该能看到所有文件
   ls          # Mac/Linux
   dir         # Windows
   ```

### 2.2 或使用 GitHub Desktop (GUI 方式)

1. **下载 GitHub Desktop**
   - 访问 https://desktop.github.com/
   - 下载并安装

2. **克隆项目**
   - 打开 GitHub Desktop
   - 点击 "File" → "Clone Repository"
   - 输入: `ziyiqiuqi/medical-education-game`
   - 选择本地路径
   - 点击 "Clone"

---

## 🎮 第三步：在 Unity 中打开项目

### 3.1 方法一：通过 Unity Hub (推荐)

1. **打开 Unity Hub**
2. **点击 "Add" 按钮**
3. **选择项目文件夹**
   - 找到 `medical-education-game` 文件夹
   - 点击 "Open"
4. **选择 Unity 版本**
   - 应该自动识别为 2022.3 LTS
   - 如果没有，点击选择安装的版本
5. **双击项目打开**
   - 或点击项目名称，然后点击 "Open"
   - 等待 Unity 加载项目 (首次加载约 2-5 分钟)

### 3.2 方法二：直接打开

1. **打开 Unity 编辑器**
2. **选择 "Open Project"**
3. **浏览到项目文件夹**
   - `medical-education-game` 文件夹
4. **点击 "Select Folder"**
5. **等待项目加载**

---

## ⚙️ 第四步：项目初始化配置

### 4.1 项目加载后首先检查

```
打开 Unity 编辑器后，您应该看到：
├─ Assets 文件夹中包含所有脚本
├─ 没有编译错误 (Console 窗口清洁)
├─ 项目结构正确
└─ 可以访问 Scene 和 Game 窗口
```

### 4.2 创建基础文件夹结构

��� Unity 编辑器中完成以下操作：

1. **创建所需文件夹**
   - 右键 `Assets` → "Create Folder"
   - 创建以下文件夹:
     - `Models`
     - `Prefabs`
     - `Scenes`
     - `Materials`
     - `Textures`
     - `Audio` (包含 `Music` 和 `SFX` 子文件夹)
     - `UI` (包含 `Images` 子文件夹)
     - `Editor`

2. **验证结构**
   ```
   Assets/
   ├─ Scripts/          ✓ 已存在
   ├─ Resources/        ✓ 已存在
   ├─ Models/           (新建)
   ├─ Prefabs/          (新建)
   ├─ Scenes/           (新建)
   ├─ Materials/        (新建)
   ├─ Textures/         (新建)
   ├─ Audio/            (新建)
   └─ UI/               (新建)
   ```

### 4.3 创建基础场景

#### 创建 MenuScene

1. **创建新场景**
   - 右键 `Assets/Scenes` → "Create" → "Scene"
   - 命名为 `MenuScene`
   - 双击打开场景

2. **设置场景**
   - 右键 Hierarchy → "Create Empty"
   - 命名为 `Managers`
   - 将以下脚本作为组件添加到此对象:
     - GameManager.cs
     - UIManager.cs
     - AudioManager.cs
     - EventManager.cs
     - SaveManager.cs
     - InputManager.cs

3. **创建 Canvas**
   - 右键 Hierarchy → "UI" → "Canvas"
   - 选中 Canvas
   - 在 Inspector 中找到 "Canvas Scaler"
   - 设置 "UI Scale Mode" 为 "Scale with Screen Size"
   - 设置 "Reference Resolution" 为 1920 x 1080

4. **创建菜单 UI**
   - 添加一个 Panel
   - 右键 Panel → "TextMeshPro" → "Text"
   - 输入文本: "Medical Education Game"
   - 添加按钮:
     - Start Game Button
     - Settings Button
     - Exit Button

5. **保存场景**
   - Ctrl+S (Windows/Linux) 或 Cmd+S (Mac)

#### 创建 GameScene

1. **创建新场景**
   - 右键 `Assets/Scenes` → "Create" → "Scene"
   - 命名为 `GameScene`
   - 双击打开场景

2. **设置场景**
   - 重复 MenuScene 的 Manager 和 Canvas 设置
   - 添加 LevelManager 脚本到 Managers 对象
   - 添加 AnalyticsManager 脚本到 Managers 对象

3. **创建游戏 UI**
   - 添加显示得分的文本 (TextMeshPro)
   - 添加显示关卡的文本
   - 添加显示时间的文本
   - 添加暂停按钮
   - 添加菜单按钮

4. **保存场景**

### 4.4 配置 Build Settings

1. **打开 Build Settings**
   - File → Build Settings
   - 或 Ctrl+Shift+B (Windows/Linux) / Cmd+Shift+B (Mac)

2. **添加场景**
   - 点击 "Add Open Scenes"
   - ���拖拽场景到 "Scenes In Build"
   - 确保 MenuScene 是 Scene 0
   - GameScene 是 Scene 1

3. **配置设置**
   - Platform: "PC, Mac & Linux Standalone"
   - Target Platform: 选择您的操作系统
   - Architecture: x86_64
   - Resolution: 1920 x 1080
   - Fullscreen: 取消勾选 (窗口模式)

---

## ▶️ 第五步：运行游戏

### 5.1 在编辑器中运行

1. **打开 MenuScene**
   - 在 Project 窗口双击 `MenuScene`
   - 或从 Hierarchy 中选择 MenuScene

2. **点击播放按钮**
   - 点击 Hierarchy 上方的 Play (▶) 按钮
   - 或按 Space 键
   - 游戏应该在 Game 窗口启动

3. **测试基础功能**
   ```
   ✓ 能看到菜单
   ✓ 能点击按钮
   ✓ 没有 Console 错误
   ✓ UI 正确显示
   ```

### 5.2 测试菜单到游戏的过渡

1. **配置开始按钮**
   - 选中 "Start Game" 按钮
   - 在 Inspector 中找到 Button 组件
   - 在 "On Click" 事件中:
     - 点击 "+" 添加事件
     - 拖拽 Managers 对象到事件中
     - 在函数下拉菜单中选择 `GameManager` → `StartNewGame()`

2. **运行并测试**
   - 点击 Play
   - 点击菜单中的 "Start Game" 按钮
   - 应该切换到 GameScene

### 5.3 首次运行检查��单

```
□ 游戏成功启动
□ 菜单显示正确
□ 没有编译错误
□ Console 窗口清洁
□ 能点击按钮
□ 能暂停游戏
□ 能返回菜单
□ 能正常关闭
```

---

## 🐛 第六步：调试和问题排查

### 常见问题和解决方案

#### 问题 1: "编译错误"

**症状**: Console 显示红色错误信息

**解决方案**:
1. 检查 Assets/Scripts 文件夹中所有文件都存在
2. 检查 using 语句是否正确
3. 确保没有拼写错误
4. 尝试 Assets → Reimport All
5. 重启 Unity

#### 问题 2: "找不到脚本"

**症状**: Inspector 中脚本显示灰色或丢失

**解决方案**:
1. 检查脚本文件是否存在
2. 检查脚本名称是否与类名匹配
3. 检查脚本是否在正确的文件夹中
4. 右键脚本 → "Reimport"

#### 问题 3: "UI 不显示"

**症状**: Canvas 或按钮不可见

**解决方案**:
1. 检查 Canvas 是否在场景中
2. 检查 Canvas Scaler 设置
3. 检查 RectTransform 大小
4. 检查颜色/透明度设置
5. 在 Game 窗口中检查 UI

#### 问题 4: "按钮点击无响应"

**症状**: 点击按钮没有反应

**解决方案**:
1. 检查 Button 组件是否启用
2. 检查 On Click 事件是否配置
3. 检查目标对象是否存在
4. 检查函数是否正确
5. 在 Console 中查看错误信息

#### 问题 5: "游戏很卡"

**症状**: 帧率低，运行缓慢

**解决方案**:
1. 打开 Profiler (Window → Analysis → Profiler)
2. 检查 CPU 使用情况
3. 检查内存使用情况
4. 优化脚本代码
5. 减少对象数量

### 使用 Console 调试

1. **打开 Console 窗口**
   - Window → General → Console
   - 或 Ctrl+Shift+C (Windows/Linux)

2. **查看日志**
   - 蓝色消息: 信息 (Debug.Log)
   - 黄色消息: 警告 (Debug.LogWarning)
   - 红色消息: 错误 (Debug.LogError)

3. **添加自定义调试**
   在脚本中添加:
   ```csharp
   Debug.Log("Game started");
   Debug.LogWarning("This is a warning");
   Debug.LogError("This is an error");
   ```

---

## 📦 第七步：构建和发布

### 7.1 构建 Windows 版本

1. **打开 Build Settings**
   - File → Build Settings

2. **配置**
   - Platform: "PC, Mac & Linux Standalone"
   - Target Platform: Windows
   - Architecture: x86_64

3. **点击 Build**
   - 选择输出文件夹
   - 等待构建完成
   - 生成的 .exe 文件可以直接运行

### 7.2 构建 macOS 版本

1. **打开 Build Settings**
2. **配置**
   - Platform: "Mac OS X"
3. **点击 Build**
4. **生成的 .app 文件可以直接运行**

### 7.3 构建 Linux 版本

1. **打开 Build Settings**
2. **配置**
   - Platform: "Linux"
3. **点击 Build**
4. **生成的可执行文件可以直接运行**

---

## 🎓 第八步：开发工作流

### 日常开发流程

```
1. 打开项目
   ├─ 启动 Unity
   ├─ 打开场景
   └─ 刷新代码编辑器

2. 编辑代码
   ├─ 修改 .cs 文件
   ├─ 保存文件
   └─ Unity 自动编译

3. 测试
   ├─ 点击 Play 运行
   ├─ 测试功能
   └─ 检查 Console 错误

4. 提交更改
   ├─ 保存场景
   ├─ git add .
   ├─ git commit -m "描述"
   └─ git push

5. 重复 2-4 步
```

### 有用的 Unity 快捷键

| 快捷键 | 功能 |
|--------|------|
| Space | 播放/暂停 |
| Ctrl+S | 保存场景 |
| Ctrl+Z | 撤销 |
| Ctrl+Y | 重做 |
| F | 框选对象 |
| T | 移动工具 |
| R | 旋转工具 |
| E | 缩放工具 |

---

## 📚 有用的资源

### 官方文档
- [Unity 官方文档](https://docs.unity.com/)
- [Unity 教程](https://unity.com/learn)
- [C# 文档](https://docs.microsoft.com/en-us/dotnet/csharp/)

### 学习资源
- [Unity Learn](https://learn.unity.com/)
- [YouTube Unity Channel](https://www.youtube.com/user/Unity3D)
- [官方 Unity 论坛](https://forum.unity.com/)

### 项目文档
- 📖 README.md - 项目概述
- 🔧 DEVELOPMENT_GUIDE.md - 开发指南
- 📋 SETUP_GUIDE.md - 项目设置
- 📚 API_DOCUMENTATION.md - API 参考
- 🤝 CONTRIBUTING.md - 贡献指南

---

## ✅ 完成检查表

项目成功运行应该满足:

- [ ] Unity 2022.3 LTS 已安装
- [ ] 项目成功克隆
- [ ] 项目在 Unity 中打开没有错误
- [ ] MenuScene 创建并配置完成
- [ ] GameScene 创建并配置完成
- [ ] 能在编辑器中播放游戏
- [ ] 菜单导航正常工作
- [ ] Console 窗口没有错误
- [ ] 能成功构建执行文件
- [ ] 游戏可以独立运行

---

## 🆘 获取帮助

如遇到问题，请:

1. **查看项目文档**
   - 所有 .md 文件都包含详细信息

2. **检查 Console**
   - 查看错误信息
   - 根据错误信息搜索解决方案

3. **搜索 Unity 文档**
   - docs.unity.com

4. **提交 Issue**
   - GitHub Issues: https://github.com/ziyiqiuqi/medical-education-game/issues

5. **查看相关教程**
   - 搜索特定的 Unity 概念

---

## 🎉 现在您可以开始开发了！

接下来的步骤:
1. ✅ 完成基础配置
2. ▶️ 在编辑器中测试
3. 🎨 添加美术资源
4. 🔊 添加音频
5. 🧪 进行全面测试
6. 📦 构建发布版本

祝您开发愉快！🚀

---

**最后更新**: 2026-06-13  
**维护者**: ziyiqiuqi  
**项目链接**: https://github.com/ziyiqiuqi/medical-education-game
