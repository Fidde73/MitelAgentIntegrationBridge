using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mitel.AgentIntegration.Sdk;

internal sealed class RpcRequest
{
    public long Id { get; set; }
    public string Method { get; set; } = "";
    public object?[] Args { get; set; } = [];
}

internal sealed class RpcResponse
{
    public long Id { get; set; }
    public bool Success { get; set; }
    public JsonElement Result { get; set; }
    public string? Error { get; set; }
    public string? ErrorType { get; set; }
}

internal sealed class RpcEvent
{
    public string Event { get; set; } = "";
    public JsonElement[] Args { get; set; } = [];
}

internal static class ProtocolJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}
