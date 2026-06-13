# 贡献指南

## 项目贡献流程

### 1. Fork 和 Clone

```bash
# Fork 项目到你的 GitHub 账户
# Clone 你的 fork
git clone https://github.com/YOUR_USERNAME/medical-education-game.git
cd medical-education-game

# 添加上游仓库
git remote add upstream https://github.com/ziyiqiuqi/medical-education-game.git
```

### 2. 创建特性分支

```bash
# 更新主分支
git fetch upstream
git checkout main
git merge upstream/main

# 创建特性分支
git checkout -b feature/your-feature-name
# 或者修复分支
git checkout -b fix/bug-description
```

### 3. 提交代码

```bash
# 添加文件到暂存区
git add .

# 提交更改（使用有意义的提交信息）
git commit -m "Add feature: description of changes"

# 推送到你的 fork
git push origin feature/your-feature-name
```

### 4. 创建 Pull Request

1. 访问你的 fork 页面
2. 点击 "Compare & pull request" 按钮
3. 填写 PR 描述：
   - 简要说明做了什么
   - 关联相关 issue（如果有）
   - 添加截图或视频（如果需要）
4. 提交 PR

## 编码规范

### C# 代码风格

#### 命名规范

```csharp
// 类名：PascalCase
public class GameManager { }

// 方法名：PascalCase
public void StartNewGame() { }

// 私有字段：_camelCase
private int _score;

// 常量：UPPER_CASE
private const int MAX_LEVEL = 10;

// 参数：camelCase
public void SetScore(int newScore) { }

// 属性：PascalCase
public int Score { get; set; }
```

#### 代码格式化

```csharp
// 类声明
public class Example
{
    // 常量
    private const int MAX_VALUE = 100;
    
    // 字段
    [SerializeField] private int _value;
    
    // 属性
    public int Value { get; private set; }
    
    // 方法
    public void DoSomething()
    {
        // 实现
    }
}
```

### 注释规范

```csharp
/// <summary>
/// 这是一个公共方法的总结
/// </summary>
/// <param name="parameter">参数描述</param>
/// <returns>返回值描述</returns>
public int Calculate(int parameter)
{
    // 这是一个内联注释
    return parameter * 2;
}
```

## 功能开发指南

### 添加新的游戏系统

1. **创建脚本文件**
   ```
   Assets/Scripts/[Category]/NewSystemName.cs
   ```

2. **继承适当的基类**
   ```csharp
   public class NewSystem : MonoBehaviour
   {
       // 实现
   }
   ```

3. **添加单例模式（如果需要）**
   ```csharp
   private static NewSystem _instance;
   public static NewSystem Instance { get; }
   ```

4. **实现初始化和清理**
   ```csharp
   private void Awake() { /* 初始化 */ }
   private void OnDestroy() { /* 清理 */ }
   ```

5. **添加文档注释**
   ```csharp
   /// <summary>
   /// 系统的功能描述
   /// </summary>
   ```

### 添加新的关卡

1. **编辑 LevelConfigs.json**
   ```json
   {
     "levelNumber": 6,
     "systemName": "新系统",
     "levelTitle": "关卡标题",
     "organIds": ["organ1", "organ2"],
     "targetScore": 50,
     "timeLimit": 300,
     "difficulty": "Medium",
     "description": "关卡描述"
   }
   ```

2. **添加器官数据（如需要）**
   ```json
   {
     "organId": "new_organ",
     "organName": "新器官",
     "organNameEnglish": "New Organ",
     "description": "描述",
     "system": "新系统",
     "points": 10
   }
   ```

### 添加新的 UI 元素

1. **在场景中创建 UI 元素**
   - 使用 Canvas 作为父对象
   - 遵循命名规范

2. **创建管理脚本**
   ```csharp
   public class NewUIPanel : MonoBehaviour
   {
       // 实现
   }
   ```

3. **与 UIManager 集成**
   - 在 UIManager 中添加引用
   - 创建显示/隐藏方法

## 测试指南

### 单元测试

创建测试脚本文件：
```
Assets/Tests/[SystemName]Tests.cs
```

示例：
```csharp
using NUnit.Framework;

public class GameManagerTests
{
    [Test]
    public void TestScoreIncrease()
    {
        // Arrange
        int initialScore = 0;
        int pointsToAdd = 10;
        
        // Act
        GameManager.Instance.AddScore(pointsToAdd);
        int finalScore = GameManager.Instance.GetTotalScore();
        
        // Assert
        Assert.AreEqual(initialScore + pointsToAdd, finalScore);
    }
}
```

### 集成测试

1. 创建测试场景
2. 配置所有必要的系统
3. 运行游戏流程
4. 验证结果

## 问题报告

### 提交 Issue

1. 检查是否已存在相同的 issue
2. 使用清晰的标题
3. 提供详细的描述
4. 包括重现步骤
5. 添加错误截图或日志

示例：
```markdown
## 问题标题

### 描述
简要描述问题

### 重现步骤
1. 打开游戏
2. 点击开始
3. 拖拽器官

### 期望行为
器官应该被放置

### 实际行为
器官没有被放置

### 日志输出
[粘贴相关日志]

### 环境
- Unity 版本: 2022.3.0f1
- 操作系统: Windows 10
- 设备: PC
```

## 审查流程

### PR 审查标准

- [ ] 代码遵循编码规范
- [ ] 添加了适当的注释
- [ ] 修改了相关文档
- [ ] 没有引入新的 Warning
- [ ] 测试通过
- [ ] 功能正常工作

### 代码审查建议

1. **阅读 PR 描述**
   - 理解修改的目的
   - 检查关联的 issue

2. **审查代码质量**
   - 检查逻辑正确性
   - 检查性能问题
   - 检查安全问题

3. **测试修改**
   - Clone 分支
   - 编译并运行
   - 验证功能

4. **提供反馈**
   - 友好和建设性
   - 具体指出问题
   - 建议改进方案

## 发布流程

### 版本号规范

使用 Semantic Versioning:
- **主版本**: 重大功能或 API 破坏
- **次版本**: 新功能，向后兼容
- **修订版本**: Bug 修复

格式: `v主.次.修` (例: v1.2.3)

### 创建发布

1. 更新版本号
2. 更新 CHANGELOG.md
3. 创建 Git Tag
4. 推送到仓库
5. 在 GitHub 创建 Release

```bash
# 创建 tag
git tag v1.2.3

# 推送 tag
git push origin v1.2.3
```

## 社区指南

### 行为准则

- 尊重所有贡献者
- 提供建设性的反馈
- 不容忍骚扰或歧视
- 报告不当行为到 maintainer

### 沟通方式

- **Issues**: 报告 Bug、请求功能
- **Discussions**: 讨论想法、寻求帮助
- **Pull Requests**: 提交代码更改
- **Email**: 联系 Maintainer（如需要）

## 常见问题

### 我应该在哪个分支工作？
- 总是从 `main` 分支创建新分支
- 功能分支名: `feature/xxx`
- Bug 修复分支名: `fix/xxx`

### 我的 PR 被拒绝了怎么办？
- 阅读评论理解原因
- 进行必要的修改
- 回复评论并重新提交

### 我如何与 maintainer 联系？
- 在 issue 或 PR 中 @ 提及
- 查看项目的 CONTACT 信息
- 发送电子邮件（如有提供）

感谢你的贡献！
