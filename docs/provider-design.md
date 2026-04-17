# 统一 Provider 设计

## 1. 这一层是干什么的

统一 Provider 层的目标是：

- 让业务层不用直接依赖某一家模型平台
- 让后续切换 OpenAI、Gemini compatible、Claude、豆包时不用重写业务逻辑
- 让聊天、截图分析、后续工具调用都能走统一入口

这层不是为了“看起来高级”，而是为了降低后续改动成本。

## 2. 为什么不能直接在业务里调用某一家 SDK

如果业务层直接写死某一家模型平台，会出现这些问题：

- 后续切换模型平台时改动范围很大
- 不同模型的消息格式和参数不一样，业务层会被平台细节污染
- 很难做统一的日志、重试、超时、token 统计
- 很难做测试，因为业务逻辑和外部请求耦合太紧
- 很难做“国内默认模型 + 高级用户自配模型”的产品策略

所以正确做法是：

业务层只依赖统一接口，具体平台差异收敛在 Provider 实现内部。

## 3. 架构中的位置

建议的调用链路如下：

UI 层
-> Application 层
-> Agent / Chat Service
-> IAiProvider
-> 具体 Provider 实现
-> 外部模型 API

这样分层后：

- UI 只关心展示和用户交互
- Application 层只关心“这次要发什么请求”
- Provider 层只关心“怎么把请求翻译成不同平台 API”

## 4. 第一阶段最小设计目标

第一阶段不要一上来就支持所有能力。

先支持：

- 文本聊天
- 流式输出
- 预留图片输入结构
- 预留工具调用结构

第一版代码上可以先只实现文本聊天和流式输出，但请求对象的结构要为后续扩展留口。

## 5. 第一阶段最推荐的抽象方式

建议先抽象一个统一接口：

```csharp
public interface IAiProvider
{
    string ProviderId { get; }
    AiProviderCapabilities Capabilities { get; }

    Task<AiChatResponse> ChatAsync(
        AiChatRequest request,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<AiStreamEvent> StreamChatAsync(
        AiChatRequest request,
        CancellationToken cancellationToken = default);
}
```

## 6. 为什么先设计成一个接口

这样设计的好处是：

- 业务层调用方式统一
- 后续增加 Provider 不需要修改业务入口
- 可以在测试时替换成 Fake Provider
- 面向接口编程，比 SDK 直连更容易维护

## 7. 核心数据结构应该有哪些

第一阶段建议先设计这些核心对象。

### `AiChatRequest`

代表一次统一的聊天请求。

建议包含：

- `Model`
- `SystemPrompt`
- `Messages`
- `Temperature`
- `MaxOutputTokens`
- `Metadata`
- `AvailableTools`，先预留

### `AiMessage`

代表一条消息。

建议包含：

- `Role`
- `Contents`

这里不要把消息内容直接设计成单个字符串，而是设计成内容片段列表，这样以后图片输入更顺。

### `AiContentPart`

建议支持：

- `Text`
- `Image`

这样后续截图分析时，不需要推翻消息结构。

### `AiChatResponse`

建议包含：

- `Text`
- `FinishReason`
- `Usage`
- `RawProviderResponseId`

### `AiUsage`

建议包含：

- `InputTokens`
- `OutputTokens`
- `TotalTokens`

后续做成本统计时会用到。

### `AiStreamEvent`

流式输出建议不要直接返回字符串，而是返回事件对象。

例如：

- `TextDelta`
- `Completed`
- `Error`

这样后续加工具调用、图片分析结果、状态事件时更好扩展。

## 8. 为什么消息内容不要只用 string

这是一个很关键的工程点，也是以后很容易面试被问到的地方。

如果消息只用：

```csharp
string Content
```

一开始看起来简单，但后续遇到这些需求就会崩：

- 文本 + 图片一起发
- 工具返回结构化内容
- OCR 结果和截图同时发

所以更合理的做法是：

```csharp
AiMessage
  -> List<AiContentPart>
```

第一版虽然可能只用到文本，但结构上已经兼容多模态。

## 9. 为什么要把工具调用先“预留”而不是马上做完

因为当前阶段重点是先把聊天和截图分析的基础接口搭好。

如果一上来把工具调用、Agent 规划、执行循环全做进去，会把复杂度推太高。

更好的做法是：

- 当前先把 `AvailableTools` 字段留在请求对象里
- Provider 接口先只聚焦聊天
- 后面真正进入 Tool Calling 阶段再补完整循环

这叫“为扩展留结构，但不提前实现全部复杂度”。

## 10. 第一阶段建议的能力对象

建议定义一个能力对象：

```csharp
public sealed class AiProviderCapabilities
{
    public bool SupportsStreaming { get; init; }
    public bool SupportsImages { get; init; }
    public bool SupportsToolCalling { get; init; }
    public bool SupportsSystemPrompt { get; init; }
}
```

这个对象的意义是：

- UI 和业务层可以根据能力决定显示什么功能
- 不同模型平台功能不一致时，不需要到处写 if else

## 11. 第一阶段的实现优先级

最推荐的实现顺序：

1. 定义 Domain 模型
2. 定义 `IAiProvider`
3. 实现一个 `OpenAiCompatibleProvider`
4. 做基础配置读取
5. 写一个最小聊天闭环

这里的“OpenAI-compatible”不一定意味着你马上就用官方 OpenAI。

它的意义是：

- 先学一套主流格式
- 后续更容易接 Gemini compatible 或其他兼容接口

## 12. 当前不建议做的设计

当前不建议：

- 让业务层直接 new 某家 SDK Client
- 用大量平台特有类型穿透到 UI 层
- 一开始就为每家平台写完全不同的业务分支
- 先实现过度复杂的多 Agent 协作

## 13. 第一阶段设计结论

第一阶段的核心不是“接更多模型”，而是：

- 用统一接口描述聊天能力
- 用可扩展的消息结构兼容未来多模态
- 用能力对象兼容不同平台差异
- 先实现一个 provider，把闭环跑通

## 14. 下一步代码实现目标

下一步进入代码时，建议先做这些文件：

- `IAiProvider.cs`
- `AiChatRequest.cs`
- `AiChatResponse.cs`
- `AiMessage.cs`
- `AiContentPart.cs`
- `AiProviderCapabilities.cs`
- `AiStreamEvent.cs`

然后再实现：

- `OpenAiCompatibleProvider.cs`

这会成为整个项目后续接入更多模型的地基。
