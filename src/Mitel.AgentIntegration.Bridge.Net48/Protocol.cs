using System.Collections.Generic;

namespace Mitel.AgentIntegration.Bridge.Net48
{
    internal sealed class RpcRequest
    {
        public long Id { get; set; }
        public string Method { get; set; }
        public object[] Args { get; set; }
    }

    internal sealed class RpcResponse
    {
        public long Id { get; set; }
        public bool Success { get; set; }
        public object Result { get; set; }
        public string Error { get; set; }
        public string ErrorType { get; set; }
    }

    internal sealed class RpcEvent
    {
        public string Event { get; set; }
        public object[] Args { get; set; }
    }

    internal sealed class BridgeObject
    {
        public string Type { get; set; }
        public Dictionary<string, object> Properties { get; set; }
    }
}
