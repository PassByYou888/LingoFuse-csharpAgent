using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

using ZAgentHub;

namespace HubProbe;

internal static class Program
{
    private sealed class Options
    {
        public string Endpoint = Environment.GetEnvironmentVariable("Z_AGENTHUB_ENDPOINT") ?? "ipc:z_agenthub";
        public string AppName = Environment.GetEnvironmentVariable("Z_AGENTHUB_APP") ?? "ZAgentHub";
        public string Token = Environment.GetEnvironmentVariable("Z_AGENTHUB_TOKEN") ?? "";
        public string SessionId = Environment.GetEnvironmentVariable("Z_AGENTHUB_SESSION") ?? "";
        public string Title = "csharp-agent probe";
        public string Chat = "";
        public ulong TimeoutMs = 10000;
        public bool KeepSession;
    }

    private static Options ParseArgs(string[] args)
    {
        var opts = new Options();
        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            string Next()
            {
                if (i + 1 >= args.Length)
                {
                    throw new HubClientException($"missing value for {arg}");
                }
                return args[++i];
            }
            switch (arg)
            {
                case "--endpoint": opts.Endpoint = Next(); break;
                case "--app": opts.AppName = Next(); break;
                case "--token": opts.Token = Next(); break;
                case "--timeout": opts.TimeoutMs = ulong.Parse(Next()); break;
                case "--session": opts.SessionId = Next(); break;
                case "--title": opts.Title = Next(); break;
                case "--chat": opts.Chat = Next(); break;
                case "--keep-session": opts.KeepSession = true; break;
                case "--help":
                case "-h":
                    Console.Error.WriteLine(
                        "Usage: z_agenthub_probe [--endpoint ADDR] [--app APP] [--token TOKEN]\n" +
                        "  [--timeout MS] [--session ID] [--title TEXT] [--keep-session] [--chat MESSAGE]");
                    Environment.Exit(0);
                    break;
                default:
                    throw new HubClientException($"unknown argument: {arg}");
            }
        }
        return opts;
    }

    private static int ToolCount(JsonObject tools)
    {
        return tools["tools"] is JsonArray array ? array.Count : 0;
    }

    private static int Main(string[] args)
    {
        try
        {
            Options opts = ParseArgs(args);
            using var client = new HubClient(opts.Endpoint, opts.AppName, opts.TimeoutMs, opts.Token);
            client.Connect();

            JsonObject info = client.ServiceInfo();
            JsonObject health = client.Health();
            JsonObject manifest = client.Manifest();
            JsonObject tools = client.Tools();

            bool createdHere = false;
            string sessionId = opts.SessionId;
            if (string.IsNullOrEmpty(sessionId))
            {
                JsonObject created = client.CreateSession(opts.Title, "default");
                sessionId = created["id"]?.GetValue<string>() ?? "";
                createdHere = true;
            }
            if (string.IsNullOrEmpty(sessionId))
            {
                throw new HubClientException("no session id available");
            }

            JsonObject session = client.GetSession(sessionId);
            JsonObject listed = client.ListSessions(100);

            int listCount = listed["count"]?.GetValue<int>() ?? 0;
            bool listContains = false;
            if (listed["sessions"] is JsonArray sessions)
            {
                if (!listed.ContainsKey("count"))
                {
                    listCount = sessions.Count;
                }
                foreach (JsonNode? item in sessions)
                {
                    if (item is JsonObject obj &&
                        string.Equals(obj["id"]?.GetValue<string>(), sessionId, StringComparison.Ordinal))
                    {
                        listContains = true;
                        break;
                    }
                }
            }

            var result = new JsonObject
            {
                ["language"] = "csharp",
                ["client"] = "LingoFuse-csharpAgent",
                ["endpoint"] = opts.Endpoint,
                ["app"] = opts.AppName,
                ["service"] = info["name"]?.GetValue<string>() ?? "",
                ["version"] = info["version"]?.GetValue<string>() ?? "",
                ["app_name"] = info["app_name"]?.GetValue<string>() ?? "",
                ["apis_count"] = info["apis"] is JsonArray apis ? apis.Count : 0,
                ["health_ok"] = health["ok"]?.GetValue<bool>() ?? false,
                ["manifest_kind"] = manifest["kind"]?.GetValue<string>() ?? "",
                ["tools_count"] = ToolCount(tools),
                ["session_id"] = sessionId,
                ["session_title"] = session["title"]?.GetValue<string>() ?? "",
                ["session_ok"] = string.Equals(session["id"]?.GetValue<string>(), sessionId, StringComparison.Ordinal),
                ["list_count"] = listCount,
                ["list_contains_session"] = listContains,
                ["roundtrip"] = true,
            };

            if (!string.IsNullOrEmpty(opts.Chat))
            {
                try
                {
                    JsonObject chat = client.Chat(opts.Chat, sessionId);
                    string taskId = chat["task_id"]?.GetValue<string>() ?? "";
                    string answer = "";
                    if (chat["task"] is JsonObject task)
                    {
                        if (string.IsNullOrEmpty(taskId))
                        {
                            taskId = task["id"]?.GetValue<string>() ?? "";
                        }
                        if (task["result"] is JsonObject taskResult)
                        {
                            answer = taskResult["answer"]?.GetValue<string>() ?? "";
                        }
                        if (string.IsNullOrEmpty(answer))
                        {
                            answer = task["answer"]?.GetValue<string>() ?? "";
                        }
                    }
                    result["chat_ok"] = true;
                    result["chat_task_id"] = taskId;
                    result["chat_answer"] = answer;
                }
                catch (Exception exc)
                {
                    result["chat_ok"] = false;
                    result["chat_error"] = exc.Message;
                }
            }

            if (createdHere && !opts.KeepSession)
            {
                client.DeleteSession(sessionId);
                result["session_deleted"] = true;
            }

            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = false,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            Console.WriteLine(result.ToJsonString(jsonOptions));
            client.Close();
            return 0;
        }
        catch (Exception exc)
        {
            Console.Error.WriteLine($"[csharp-agent probe] ERROR: {exc.Message}");
            return 1;
        }
    }
}