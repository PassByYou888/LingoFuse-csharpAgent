# LingoFuse-csharpAgent

> **开发理念：以人类为中心，借助 AI 的力量。** 老张的所有项目都坚持这一原则：离开 AI 之后，人类仍然可以胜任并接手现有的开发。例如，你现在使用一个仓库的代码继续开发，可以完全脱离 AI，依靠源码、文档和常规工程流程独立完成；AI 只是加速开发的力量，不是接手项目的门槛。

> **C# / .NET 接入 LingoFuse 智能体网络的集成层 —— 声明一次，自动获得 AI Agent 工具、CLI 命令与跨语言插件。**

`LingoFuse-csharpAgent` 是 [LingoFuse](https://github.com/PassByYou888/LingoFuse) 跨语言智能体通讯体系的 **C#/.NET 官方集成层**，基于 LingoFuse 底层 C ABI 构建，提供完整的 .NET 绑定、Agent 运行时、LLM 客户端 SDK 与工具提供者示例。

---

## ⭐ 核心亮点

**多语言接口自动化生成**：配套工具 **[LingoFuse-Tools](https://github.com/PassByYou888/LingoFuse-Tools)**：多语言接口自动化生成工具，支持智能体 API，可支持命令行，也可支持 UI。

**原生 .NET 绑定**：完整的 `LingoFuse_cs` 库，覆盖 DataHandle、AppHandle、Framework、NetworkEvents、LfIo 等全部底层能力。

**Agent 运行时**：`agent_service`（信标服务）+ `agent_api`（工具提供者），开箱即用。

**LLM 客户端 SDK**：`llm_csharp_tool` 提供事件驱动的多会话流式客户端，支持能力发现、附件、Structured Output。

**AI Agent 工具**：任何 C# 函数注册为 LingoFuse Call API 后，AI Agent 即可自动发现并调用。

**跨语言互通**：用 C# 编写的工具，可被 Pascal、Python、C++、Rust 等任何 LingoFuse 客户端调用。

**统一 JSON 策略**：全链路 UTF-8 无转义、NUL 终止、代理对重写，与其他语言绑定字节级兼容。

---

## 多语言支持（C# / .NET 视角）

LingoFuse 的核心设计目标是 **让所有编程语言平等对话**。`LingoFuse-csharpAgent` 是这一目标在 .NET 生态的落地实现：

**Pascal**：生产就绪；原生 FFI，完整绑定。

**Python**：生产就绪；`pip install -e .` 即用。

**C++**：生产就绪；原生 C ABI，零开销。

**C# / .NET**：✅ **生产就绪**；**完整 .NET 绑定，服务端 / 调用端全支持**（本仓库）。

**Node.js / PHP / 浏览器**：HTTP 桥接；`bridge.py` 网关。

**Rust / Go / Java 等**：⏳ 接入中；欢迎贡献绑定。

> **目标**：让地球上 30+ 种编程语言能够无缝互调。
>
> **如何实现**：靠 [LingoFuse-Tools](https://github.com/PassByYou888/LingoFuse-Tools) 多语言接口自动化生成工具——一份声明 → 所有语言的接口层。

---

## 🚀 快速开始

### 环境要求

- .NET SDK 8.0+
- LingoFuse 原生动态库（`LingoFuse64.dll` / `liblingofuse.so`）位于系统 PATH 或可执行文件同目录
- 可选：LM Studio / Ollama / 任意 OpenAI 兼容后端（用于 LLM 客户端场景）

### 构建

```powershell
cd src\csharp_solved
.\build.ps1
```

### 启动信标服务（工具注册中心）

```powershell
.\agent_service.exe
```

### 启动工具提供者（示例：计算器）

```powershell
.\agent_api.exe
```

### 启动 LLM 客户端

```powershell
.\llm_csharp_tool.exe --endpoint ipc:llm_service --server-app LLM_Service
```

交互模式中输入问题即可测试完整的 AI 工具调用闭环。

---

## 仓库结构

- `LingoFuse-csharpAgent/src`
- `LingoFuse-csharpAgent/src/csharp_solved` — C# 解决方案根目录
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs` — LingoFuse .NET 绑定库
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/DataHandle.cs` — 数据缓冲区 RAII 封装
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/AppHandle.cs` — 应用句柄与 API 注册
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/Framework.cs` — 进程级原生函数门面
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/LfIo.cs` — 统一 JSON / 字符串 I/O
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/NetworkEvents.cs` — 网络事件回调
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/LingoFuseStatus.cs` — 状态队列与健康检查
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/LingoFuseException.cs` — 异常体系
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/Native` — P/Invoke 层
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/Native/NativeMethods.cs` — C ABI 声明
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/Native/NativeTypes.cs` — 句柄与回调原型
- `LingoFuse-csharpAgent/src/csharp_solved/LingoFuse_cs/Native/Utf8Marshal.cs` — UTF-8 编组辅助
- `LingoFuse-csharpAgent/src/csharp_solved/agent_service` — 信标服务（工具注册中心）
- `LingoFuse-csharpAgent/src/csharp_solved/agent_api` — 工具提供者（示例：计算器）
- `LingoFuse-csharpAgent/src/csharp_solved/llm_csharp_tool` — LLM 客户端 SDK 与 CLI
- `LingoFuse-csharpAgent/src/lingofuse` — LingoFuse Python 绑定（跨语言参考）
- `LingoFuse-csharpAgent/src/llm_common` — LLM 共享模块（Python 侧）
- `LingoFuse-csharpAgent/src/build_all.ps1` — 全量构建脚本
- `LingoFuse-csharpAgent/src/build_llm_service.ps1` — LLM 服务构建脚本
- `LingoFuse-csharpAgent/src/...` — 其他 Python 服务与文档
- `LingoFuse-csharpAgent/LICENSE`

---

## 核心组件

### 1. `LingoFuse_cs` —— .NET 绑定库

完整的 LingoFuse .NET 绑定，提供以下能力：

**`DataHandle`**：原生数据缓冲区的 RAII 封装，支持字节 I/O、原子类型读写、NUL 帧字符串。

**`AppHandle`**：应用句柄管理，Call / Notify API 注册与本地调用。

**`Framework`**：进程级原生函数门面：网络准备、远程调用、运行时选项、关闭。

**`LfIo`**：**统一 JSON 与字符串 I/O**，全链路 UTF-8 无转义策略。

**`NetworkEvents`**：进程级网络连接 / 断开事件回调。

**`LingoFuseStatus`**：状态队列读取与健康检查。

**`Native/`**：P/Invoke 声明层，是唯一调用原生代码的地方。

**统一 JSON 策略**：`LfIo` 保证所有 JSON 输出采用 `UnsafeRelaxedJsonEscaping` + 代理对重写，使 C# 生成的 JSON 与 Pascal、Python、C++ 绑定**字节级兼容**。

### 2. `agent_service` —— 信标服务

工具注册中心，暴露以下 Call API：

**`agent_log`**：接收日志消息并输出到控制台。

**`agent_main`**：返回当前可用工具列表（JSON）。

**`register_agent`**：动态注册 / 替换工具定义。

### 3. `agent_api` —— 工具提供者（示例）

计算器工具提供者，注册四个 Call API：

**`add`**：整数加法。

**`sub`**：整数减法。

**`mul`**：整数乘法。

**`div`**：整数除法（浮点结果）。

启动后自动向信标注册工具定义，AI Agent 即可发现并调用。

### 4. `llm_csharp_tool` —— LLM 客户端 SDK

事件驱动的多会话流式客户端，支持：

- **三种调度模式**：主线程泵、专用调度线程、直通回调线程
- **能力发现**：运行时查询服务端 API 能力矩阵
- **附件支持**：文本文件与图片文件附件
- **Structured Output**：JSON Schema 约束生成
- **会话管理**：创建、切换、关闭、取消
- **工具调用**：与 LTB / MCP 网关配合，实现 AI 自动调用后端工具

---

## 与 LingoFuse 生态的关系

`LingoFuse-csharpAgent` 是 LingoFuse 多语言智能体体系在 .NET 生态的落地实现：

```mermaid
flowchart TB
    subgraph Core["LingoFuse 核心"]
        LF["LingoFuse 跨语言 RPC 框架"]
        ZIPC["zIPC 共享内存 IPC 引擎"]
    end

    subgraph Engine["工程化引擎"]
        LT["LingoFuse-Tools<br/>多语言接口自动化生成"]
    end

    subgraph Agents["Agent 集成层"]
        PAS["LingoFuse-pasAgent<br/>Pascal 智能体"]
        CPP["LingoFuse-cppAgent<br/>C++ 集成层"]
        CS["LingoFuse-csharpAgent<br/>C#/.NET 集成层（本仓库）"]
    end

    ZIPC --> LF
    LF --> PAS
    LF --> CPP
    LF --> CS

    LT ==>|"生成绑定代码"| PAS
    LT ==>|"生成绑定代码"| CPP
    LT ==>|"生成绑定代码"| CS

    style LT fill:#922B21,stroke:#5A1A14,stroke-width:5px,color:#FFFFFF
    style CS fill:#1A5490,stroke:#0D2F52,stroke-width:4px,color:#FFFFFF
    style LF fill:#0D2F52,stroke:#000000,stroke-width:4px,color:#FFFFFF
```

**三层结构**：

- **底层（Core）**：`LingoFuse` 提供跨语言 RPC 通信；`zIPC` 提供共享内存 IPC 引擎
- **工程化引擎（Engine）**：`LingoFuse-Tools` 多语言接口自动化生成工具
- **同级集成层（Agents）**：Pascal（pasAgent）、C++（cppAgent）、C#/.NET（本仓库）

---

## 典型应用场景

### 场景 1：C# 工具被 AI 自动调用

将已有的 C# 业务函数注册为 LingoFuse Call API，AI Agent 即可通过自然语言调用。无需编写 MCP 服务器、无需搭 HTTP 服务。

### 场景 2：跨语言工具复用

一个用 C# 编写的定价引擎 / 仿真核心 / 批处理模块，可被 Python 数据科学家、Node.js 前端、Pascal 桌面应用同时调用——**声明一次，所有语言可用**。

### 场景 3：本地 / 私有 AI Agent

`llm_csharp_tool` + `llm_service` 组合可在完全离线的环境中运行 AI Agent。敏感数据不出内网，所有推理在本地完成。

### 场景 4：多语言团队的 API 契约治理

一个由 C#、Pascal、Python、Node.js 组成的多语言团队，通过 `LingoFuse-Tools` 统一管理 API 契约。**契约变更不再需要跨团队协调，改一处声明即可**。

---

## 文档索引

**`src/LingoFuse_LLM_Ecosystem_User_Guide.md`**：LingoFuse LLM 生态总览。

**`src/LingoFuse_LLM_Proxy_CLI_Guide.md`**：纯转发代理命令行手册。

**`src/LingoFuse_LLM_Proxy_Tool_CLI_Guide.md`**：LLM 工具桥（LTB）命令行手册。

**`src/LingoFuse_LLM_Service_CLI_guide.md`**：本地推理服务命令行手册。

**`src/LingoFuse_LLM_Proxy_Compatibility_Guide.md`**：250+ OpenAI 兼容后端清单。

**`src/NVIDIA-Nemotron-3-Nano-Omni-30B-A3B-Reasoning-UD-IQ4_XS.md`**：推荐模型下载与部署指南。

**`src/lingofuse/Bridge_User_Guide.md`**：HTTP 桥接网关使用指南。

---

## 版权与授权协议

本仓库的 C# 集成源码、适配层、示例与文档由老张及 LingoFuse 团队编写，按根目录 [`LICENSE`](LICENSE) 的 **MIT License** 发布（Copyright (c) 2026 老张）；再分发时保留版权声明与许可声明。

本仓库不随仓打包第三方源码、二进制库或模型权重。.NET SDK 与运行时、LingoFuse 原生库（MIT）及外部 LLM 服务/运行时均为独立依赖，适用各自许可；文档提到的第三方模型权重不包含在本仓库中，使用前请遵守模型发布方许可。

---

## 相关项目

**[LingoFuse](https://github.com/PassByYou888/LingoFuse)**：智能体时代的跨语言通讯底座。

**[zIPC](https://github.com/PassByYou888/zIPC)**：共享内存 + 消息队列 IPC 引擎。

**[LingoFuse-Tools](https://github.com/PassByYou888/LingoFuse-Tools)**：多语言接口自动化生成工具。

**[LingoFuse-pasAgent](https://github.com/PassByYou888/LingoFuse-pasAgent)**：Pascal 智能体技术体系（v2，纯文本）。

**[LingoFuse-pasAgent-v3](https://github.com/PassByYou888/LingoFuse-pasAgent-v3)**：Pascal 智能体技术体系（v3，多模态）。

**[LingoFuse-cppAgent](https://github.com/PassByYou888/LingoFuse-cppAgent)**：C++ 集成层。

---

**维护者**：PassByYou888

**反馈**：问题提 Issue

---

## 技术体系构成

按项目源码文件归类：

- 跨语言 RPC 与分布式体系（S07）

---

## 代码量统计

- 代码行（非空、非注释）：26,781 行
- 物理行：37,498 行
- 代码文件：78 个
- 语言构成：Python 21,142 行（78.9%）；C# 4,567 行（17.1%）；Shell/Bat/PS 1,072 行（4.0%）
- 统计口径：代码行为非空且非注释行，不统计二进制、窗体与工程描述文件。

---

## AI 重生成成本假设估算

> 说明：本仓库代码不一定是全部由 AI 生成，很多可能由人工编写；以下仅为“如果本项目全部代码由 AI 从零重新生成”的假设性估算，不代表实际发生费用。价格按 2026 年 12 月 API 标价（1 美元 ≈ 7.1 元人民币）；假设白天工作（不使用 DeepSeek 夜间空闲折扣），按统计学估算，平均每个项目会失败 3 次以上；这里按 3 次失败保守计算（1 次成功 + 3 次失败重试，共 4 次尝试），每轮尝试按源码 token 的输入 5 倍、输出 2 倍计算，不含缓存与 Batch 折扣。
>
> 所有项目都不是凭空造出来的，而是在反反复复的失败、跌倒与重试中不断尝试做出来的，这也是 AI 智能体开发项目的常态。在智能体与 AI 时代普及之前，作者经常推翻自己的设计与架构；每一次推翻都是一次进步，每一次推翻也都是从头再来。大家可以从 ZServer4D，以及从 ZNet 到 ZNetV2 等项目的演进中看到这种蛛丝马迹。

- 源码规模：约 433,916 tokens（按 3.34 字符/token 抽样换算）
- 假设 token 消耗：输入约 8,678,320 tokens、输出约 3,471,328 tokens
- DeepSeek（deepseek-v4-pro 白天价）：约 ¥172（$24.20）
- Claude（Claude Sonnet 5.5/5.6）：约 ¥370（$52.07）
- GPT（GPT-6.2 Sol）：约 ¥370（$52.07）

---

## 关于作者

**老张（QQ: 600585）** — 独立开发者（PassByYou888），长期维护 Z 系开源项目。项目与反馈：<https://github.com/PassByYou888>。
