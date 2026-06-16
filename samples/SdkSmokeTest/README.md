# SdkSmokeTest

This console app verifies that the .NET 9 SDK can start the x86 bridge and communicate with the installed Mitel Agent application.

## Build

From the solution root:

```powershell
dotnet build .\MitelAgentIntegrationBridge.sln
```

## Run

Connection-only test:

```powershell
.\samples\SdkSmokeTest\bin\Debug\net9.0\SdkSmokeTest.exe --connect-only
```

Interactive event test:

```powershell
.\samples\SdkSmokeTest\bin\Debug\net9.0\SdkSmokeTest.exe
```

Automated outgoing call test:

```powershell
.\samples\SdkSmokeTest\bin\Debug\net9.0\SdkSmokeTest.exe --auto-call
```

`--auto-call` calls `0890510`, waits eight seconds, then calls `HangupActiveCallAsync()`.

## What To Watch

The sample prints both typed events and raw events:

```text
OnCallEvent: id=30004038 number=0890510 state=Dialing
Raw event: OnCallEvent (1 args)
```

The typed events are what application code should normally use. Raw events are helpful when comparing the SDK model with the legacy payload.

## Auto-answer Example

The sample demonstrates enum-based incoming-call detection:

```csharp
if (call is { Incoming: true, CanAnswer: true, State: SessionState.Offered })
{
    await agent.AnswerCallAsync(call.ID);
}
```

`StateDescription` is display text such as `Ringing`; use `State` for logic.
