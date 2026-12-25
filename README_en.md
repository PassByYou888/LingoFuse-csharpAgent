# LingoFuse-csharpAgent — C#/.NET Client and Tool Provider for Z-AgentHub

> **Z-series open-source navigation**: this project is part of the Z-series open-source ecosystem. Project entry [github.com/PassByYou888/Z-AgentHub](https://github.com/PassByYou888/Z-AgentHub) · Capability and download overview [zpascal.net](https://zpascal.net/) · Desktop workbench [Z-Studio](https://zpascal.net/zstudio.html) · GitHub [@PassByYou888](https://github.com/PassByYou888) · Feedback [Issues](https://github.com/PassByYou888/LingoFuse-csharpAgent/issues)

> Chinese version: [README.md](README.md) | English version: [README_en.md](README_en.md)

[Chinese](README.md) | English

> **Development philosophy: human-centered, AI-assisted.** You can take this repository and continue development without AI, using the source code, documentation and standard engineering workflows.

**LingoFuse-csharpAgent is the official C#/.NET client and native tool-provider repository for [Z-AgentHub](https://github.com/PassByYou888/Z-AgentHub). It no longer ships a self-hosted Python LLM/agent service.**

The old `llm_service.py`, `llm_proxy.py`, `mcp_api_tool.py`, `llm_common` and `llm_csharp_tool` files have been removed. All model calls, multimodal input, structured output, sessions, task orchestration and MCP capabilities are provided by Z-AgentHub. The C# side calls the unified JSON protocol through LingoFuse and can register .NET functions as LingoFuse tools.

---

<!-- z-agenthub-language-fit-start -->

## C# and .NET: let business systems act, not just chat

An enterprise .NET team already has the services, permissions and data that matter. The missing piece is an Agent that can call those services without becoming a separate SDK island beside the ERP.

### From a request in the business system to a controlled action

```mermaid
flowchart TB
    User["Business user requests approval or report"] --> App[".NET business app"]
    App --> Client["ZAgentHub.HubClient"]
    Client -->|"ipc:z_agenthub"| Hub["Z-AgentHub planning"]
    Hub --> Tool["C# native tool provider"]
    Tool --> Sys["ERP / Office / COM / database"]
    Sys --> Check["Permission and transaction check"]
    Check --> Result["Result returns to session"]
    Result --> User
```

### Where enterprise .NET work really stalls

- A simple approval flow crosses DI, configuration, authentication and audit layers before it reaches the business method.
- COM add-ins, ERP endpoints and legacy databases have uneven interfaces; every Agent prototype rebuilds the same adapters.
- A standalone LLM SDK quickly becomes a second application that nobody can reconcile with the system of record.

### What this client changes

- Expose existing .NET services as native LingoFuse tools; Z-AgentHub handles planning, sessions and orchestration while C# keeps its transaction and permission boundary.
- Use ZAgentHub.HubClient from a console, service or desktop shell to request a report, fill a form or check an order inside the current session.
- Share sessions and tool calls with TypeScript, C++ and Pascal clients, so a Windows workflow and a web workflow see the same Agent state.

### Enterprise task: old cost and Agent-assisted path

| Enterprise task | Old cost | With this client |
| --- | --- | --- |
| Fill a monthly report | Manual export and merge | Agent calls .NET service |
| Approval lookup | Separate script per system | One shared tool contract |
| Desktop operation | COM glue in a toolbar | Typed client plus tool |

Z-AgentHub owns the model loop and audit trail; this repository owns the .NET binding, client and tool-provider examples. That separation is what makes the integration reviewable.

---

## Architecture

```mermaid
flowchart LR
    subgraph CLIENT[".NET side (this repository)"]
        APP[".NET application"]
        SDK["ZAgentHub.HubClient<br/>hub_client/HubClient.cs"]
        TOOL["Native tool providers<br/>agent_service / agent_api"]
    end
    subgraph LF["LingoFuse"]
        EP["ipc:z_agenthub"]
        NAME["ZAgentHub"]
    end
    subgraph HUB["Z-AgentHub server"]
        RT["HubRuntime"]
        CAP["Model gateway / multimodal / sessions / orchestration / MCP"]
    end
    APP --> SDK --> EP --> NAME --> RT
    TOOL --> EP
    RT --> CAP
```

| Layer | Responsibility |
| --- | --- |
| Z-AgentHub | Agent loop, models, sessions, MCP, auth |
| LingoFuse | IPC transport, JSON Call, error envelope |
| This repository | C# client, probe, native tool providers |

---

## Unified protocol

- Default endpoint: `ipc:z_agenthub`
- Target application: `ZAgentHub`
- Transport: LingoFuse JSON Call
- Success envelope: `{"ok":true,"status":200,"data":{...}}`
- Error envelope: `{"ok":false,"status":<code>,"error":"...","data":{...}}`
- Authentication: add a `token` field to the request JSON when the server enables auth
- Default capabilities: 22 JSON APIs covering discovery, sessions, tasks and orchestration

`service_info` returns service information directly; every other API returns the unified envelope. The client calls `service_info`, `health` and `manifest` first to confirm the server contract before creating a session or submitting a task.

### C# client API

`src/csharp_solved/hub_client/HubClient.cs` provides `ZAgentHub.HubClient`:

```csharp
using ZAgentHub;

var client = new HubClient("ipc:z_agenthub", "ZAgentHub", 10000, "");
var info = client.ServiceInfo();
var health = client.Health();
var manifest = client.Manifest();
var tools = client.Tools();

var session = client.CreateSession("csharp-demo", "default");
var reply = client.Chat("Summarize the current task", sessionId: session["data"]["session"]["id"].GetValue<string>());
client.DeleteSession(sessionId);
```

The client exposes helpers corresponding to the protocol: `Connect`, `Close`, `Call`, `ServiceInfo`, `Health`, `Manifest`, `Tools`, `CreateSession`, `ListSessions`, `GetSession`, `DeleteSession`, `Chat`. The generic `Call(apiName, request)` can reach all 22 APIs.

---

## Quick start

### 1. Start the Z-AgentHub LingoFuse server

Follow the [Z-AgentHub client integration guide](https://github.com/PassByYou888/Z-AgentHub/blob/main/docs/CLIENT_INTEGRATION.md) to start the server. It listens on `ipc:z_agenthub` by default. Do not start the old Python service scripts.

### 2. Requirements

- .NET SDK 8.0+
- `LingoFuse64.dll` (or the platform equivalent `liblingofuse.so` / `liblingofuse.dylib`) on `PATH` or beside the executable

### 3. Build the solution

```powershell
dotnet build src\csharp_solved\csharp_agent.sln -c Release
```

The solution contains:

| Project | Purpose |
| --- | --- |
| `LingoFuse_cs` | .NET native binding library |
| `hub_client` | Z-AgentHub client library |
| `hub_probe` | Unified-protocol interoperability probe |
| `agent_service` | Native tool-service beacon example |
| `agent_api` | Native C# tool-provider example |

### 4. Run the interoperability probe

```powershell
.\src\csharp_solved\hub_probe\bin\Release\net8.0\z_agenthub_probe.exe
```

Supported options: `--endpoint`, `--app`, `--token`, `--timeout`, `--session`, `--title`, `--keep-session`, `--chat`; environment variables `Z_AGENTHUB_ENDPOINT`, `Z_AGENTHUB_APP`, `Z_AGENTHUB_TOKEN`, `Z_AGENTHUB_SESSION` are also supported.

The output is a single line of JSON containing `service`, `version`, `apis_count`, `health_ok`, `tools_count`, `session_ok`, `list_contains_session`, `roundtrip`, `session_deleted` and related fields.

---

## Repository layout

| Path | Purpose |
| --- | --- |
| `src/csharp_solved/hub_client/` | `HubClient.cs` and project files |
| `src/csharp_solved/hub_probe/` | Interoperability probe `Program.cs` |
| `src/csharp_solved/LingoFuse_cs/` | LingoFuse .NET native binding |
| `src/csharp_solved/agent_service/` | Native tool-service beacon |
| `src/csharp_solved/agent_api/` | Native tool-provider example |
| `src/csharp_solved/csharp_agent.sln` | Solution file |

---

## Cross-language interoperability

These repositories share the same endpoint, application name and JSON contract:

- [LingoFuse-pasAgent](https://github.com/PassByYou888/LingoFuse-pasAgent) (Pascal v1)
- [LingoFuse-pasAgent-v3](https://github.com/PassByYou888/LingoFuse-pasAgent-v3) (Pascal v3)
- [LingoFuse-cppAgent](https://github.com/PassByYou888/LingoFuse-cppAgent) (C++)
- [LingoFuse-csharpAgent](https://github.com/PassByYou888/LingoFuse-csharpAgent) (C#, this repository)
- [LingoFuse-tsAgent](https://github.com/PassByYou888/LingoFuse-tsAgent) (TypeScript)

Sessions and tasks created by any language client live in the same Z-AgentHub instance and can be read or continued by another language client. Native tool-provider APIs registered by one client can also be called by any other client.

---

## Boundaries

- This repository contains no model inference, Agent loop, provider gateway, session storage, task orchestration or MCP server implementation; Z-AgentHub owns those.
- `agent_service` and `agent_api` are native tool-provider examples, not LLM services.
- Server capabilities are governed by the live `manifest` response.

## License

MIT, see [LICENSE](LICENSE).
