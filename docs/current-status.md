# 当前进度

## 当前阶段

项目已经从“纯文档规划阶段”进入“代码骨架搭建阶段”。

当前仍然以教学模式推进，但已经开始真正创建 WPF 项目和 AI 接入层基础代码。

当前所在分支：

- `docs/china-ai-pet-plan`

## 今天完成了什么

今天已完成以下工作：

- 在仓库中创建了 WPF 桌面项目
- 确认项目目标框架为 `net10.0-windows`
- 认识了 WPF 默认骨架文件：
  - `App.xaml`
  - `App.xaml.cs`
  - `MainWindow.xaml`
  - `MainWindow.xaml.cs`
- 更新了 `.gitignore`，忽略了 Visual Studio 和编译生成物
- 修改了 `MainWindow.xaml`，把默认空窗口改成了项目占位界面
- 创建了 AI 接入层的第一批目录和文件：
  - `Ai/Abstraction/IAiProvider.cs`
  - `Ai/Models/AiProviderCapabilities.cs`
  - `Ai/Models/AiChatRequest.cs`
  - `Ai/Models/AiChatResponse.cs`
  - `Ai/Models/AiStreamEvent.cs`
- 解决了 `IAsyncEnumerable<AiStreamEvent>` 的可访问性报错

## 当前技术判断

当前技术路线仍然是：

- 客户端：C# + WPF
- 学习顺序：OpenAI-compatible -> Anthropic 风格 -> 国内模型
- 产品默认模型：后续优先支持豆包 / 通义 / DeepSeek
- 自动执行层：后期再评估接入 OpenClaw

## 当前学习状态

当前已经开始进入真正的 C# 代码实现阶段。

当前学习重点包括：

- 接口 `interface` 的作用
- `public`、`sealed`、`namespace` 的基本含义
- 属性语法，例如 `{ get; init; }`
- 为什么要先做统一 Provider 抽象

需要继续注意：

- 继续边写边讲，不要只给结论
- 每次新增代码时顺手解释 C# 语法含义
- 当前更适合“小步实现 + 立即解释”，不适合一次引入太多复杂类型

## 当前代码结构观察

当前 AI 目录已经开始成形，但仍属于最小骨架阶段。

接下来要逐步补全：

- 更完整的请求对象
- 多轮消息结构
- 内容片段结构
- 第一个 OpenAI-compatible provider

## 下一步

下次开始时的优先顺序：

1. 先阅读：
   - `docs/project-brief.md`
   - `docs/current-status.md`
   - `docs/collaboration.md`
   - `docs/agent-learning-roadmap.md`
2. 检查当前 `Ai` 目录结构和已有模型文件
3. 扩展 `AiChatRequest`
4. 新增 `AiMessage` 和 `AiContentPart`
5. 继续用教学模式解释相关 C# 语法和设计原因

## 当前收工结论

项目已经从“只有想法和文档”进入“真正有代码骨架”的状态。

下一步不应该急着接 API，而是继续把统一 Provider 抽象层打牢。
