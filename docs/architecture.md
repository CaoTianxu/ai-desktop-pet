# 系统架构

## 当前架构目标

当前阶段先不直接做复杂 Agent 自动化，而是先搭出一个可扩展的桌面 AI 助手架构。

重点是先把“桌面 UI”和“模型接入层”分开，让后续接不同模型和执行器时不用推翻项目。

## 第一阶段模块划分

建议拆成以下模块：

- UI 层：桌宠窗口、聊天面板、托盘菜单、设置界面
- Application 层：处理用户请求和页面状态流转
- AI Provider 层：封装不同模型平台的调用方式
- Domain 层：消息、会话、模型配置、任务等核心对象
- Infrastructure 层：HTTP、配置文件、日志、截图、存储

## 当前最关键的抽象

第一阶段最关键的不是某个模型，而是统一 Provider 抽象。

建议先抽象这些能力：

- `ChatAsync`
- `StreamChatAsync`
- `AnalyzeImageAsync`
- `GetSupportedCapabilities`

后续如果接 Tool Calling，再扩展：

- `CallToolsAsync`

## 为什么先抽象再接平台

- OpenAI、Anthropic、Gemini、豆包的接口并不完全一样
- 业务层如果直接依赖某家 SDK，后续切换成本会很高
- 先做抽象层更符合真实 Agent 项目的工程方式

## 第一版技术路线

- UI：C# + WPF
- 配置：本地 JSON
- 网络：HTTP Client
- 模型接入：先做 OpenAI-compatible provider
- 国内模型：后续通过兼容模式或独立 provider 接入
- 自动执行：后期再评估 OpenClaw
