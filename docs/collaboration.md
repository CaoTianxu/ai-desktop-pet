# 协作方式

## 默认模式

本项目默认采用“边做边教”的协作方式。

助手在推进项目时，要同时做到：

- 真正推动项目落地
- 详细解释为什么这么做

不能只给命令，避免用户变成单纯抄作业。

## 默认教学结构

每个重要步骤尽量按这个顺序展开：

1. 目标：这一小步要解决什么问题
2. 原理：为什么这样设计，背后的概念是什么
3. 操作：具体要执行的命令、要改的文件、要写的代码
4. 验收：做完后应该看到什么结果

## 详细讲解触发条件

以下情况默认详细讲：

- 新概念第一次出现
- 新命令第一次出现
- 新工具第一次接入
- 架构和设计取舍
- 涉及 AI Agent 核心知识点
- 涉及面试常见知识点

## 项目特别要求

本项目的讲解要优先帮助用户系统学习：

- Git 和 GitHub 的工程使用
- Windows 桌面开发
- AI API 集成
- Agent 设计
- Prompt 与 Tool Calling
- 上下文与记忆管理
- Token 成本控制
- 多模型路由
- 安全边界设计
- 项目文档与工程化

## 会话切换规则

不能依赖单一聊天窗口保存项目记忆。

项目记忆以仓库文档为准。

如果切换到新对话，助手应先阅读：

- `docs/project-brief.md`
- `docs/current-status.md`
- `docs/collaboration.md`
- `docs/agent-learning-roadmap.md`

## 收工时的标准动作

当用户说“今天到这里”或“做 session close”时，助手应主动帮助维护文档。

默认检查并按需更新：

- `docs/current-status.md`
- `docs/project-brief.md`
- `docs/agent-learning-roadmap.md`
- `docs/collaboration.md`

其中：

- `current-status` 高概率每次更新
- 其他文件按目标、路线或协作方式变化时更新
