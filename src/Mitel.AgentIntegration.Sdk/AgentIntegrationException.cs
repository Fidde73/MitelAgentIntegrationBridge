namespace Mitel.AgentIntegration.Sdk;

public sealed class AgentIntegrationException : Exception
{
    public AgentIntegrationException(string message, string? remoteType = null)
        : base(message)
    {
        RemoteType = remoteType;
    }

    public string? RemoteType { get; }
}
