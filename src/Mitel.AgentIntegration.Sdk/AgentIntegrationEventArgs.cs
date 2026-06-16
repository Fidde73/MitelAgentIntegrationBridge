using System.Text.Json;

namespace Mitel.AgentIntegration.Sdk;

public sealed class AgentIntegrationEventArgs : EventArgs
{
    public AgentIntegrationEventArgs(string eventName, IReadOnlyList<JsonElement> args)
    {
        EventName = eventName;
        Args = args;
    }

    public string EventName { get; }

    public IReadOnlyList<JsonElement> Args { get; }

    public T? GetArg<T>(int index)
    {
        if (index < 0 || index >= Args.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return Args[index].Deserialize<T>(ProtocolJson.Options);
    }
}
