using System.Text.Json;

namespace Mitel.AgentIntegration.Sdk;

public sealed partial class AgentClient
{
    public event EventHandler? OnApplicationClosed;
    public event EventHandler? OnApplicationReadyForInitialization;
    public event EventHandler<AgentEventArgs<Call>>? OnCallEvent;
    public event EventHandler<AgentEventArgs<Email>>? OnEmailEvent;
    public event EventHandler<AgentEventArgs<SMS>>? OnSMSEvent;
    public event EventHandler<AgentEventArgs<OpenMedia>>? OnOpenMediaEvent;
    public event EventHandler<AgentEventArgs<bool>>? OnRegistrationStatus;
    public event EventHandler? OnUserLogin;
    public event EventHandler<DispatchEventArgs<DispatchPersonalCall>>? OnDispatchPersonalCallEvent;
    public event EventHandler<DispatchEventArgs<DispatchCommonHoldCall>>? OnDispatchCommonHoldCallEvent;
    public event EventHandler<DispatchEventArgs<DispatchVoiceCall>>? OnDispatchVoiceCallEvent;
    public event EventHandler<DispatchEventArgs<DispatchEmail>>? OnDispatchEmailEvent;
    public event EventHandler<DispatchEventArgs<DispatchSMS>>? OnDispatchSMSEvent;
    public event EventHandler<DispatchEventArgs<DispatchCampaignCall>>? OnDispatchCampaignCallEvent;
    public event EventHandler<AgentEventArgs<UserInformation>>? OnUserStatusUpdate;
    public event EventHandler<AgentEventArgs<Chat>>? OnChatEvent;
    public event EventHandler<AgentEventArgs<RealTimeInformation>>? OnRealTimeInformationUpdate;
    public event EventHandler<BridgeEventErrorEventArgs>? BridgeEventError;

    private void PublishTypedEvent(AgentIntegrationEventArgs args)
    {
        try
        {
            switch (args.EventName)
            {
                case "OnApplicationClosed":
                    OnApplicationClosed?.Invoke(this, EventArgs.Empty);
                    break;
                case "OnApplicationReadyForInitialization":
                    OnApplicationReadyForInitialization?.Invoke(this, EventArgs.Empty);
                    break;
                case "OnCallEvent":
                    PublishSingle(args, OnCallEvent);
                    break;
                case "OnEmailEvent":
                    PublishSingle(args, OnEmailEvent);
                    break;
                case "OnSMSEvent":
                    PublishSingle(args, OnSMSEvent);
                    break;
                case "OnOpenMediaEvent":
                    PublishSingle(args, OnOpenMediaEvent);
                    break;
                case "OnRegistrationStatus":
                    PublishSingle(args, OnRegistrationStatus);
                    break;
                case "OnUserLogin":
                    OnUserLogin?.Invoke(this, EventArgs.Empty);
                    break;
                case "OnDispatchPersonalCallEvent":
                    PublishDispatch(args, OnDispatchPersonalCallEvent);
                    break;
                case "OnDispatchCommonHoldCallEvent":
                    PublishDispatch(args, OnDispatchCommonHoldCallEvent);
                    break;
                case "OnDispatchVoiceCallEvent":
                    PublishDispatch(args, OnDispatchVoiceCallEvent);
                    break;
                case "OnDispatchEmailEvent":
                    PublishDispatch(args, OnDispatchEmailEvent);
                    break;
                case "OnDispatchSMSEvent":
                    PublishDispatch(args, OnDispatchSMSEvent);
                    break;
                case "OnDispatchCampaignCallEvent":
                    PublishDispatch(args, OnDispatchCampaignCallEvent);
                    break;
                case "OnUserStatusUpdate":
                    PublishSingle(args, OnUserStatusUpdate);
                    break;
                case "OnChatEvent":
                    PublishSingle(args, OnChatEvent);
                    break;
                case "OnRealTimeInformationUpdate":
                    PublishSingle(args, OnRealTimeInformationUpdate);
                    break;
                case "$BridgeEventError":
                    PublishBridgeEventError(args);
                    break;
            }
        }
        catch (Exception ex)
        {
            EventHandlerException?.Invoke(this, ex);
        }
    }

    private void PublishSingle<T>(AgentIntegrationEventArgs raw, EventHandler<AgentEventArgs<T>>? handler)
    {
        if (handler == null || raw.Args.Count == 0)
        {
            return;
        }

        var value = DeserializeEventArg<T>(raw.Args[0]);
        handler(this, new AgentEventArgs<T>(raw.EventName, value, raw.Args));
    }

    private void PublishDispatch<T>(AgentIntegrationEventArgs raw, EventHandler<DispatchEventArgs<T>>? handler)
    {
        if (handler == null || raw.Args.Count == 0)
        {
            return;
        }

        var value = DeserializeEventArg<T>(raw.Args[0]);
        var updateType = raw.Args.Count > 1
            ? DeserializeUpdateType(raw.Args[1])
            : null;

        handler(this, new DispatchEventArgs<T>(raw.EventName, value, updateType, raw.Args));
    }

    private void PublishBridgeEventError(AgentIntegrationEventArgs raw)
    {
        if (BridgeEventError == null || raw.Args.Count == 0)
        {
            return;
        }

        var error = DeserializeEventArg<BridgeEventError>(raw.Args[0]);
        BridgeEventError(this, new BridgeEventErrorEventArgs(error?.Event, error?.Error, error?.ErrorType, raw.Args));
    }

    private static T? DeserializeEventArg<T>(JsonElement element)
    {
        if (typeof(T) == typeof(string))
        {
            return (T?)(object?)element.GetString();
        }

        if (typeof(T) == typeof(bool))
        {
            return (T)(object)element.GetBoolean();
        }

        return element.Deserialize<T>(ProtocolJson.Options);
    }

    private static UpdateType? DeserializeUpdateType(JsonElement element)
    {
        return element.Deserialize<UpdateType>(ProtocolJson.Options);
    }
}

public sealed class AgentEventArgs<T> : EventArgs
{
    public AgentEventArgs(string eventName, T? value, IReadOnlyList<JsonElement> rawArgs)
    {
        EventName = eventName;
        Value = value;
        RawArgs = rawArgs;
    }

    public string EventName { get; }
    public T? Value { get; }
    public IReadOnlyList<JsonElement> RawArgs { get; }
}

public sealed class DispatchEventArgs<T> : EventArgs
{
    public DispatchEventArgs(string eventName, T? value, UpdateType? updateType, IReadOnlyList<JsonElement> rawArgs)
    {
        EventName = eventName;
        Value = value;
        UpdateType = updateType;
        RawArgs = rawArgs;
    }

    public string EventName { get; }
    public T? Value { get; }
    public UpdateType? UpdateType { get; }
    public IReadOnlyList<JsonElement> RawArgs { get; }
}

public sealed class BridgeEventErrorEventArgs : EventArgs
{
    public BridgeEventErrorEventArgs(string? eventName, string? error, string? errorType, IReadOnlyList<JsonElement> rawArgs)
    {
        EventName = eventName;
        Error = error;
        ErrorType = errorType;
        RawArgs = rawArgs;
    }

    public string? EventName { get; }
    public string? Error { get; }
    public string? ErrorType { get; }
    public IReadOnlyList<JsonElement> RawArgs { get; }
}

internal sealed class BridgeEventError
{
    public string? Event { get; set; }
    public string? Error { get; set; }
    public string? ErrorType { get; set; }
}
