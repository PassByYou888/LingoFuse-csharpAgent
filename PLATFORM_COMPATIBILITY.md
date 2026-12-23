# LingoFuse-csharpAgent — 平台与兼容性

## 定位

C#/.NET 客户端、LingoFuse 原生绑定与工具提供者仓库；智能体运行时、会话、编排与 MCP 由 Z-AgentHub 提供，本仓库不包含 Python LLM/Agent 服务。

## 已验证环境

| 项目 | 环境 | 级别 |
| --- | --- | --- |
| 编译与运行 | Windows x64 + .NET SDK 8.0 | L1：已构建并通过真实服务探针 |
| 协议互通 | 与其他语言共用 `ipc:z_agenthub` 契约 | L1 |
| 其他平台 | Linux / macOS 未在本仓库实测 | L3：仅源码可移植，不作保证 |

## 依赖

- .NET SDK 8.0+
- LingoFuse 原生动态库（随平台提供）
- 正在运行的 Z-AgentHub LingoFuse 服务端

## 验证命令

```powershell
dotnet build src\csharp_solved\csharp_agent.sln -c Release
.\src\csharp_solved\hub_probe\bin\Release\net8.0\z_agenthub_probe.exe
```

成功标准：探针输出 `roundtrip=true`、`health_ok=true`，并完成会话创建、读取、列出与删除。