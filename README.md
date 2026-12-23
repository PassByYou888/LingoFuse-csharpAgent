# LingoFuse-csharpAgent — Z-AgentHub 的 C# / .NET 客户端与工具提供者

> **开发理念：以人类为中心，借助 AI 的力量。** 离开 AI 之后，你可以依靠源码、文档和常规工程流程接手并继续开发。

**LingoFuse-csharpAgent 是 [Z-AgentHub](https://github.com/PassByYou888/Z-AgentHub) 的 C#/.NET 官方客户端与原生工具提供者，已移除自建 Python LLM/Agent 服务体系。**

旧的 `llm_service.py`、`llm_proxy.py`、`mcp_api_tool.py`、`llm_common` 与 `llm_csharp_tool` 已删除。所有模型调用、多模态、结构化输出、会话、任务编排和 MCP 能力统一由 Z-AgentHub 提供；C# 侧通过 LingoFuse 调用统一的 JSON 协议，并可将 .NET 函数注册为 LingoFuse 工具。

---

## 架构

```mermaid
flowchart LR
    subgraph CLIENT[".NET 侧（本仓库）"]
        APP[".NET 应用"]
        SDK["ZAgentHub.HubClient<br/>hub_client/HubClient.cs"]
        TOOL["原生工具提供者<br/>agent_service / agent_api"]
    end
    subgraph LF["LingoFuse"]
        EP["ipc:z_agenthub"]
        NAME["ZAgentHub"]
    end
    subgraph HUB["Z-AgentHub 服务端"]
        RT["HubRuntime"]
        CAP["模型网关 / 多模态 / 会话 / 编排 / MCP"]
    end
    APP --> SDK --> EP --> NAME --> RT
    TOOL --> EP
    RT --> CAP
```

| 层 | 职责 |
| --- | --- |
| Z-AgentHub | 智能体主循环、模型 Provider、多模态、结构化输出、会话、任务编排、MCP、鉴权与审计 |
| LingoFuse | 跨语言 IPC 传输、JSON Call 与统一错误信封 |
| 本仓库 | C# 客户端库、互通探针、原生工具提供者与 .NET 绑定 |

---

## 统一协议

- 默认端点：`ipc:z_agenthub`
- 目标应用：`ZAgentHub`
- 传输：LingoFuse JSON Call
- 成功信封：`{"ok":true,"status":200,"data":{...}}`
- 失败信封：`{"ok":false,"status":<code>,"error":"...","data":{...}}`
- 鉴权：服务端启用鉴权时，在请求 JSON 中增加 `token` 字段
- 默认能力：22 个 JSON API，覆盖发现、会话、任务与编排

`service_info` 直接返回服务信息；其余接口返回统一信封。客户端启动时先调用 `service_info`、`health`、`manifest`，确认服务端契约后再创建会话或提交任务。

### C# 客户端 API

`src/csharp_solved/hub_client/HubClient.cs` 提供 `ZAgentHub.HubClient`：

```csharp
using ZAgentHub;

var client = new HubClient("ipc:z_agenthub", "ZAgentHub", 10000, "");
var info = client.ServiceInfo();
var health = client.Health();
var manifest = client.Manifest();
var tools = client.Tools();

var session = client.CreateSession("csharp-demo", "default");
var reply = client.Chat("总结当前任务", sessionId: session["data"]["session"]["id"].GetValue<string>());
client.DeleteSession(sessionId);
```

客户端提供与协议对应的辅助方法：`Connect`、`Close`、`Call`、`ServiceInfo`、`Health`、`Manifest`、`Tools`、`CreateSession`、`ListSessions`、`GetSession`、`DeleteSession`、`Chat`；通用 `Call(apiName, request)` 可调用全部 22 个 API。

---

## 快速开始

### 1. 启动 Z-AgentHub LingoFuse 服务端

按 [Z-AgentHub 客户端接入文档](https://github.com/PassByYou888/Z-AgentHub/blob/main/docs/CLIENT_INTEGRATION.md) 启动服务端，默认监听 `ipc:z_agenthub`。不要再启动旧的 Python 服务脚本。

### 2. 环境要求

- .NET SDK 8.0+
- `LingoFuse64.dll`（或对应平台的 `liblingofuse.so` / `liblingofuse.dylib`）位于 `PATH` 或可执行文件同目录

### 3. 构建解决方案

```powershell
dotnet build src\csharp_solved\csharp_agent.sln -c Release
```

解决方案包含：

| 项目 | 说明 |
| --- | --- |
| `LingoFuse_cs` | .NET 原生绑定库 |
| `hub_client` | Z-AgentHub 客户端库 |
| `hub_probe` | 统一协议互通探针 |
| `agent_service` | 原生 LingoFuse 工具服务信标示例 |
| `agent_api` | 原生 C# 工具提供者示例（加减乘除） |

### 4. 运行互通探针

```powershell
.\src\csharp_solved\hub_probe\bin\Release\net8.0\z_agenthub_probe.exe
```

支持参数：`--endpoint`、`--app`、`--token`、`--timeout`、`--session`、`--title`、`--keep-session`、`--chat`；也支持环境变量 `Z_AGENTHUB_ENDPOINT`、`Z_AGENTHUB_APP`、`Z_AGENTHUB_TOKEN`、`Z_AGENTHUB_SESSION`。

输出为单行 JSON，包含 `service`、`version`、`apis_count`、`health_ok`、`tools_count`、`session_ok`、`list_contains_session`、`roundtrip`、`session_deleted` 等字段。

---

## 仓库结构

| 路径 | 说明 |
| --- | --- |
| `src/csharp_solved/hub_client/` | `HubClient.cs` 与项目文件 |
| `src/csharp_solved/hub_probe/` | 互通探针 `Program.cs` |
| `src/csharp_solved/LingoFuse_cs/` | LingoFuse .NET 原生绑定 |
| `src/csharp_solved/agent_service/` | 原生工具服务信标 |
| `src/csharp_solved/agent_api/` | 原生工具提供者示例 |
| `src/csharp_solved/csharp_agent.sln` | 解决方案文件 |

---

## 跨语言互通

以下仓库共享同一个端点、应用名与 JSON 契约：

- [LingoFuse-pasAgent](https://github.com/PassByYou888/LingoFuse-pasAgent)（Pascal v1）
- [LingoFuse-pasAgent-v3](https://github.com/PassByYou888/LingoFuse-pasAgent-v3)（Pascal v3）
- [LingoFuse-cppAgent](https://github.com/PassByYou888/LingoFuse-cppAgent)（C++）
- [LingoFuse-csharpAgent](https://github.com/PassByYou888/LingoFuse-csharpAgent)（C#，本仓库）
- [LingoFuse-tsAgent](https://github.com/PassByYou888/LingoFuse-tsAgent)（TypeScript）

任一语言客户端创建的会话与任务都保存在同一个 Z-AgentHub 实例中，可被其他语言客户端读取或继续；原生工具提供者注册的 API 也可被任意客户端调用。

---

## 边界

- 本仓库不包含模型推理、Agent 主循环、Provider 网关、会话存储、任务编排或 MCP 服务端实现，这些由 Z-AgentHub 负责。
- `agent_service` 与 `agent_api` 是原生工具提供者示例，不是 LLM 服务。
- 服务端能力以 `manifest` 实时响应为准。

## 许可证

MIT，见 [LICENSE](LICENSE)。