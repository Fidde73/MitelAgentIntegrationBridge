# Mitel AgentIntegration Bridge and .NET 9 SDK

This solution lets a 64-bit .NET 9 application use the Mitel MiContact Center `AgentIntegration.dll` API, which is installed with the 32-bit Agent application.

The SDK does not load the legacy DLL into your .NET 9 process. Instead, it starts a small x86 .NET Framework 4.8 bridge process and communicates with it over a local named pipe.

## Projects

- `src/Mitel.AgentIntegration.Bridge.Net48` - x86 .NET Framework 4.8 helper that loads Mitel `AgentIntegration.dll`.
- `src/Mitel.AgentIntegration.Sdk` - .NET 9 client SDK for your application.
- `samples/SdkSmokeTest` - console app for validating connection, events, call control, and auto-answer logic.

## Prerequisites

- Windows.
- .NET SDK 9.
- .NET Framework 4.8 developer targeting pack.
- Mitel MiContact Center Agent installed.
- The Agent application must be installed at, or configured from:

```text
C:\Program Files (x86)\Mitel\MiCC Enterprise\Applications\Bin
```

- The Mitel user must have the `Use Integration Interface` privilege.
- The Agent application must be running for `InitializeAsync()` and call-control operations.

## Build

From this folder:

```powershell
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = '1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
dotnet build .\MitelAgentIntegrationBridge.sln
```

If the `net48` project does not build through `dotnet build`, use Visual Studio 2022 or MSBuild:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' .\MitelAgentIntegrationBridge.sln /p:Configuration=Debug
```

## Quick Start

Reference `Mitel.AgentIntegration.Sdk` from your .NET 9 application and make sure `Mitel.AgentIntegration.Bridge.Net48.exe` is deployed with your app, or pass its path explicitly:

```csharp
using Mitel.AgentIntegration.Sdk;

await using var agent = new AgentClient(new AgentClientOptions
{
    BridgeExecutablePath = @"C:\Path\To\Mitel.AgentIntegration.Bridge.Net48.exe"
});

await agent.ConnectAsync();
await agent.InitializeAsync();

var user = await agent.GetUserInformationAsync();
Console.WriteLine($"{user?.LoginID} {user?.UserName}");

await agent.UninitializeAsync();
```

## Typed Events

The SDK exposes events matching the legacy API names:

```csharp
agent.OnCallEvent += async (_, e) =>
{
    var call = e.Value;
    if (call is { Incoming: true, CanAnswer: true, State: SessionState.Offered })
    {
        await agent.AnswerCallAsync(call.ID);
    }
};

agent.OnUserStatusUpdate += (_, e) =>
{
    Console.WriteLine($"{e.Value?.LoginID} ready={e.Value?.ReadyStatus}");
};
```

Raw events are also available for diagnostics:

```csharp
agent.EventReceived += (_, e) =>
{
    Console.WriteLine($"{e.EventName}: {e.Args.Count} args");
};
```

## Common Call Control

```csharp
await agent.MakeCallAsync("0890510");
await agent.HangupActiveCallAsync();
```

```csharp
agent.OnCallEvent += (_, e) =>
{
    var call = e.Value;
    Console.WriteLine($"{call?.ID} {call?.Type} {call?.State} {call?.StateDescription}");
};
```

## Enums

The SDK maps known legacy values to enums so application code does not have to compare strings:

- `SessionState`
- `CallType`
- `CallRecordingState`
- `MediaType`
- `UpdateType`

The enum converter is tolerant of Mitel labels such as `On Hold`, `Force Clearing`, `Email/SMS Offered`, and `Attendant Recall`.

## Generic Invoke Escape Hatch

If Mitel exposes a method that is not wrapped yet, call it by name:

```csharp
var ok = await agent.InvokeAsync<bool>("SomeVendorMethod", arg1, arg2);
```

Use this sparingly in production code. Once a method is stable, add a typed wrapper in `AgentClient.Wrappers.cs`.

## Smoke Test

Run a connection-only test:

```powershell
.\samples\SdkSmokeTest\bin\Debug\net9.0\SdkSmokeTest.exe --connect-only
```

Run an automated outgoing call test:

```powershell
.\samples\SdkSmokeTest\bin\Debug\net9.0\SdkSmokeTest.exe --auto-call
```

The auto-call flow calls `0890510`, waits, and then calls `HangupActiveCallAsync()`.

## More Documentation

- SDK usage: `src/Mitel.AgentIntegration.Sdk/README.md`
- Bridge internals: `src/Mitel.AgentIntegration.Bridge.Net48/README.md`
- Smoke test: `samples/SdkSmokeTest/README.md`
