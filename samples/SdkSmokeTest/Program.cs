using Mitel.AgentIntegration.Sdk;
using System.Text.Json;

var connectOnly = args.Any(a => string.Equals(a, "--connect-only", StringComparison.OrdinalIgnoreCase));
var autoCall = args.Any(a => string.Equals(a, "--auto-call", StringComparison.OrdinalIgnoreCase));
var bridgePathArg = args.FirstOrDefault(a =>
    !string.Equals(a, "--connect-only", StringComparison.OrdinalIgnoreCase) &&
    !string.Equals(a, "--auto-call", StringComparison.OrdinalIgnoreCase));
var bridgePath = bridgePathArg is { Length: > 0 }
    ? bridgePathArg
    : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "Mitel.AgentIntegration.Bridge.Net48", "bin", "Debug", "net48", "Mitel.AgentIntegration.Bridge.Net48.exe"));

await using var agent = new AgentClient(new AgentClientOptions
{
    BridgeExecutablePath = bridgePath
});

agent.EventReceived += (_, e) =>
{
    Console.WriteLine($"Raw event: {e.EventName} ({e.Args.Count} args)");
    for (var i = 0; i < e.Args.Count; i++)
    {
        Console.WriteLine($"  Arg {i}: {JsonSerializer.Serialize(e.Args[i], new JsonSerializerOptions { WriteIndented = false })}");
    }
};

agent.OnUserStatusUpdate += (_, e) =>
{
    Console.WriteLine($"OnUserStatusUpdate: {e.Value?.LoginID} ready={e.Value?.ReadyStatus}");
};

agent.OnChatEvent += (_, e) =>
{
    Console.WriteLine($"OnChatEvent: id={e.Value?.ID} number={e.Value?.PhoneNumber} state={e.Value?.StateDescription}");
};

agent.OnCallEvent += (_, e) =>
{
    Console.WriteLine($"OnCallEvent: id={e.Value?.ID} number={e.Value?.PhoneNumber} state={e.Value?.StateDescription}");
    var call = e.Value;
    if (call is { Incoming: true, CanAnswer: true, State: SessionState.Offered })
    {
        _ = Task.Run(async () =>
        {
            try
            {
                var ok = await agent.AnswerCallAsync(call.ID);
                Console.WriteLine($"AnswerCall({call.ID}): {ok}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Answer failed: {ex}");
            }
        });
    }
};

agent.OnRegistrationStatus += (_, e) =>
{
    Console.WriteLine($"OnRegistrationStatus: registered={e.Value}");
};

agent.BridgeEventError += (_, e) =>
{
    Console.WriteLine($"Bridge event error in {e.EventName}: {e.ErrorType}: {e.Error}");
};

agent.EventHandlerException += (_, ex) =>
{
    Console.WriteLine($"Event handler error: {ex.GetType().FullName}: {ex.Message}");
};

Console.WriteLine("Connecting to 32-bit Mitel bridge...");
await agent.ConnectAsync();
Console.WriteLine("Bridge pipe connected.");

if (connectOnly)
{
    return;
}

Console.WriteLine($"CanInitialize: {await agent.CanInitializeAsync()}");
Console.WriteLine($"IsBSARunning: {await agent.IsBSARunningAsync()}");

if (await agent.CanInitializeAsync())
{
    Console.WriteLine($"Initialize: {await agent.InitializeAsync()}");
    var user = await agent.GetUserInformationAsync();
    Console.WriteLine($"User: {user?.LoginID} {user?.UserName}");

}

if (autoCall)
{
    Console.WriteLine("MakeCall 0890510...");
    Console.WriteLine($"MakeCall: {await agent.MakeCallAsync("0890510")}");
    await Task.Delay(TimeSpan.FromSeconds(8));
    Console.WriteLine("HangupActiveCall...");
    Console.WriteLine($"HangupActiveCall: {await agent.HangupActiveCallAsync()}");
    await Task.Delay(TimeSpan.FromSeconds(3));
    await agent.UninitializeAsync();
    return;
}

Console.ReadLine();
await agent.UninitializeAsync();
