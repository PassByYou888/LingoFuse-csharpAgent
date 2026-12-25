# LingoFuse-csharpAgent — Z-AgentHub 的 C# / .NET 客户端与工具提供者

> **Z 系开源项目导航**：本项目属于 Z 系开源生态。项目入口 [github.com/PassByYou888/Z-AgentHub](https://github.com/PassByYou888/Z-AgentHub) · 能力与下载总览 [zpascal.net](https://zpascal.net/) · 桌面工作台 [Z-Studio](https://zpascal.net/zstudio.html) · 开源主页 [GitHub @PassByYou888](https://github.com/PassByYou888) · 问题反馈 [Issues](https://github.com/PassByYou888/LingoFuse-csharpAgent/issues)

> 中文版：[README.md](README.md) | English version: [README_en.md](README_en.md)

> **开发理念：以人类为中心，借助 AI 的力量。** 离开 AI 之后，你可以依靠源码、文档和常规工程流程接手并继续开发。

**LingoFuse-csharpAgent 是 [Z-AgentHub](https://github.com/PassByYou888/Z-AgentHub) 的 C#/.NET 官方客户端与原生工具提供者，已移除自建 Python LLM/Agent 服务体系。**

旧的 `llm_service.py`、`llm_proxy.py`、`mcp_api_tool.py`、`llm_common` 与 `llm_csharp_tool` 已删除。所有模型调用、多模态、结构化输出、会话、任务编排和 MCP 能力统一由 Z-AgentHub 提供；C# 侧通过 LingoFuse 调用统一的 JSON 协议，并可将 .NET 函数注册为 LingoFuse 工具。

---

<!-- z-agenthub-language-fit-start -->

## C# 与 .NET：让业务系统会办事，而不是多一个聊天框

企业 .NET 团队手里已经有真正的服务、权限和数据。缺的是一个能调用这些服务的 Agent，而不是在 ERP 旁边再长出一个孤立的 SDK 小岛。

### 从业务系统里的请求到受控动作

```mermaid
flowchart TB
    User["业务人员提出审批或报表请求"] --> App[".NET 业务应用"]
    App --> Client["ZAgentHub.HubClient"]
    Client -->|"ipc:z_agenthub"| Hub["Z-AgentHub 规划与编排"]
    Hub --> Tool["C# 原生工具提供者"]
    Tool --> Sys["ERP / Office / COM / 数据库"]
    Sys --> Check["权限与事务检查"]
    Check --> Result["结果回到会话"]
    Result --> User
```

### 企业 .NET 的真实卡点

- 一个审批流程要穿过依赖注入、配置、鉴权和审计层，才碰到真正干活的业务方法。
- COM 插件、ERP 接口和老数据库的形态各不相同，每个 Agent 原型都在重写同一批适配器。
- 独立 LLM SDK 很快变成第二套应用，谁也没法和账务、工单等权威系统对上。

### 这个客户端改变什么

- 把现有 .NET 服务暴露成原生 LingoFuse 工具；规划、会话和编排交给 Z-AgentHub，事务与权限边界仍由 C# 守住。
- 在控制台、服务或桌面壳里用 ZAgentHub.HubClient 发起报表、填单或订单查询，并接入当前会话。
- 与 TypeScript、C++、Pascal 客户端共享会话和工具调用，让 Windows 流程和 Web 流程看到同一份 Agent 状态。

### 企业任务：旧成本与 Agent 通路

| 企业任务 | 过去成本 | 接入本客户端 |
| --- | --- | --- |
| 填月度报表 | 人工导出再合并 | Agent 调用 .NET 服务 |
| 审批查询 | 每个系统一个脚本 | 共享工具契约 |
| 桌面操作 | 工具栏里的 COM 胶水 | 类型化客户端加工具 |

模型循环和审计归 Z-AgentHub；.NET 绑定、客户端和工具示例归本仓库。边界清楚，集成才可评审。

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

## 依赖关系与相关项目

- **Z 系关系**：本项目是 LingoFuse / Z-AgentHub 的官方 csharp 语言客户端，通过 LingoFuse 统一 JSON 协议与 Z-AgentHub 通信；主项目见 [LingoFuse](https://github.com/PassByYou888/LingoFuse)，平台见 [Z-AgentHub](https://github.com/PassByYou888/Z-AgentHub)。
- **构建与运行依赖**：按本语言生态的构建清单与 Quick Start 安装运行时和包依赖；依赖清单与版本要求以仓库构建文件为准。
- **第三方组件**：语言运行时与包管理器依赖不随本仓库打包，保留各自原许可。

## 授权与法律风险自评清单

> 本清单为工程自评，不构成法律意见，也不构成权利无瑕疵担保；使用或分发前请阅读根 `LICENSE`、`THIRD_PARTY_NOTICES.md` 与 `LICENSES/`。

- **根许可**：MIT（见根目录 `LICENSE`）；第三方组件（如有）保留其原许可。
- **源码再分发**：保留根 `LICENSE`、版权声明、源文件头归属与第三方许可提示；修改第三方文件须保留原声明并注明修改。
- **二进制与模型分发**：随包附带本仓库的许可与第三方声明；若 Release 附件包含第三方库/模型，按上游要求附带其许可全文与归属。
- **商业/闭源分发**：可保留版权与许可声明后使用原创部分；如包含 GPL/LGPL/专有第三方文件，须先逐项核对其义务并替换或取得授权。
- **专利与标准**：如涉及编解码、算法、模型或行业标准，仓库许可不授予专利许可，商业分发前自行做 FTO/专利评估。
- **无担保**：软件按“现状”提供，不附带适销性、特定用途适用性或不侵权担保，使用风险自担。
- **结论**：如不能接受上述任一残余风险，请先替换相关组件、取得授权或停止使用/分发。
