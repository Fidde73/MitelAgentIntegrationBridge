# Mitel.AgentIntegration.Bridge.Net48

This project is the x86 .NET Framework 4.8 bridge process used by the .NET 9 SDK.

## Responsibility

The bridge:

- Runs as a 32-bit process.
- Loads Mitel `AgentIntegration.dll`.
- Creates `Solidus.AgentIntegration.AgentClient`.
- Invokes legacy API methods requested by the SDK.
- Subscribes to Mitel events and forwards them over a local named pipe as JSON.

## Why It Exists

The Mitel API is installed with a 32-bit .NET Framework application. A 64-bit .NET 9 process should not load that API directly. Running it out-of-process keeps the architecture boundary explicit and avoids bitness/runtime conflicts.

## Startup Arguments

The SDK starts the bridge automatically, but it can also be launched manually:

```powershell
.\Mitel.AgentIntegration.Bridge.Net48.exe --pipe my-pipe-name --agent-bin "C:\Program Files (x86)\Mitel\MiCC Enterprise\Applications\Bin"
```

Arguments:

- `--pipe` - named pipe name used for SDK communication.
- `--agent-bin` - folder containing `AgentIntegration.dll` and its dependencies.

## Event Serialization

Mitel event objects can contain nested and cyclic object graphs. The bridge normalizes event payloads into plain JSON with:

- primitive values preserved
- enums serialized as strings
- `DateTime` values serialized with round-trip format
- recursion depth limits
- cycle detection

If an event cannot be serialized, the bridge emits `$BridgeEventError` instead of allowing the Mitel event callback to fail.

## Changing The Bridge

Keep bridge changes conservative:

- Avoid referencing .NET 9-only APIs.
- Keep `PlatformTarget` as `x86`.
- Keep request/response DTOs compatible with the SDK protocol.
- Do not load Mitel assemblies from arbitrary folders unless the caller explicitly sets `--agent-bin`.
