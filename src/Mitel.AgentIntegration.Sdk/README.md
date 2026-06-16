# Mitel.AgentIntegration.Sdk

`Mitel.AgentIntegration.Sdk` is the .NET 9 client library for controlling and observing the Mitel Agent application from a 64-bit process.

## Basic Lifecycle

```csharp
using Mitel.AgentIntegration.Sdk;

await using var agent = new AgentClient(new AgentClientOptions
{
    BridgeExecutablePath = @"C:\Path\To\Mitel.AgentIntegration.Bridge.Net48.exe",
    AgentBinPath = @"C:\Program Files (x86)\Mitel\MiCC Enterprise\Applications\Bin"
});

await agent.ConnectAsync();
await agent.InitializeAsync();

// Use the SDK.

await agent.UninitializeAsync();
```

`ConnectAsync()` starts the x86 bridge process and opens the named pipe. `InitializeAsync()` connects the bridge to the running Mitel Agent application.

## Deployment

Your .NET 9 app needs:

- `Mitel.AgentIntegration.Sdk.dll`
- `Mitel.AgentIntegration.Bridge.Net48.exe`
- `Mitel.AgentIntegration.Bridge.Net48.exe.config`

The bridge can be placed beside your application, or you can set `AgentClientOptions.BridgeExecutablePath`.

The bridge loads Mitel assemblies from `AgentClientOptions.AgentBinPath`, which defaults to:

```text
C:\Program Files (x86)\Mitel\MiCC Enterprise\Applications\Bin
```

## Typed Events

Prefer typed events for application logic:

```csharp
agent.OnCallEvent += async (_, e) =>
{
    var call = e.Value;
    if (call is { Incoming: true, CanAnswer: true, State: SessionState.Offered })
    {
        var answered = await agent.AnswerCallAsync(call.ID);
        Console.WriteLine($"Answered {call.ID}: {answered}");
    }
};
```

Available typed events include:

- `OnApplicationClosed`
- `OnApplicationReadyForInitialization`
- `OnCallEvent`
- `OnEmailEvent`
- `OnSMSEvent`
- `OnOpenMediaEvent`
- `OnRegistrationStatus`
- `OnUserLogin`
- `OnDispatchPersonalCallEvent`
- `OnDispatchCommonHoldCallEvent`
- `OnDispatchVoiceCallEvent`
- `OnDispatchEmailEvent`
- `OnDispatchSMSEvent`
- `OnDispatchCampaignCallEvent`
- `OnUserStatusUpdate`
- `OnChatEvent`
- `OnRealTimeInformationUpdate`
- `BridgeEventError`

The raw diagnostic event remains available:

```csharp
agent.EventReceived += (_, e) =>
{
    Console.WriteLine($"Raw event: {e.EventName}");
};
```

## Enums

Use SDK enums instead of strings:

```csharp
if (call.State == SessionState.Connected &&
    call.Type == CallType.Outgoing &&
    call.RecordingState == CallRecordingState.Recording)
{
    // ...
}
```

Known enums:

- `SessionState`
- `CallType`
- `CallRecordingState`
- `MediaType`
- `UpdateType`

Unknown or unrecognized values deserialize to the enum default. Keep `StateDescription` around for display text.

## Call Control Examples

Make and hang up a call:

```csharp
var ok = await agent.MakeCallAsync("0890510");
await Task.Delay(TimeSpan.FromSeconds(8));
await agent.HangupActiveCallAsync();
```

Answer an incoming call:

```csharp
agent.OnCallEvent += async (_, e) =>
{
    var call = e.Value;
    if (call is { Incoming: true, CanAnswer: true, State: SessionState.Offered })
    {
        await agent.AnswerCallAsync(call.ID);
    }
};
```

Set ready state:

```csharp
await agent.SetReadyStatusAsync(true);
await agent.SetEmailReadyStatusAsync(true);
await agent.SetChatReadyStatusAsync(true);
```

## Extending the SDK

For a missing method, first use the generic escape hatch:

```csharp
var ok = await agent.InvokeAsync<bool>("MethodName", arg1, arg2);
```

Then add a typed wrapper in `AgentClient.Wrappers.cs`:

```csharp
public Task<bool> MethodNameAsync(string value, CancellationToken cancellationToken = default) =>
    InvokeRequiredBoolAsync("MethodName", cancellationToken, value);
```

The bridge resolves overloads by method name and argument count, then converts primitive values to the target parameter types.

## Troubleshooting

- `CanInitializeAsync()` is false: make sure the Mitel Agent application is running.
- Events arrive in `EventReceived` but typed events throw: check `EventHandlerException`.
- Bridge event serialization errors arrive through `BridgeEventError`.
- Date values such as `0001-01-01T00:00:00` are treated as `null`.
- If Mitel adds a new enum label, the tolerant converter avoids crashing, but you should add the new enum member when you see it.
