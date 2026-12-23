using System;
using System.Text.Json.Nodes;

using LingoFuse;

namespace ZAgentHub;

/// <summary>
/// C# client for the unified Z-AgentHub LingoFuse protocol.
/// Default endpoint: ipc:z_agenthub; target app: ZAgentHub.
/// </summary>
public sealed class HubClient : IDisposable
{
    private readonly string _endpoint;
    private readonly string _appName;
    private readonly ulong _timeoutMs;
    private readonly string _token;
    private bool _connected;

    public HubClient(
        string endpoint = "ipc:z_agenthub",
        string appName = "ZAgentHub",
        ulong timeoutMs = 10000,
        string token = "")
    {
        _endpoint = string.IsNullOrWhiteSpace(endpoint) ? "ipc:z_agenthub" : endpoint.Trim();
        _appName = string.IsNullOrWhiteSpace(appName) ? "ZAgentHub" : appName.Trim();
        _timeoutMs = timeoutMs == 0 ? 10000 : timeoutMs;
        _token = token ?? "";
    }

    public string Endpoint => _endpoint;
    public string AppName => _appName;
    public ulong TimeoutMs => _timeoutMs;
    public bool Connected => _connected;

    public void Connect()
    {
        if (_connected)
        {
            return;
        }
        try
        {
            Framework.ResetPrepare();
            Framework.SetOption("Wait_Connection_ReadyOk", "True");
            Framework.SetOption("Overlap_Connection", "True");
            int tag = Framework.PrepareClient(_endpoint, null);
            if (tag == -1)
            {
                throw new HubClientException($"LF_PrepareClient failed for endpoint {_endpoint}");
            }
            int ready = Framework.PrepareDone();
            if (ready != 1)
            {
                throw new HubClientException($"LF_PrepareDone returned {ready} for endpoint {_endpoint}");
            }
            _connected = true;
        }
        catch
        {
            Close();
            throw;
        }
    }

    public void Close()
    {
        if (_connected)
        {
            _connected = false;
            try { Framework.ExitMainThread(); } catch { }
            try { Framework.Shutdown(); } catch { }
        }
    }

    public void Dispose()
    {
        Close();
    }

    public JsonNode Call(string apiName, JsonObject? payload = null)
    {
        if (!_connected)
        {
            Connect();
        }

        var request = payload?.DeepClone().AsObject() ?? new JsonObject();
        if (!string.IsNullOrEmpty(_token) && !request.ContainsKey("token"))
        {
            request["token"] = _token;
        }

        try
        {
            using var param = new DataHandle(apiName);
            LfIo.WriteJson(param, request);
            using var result = Framework.Call(_appName, param, _timeoutMs);
            if (result.Size == 0)
            {
                throw new HubClientException(
                    $"API {apiName} timed out or target unreachable");
            }
            string text = LfIo.ReadString(result);
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new HubClientException($"API {apiName} returned an empty payload");
            }
            return JsonNode.Parse(text)
                ?? throw new HubClientException($"API {apiName} returned a null JSON value");
        }
        catch (HubClientException)
        {
            throw;
        }
        catch (Exception exc)
        {
            throw new HubClientException($"call({apiName}) failed: {exc.Message}", exc);
        }
    }

    public JsonNode Request(string apiName, JsonObject? payload = null)
    {
        JsonNode response = Call(apiName, payload);
        if (response is not JsonObject obj)
        {
            throw new HubClientException($"API {apiName} returned a non-object response");
        }
        if (obj["ok"] is JsonValue okValue && okValue.TryGetValue<bool>(out bool ok) && !ok)
        {
            string message = obj["error"]?.GetValue<string>() ?? $"API {apiName} failed";
            throw new HubClientException(message);
        }
        return obj["data"] ?? obj;
    }

    public JsonObject ServiceInfo()
    {
        return Request("service_info").AsObject()
            ?? throw new HubClientException("service_info returned no object");
    }

    public JsonObject Health()
    {
        return Request("health").AsObject()
            ?? throw new HubClientException("health returned no object");
    }

    public JsonObject Manifest()
    {
        return Request("manifest").AsObject()
            ?? throw new HubClientException("manifest returned no object");
    }

    public JsonObject Tools()
    {
        return Request("tools").AsObject()
            ?? throw new HubClientException("tools returned no object");
    }

    public JsonObject CreateSession(string title = "", string agent = "default")
    {
        var payload = new JsonObject
        {
            ["title"] = title,
            ["agent"] = string.IsNullOrWhiteSpace(agent) ? "default" : agent,
        };
        JsonNode data = Request("create_session", payload);
        return data["session"]?.AsObject()
            ?? throw new HubClientException("create_session returned no session object");
    }

    public JsonObject ListSessions(int limit = 100)
    {
        var payload = new JsonObject();
        if (limit > 0)
        {
            payload["limit"] = limit;
        }
        return Request("list_sessions", payload).AsObject()
            ?? throw new HubClientException("list_sessions returned no object");
    }

    public JsonObject GetSession(string sessionId)
    {
        var payload = new JsonObject { ["session_id"] = sessionId };
        JsonNode data = Request("get_session", payload);
        return data["session"]?.AsObject()
            ?? throw new HubClientException("get_session returned no session object");
    }

    public JsonObject DeleteSession(string sessionId)
    {
        var payload = new JsonObject { ["session_id"] = sessionId };
        return Request("delete_session", payload).AsObject()
            ?? new JsonObject();
    }

    public JsonObject Chat(
        string message,
        string sessionId = "",
        string agent = "",
        bool wait = true)
    {
        var payload = new JsonObject
        {
            ["message"] = message,
            ["wait"] = wait,
        };
        if (!string.IsNullOrEmpty(sessionId))
        {
            payload["session_id"] = sessionId;
        }
        if (!string.IsNullOrEmpty(agent))
        {
            payload["agent"] = agent;
        }
        return Request("chat", payload).AsObject()
            ?? throw new HubClientException("chat returned no object");
    }
}

public sealed class HubClientException : Exception
{
    public HubClientException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}