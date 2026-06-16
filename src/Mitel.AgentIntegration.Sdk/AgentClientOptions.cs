namespace Mitel.AgentIntegration.Sdk;

public sealed class AgentClientOptions
{
    public string AgentBinPath { get; set; } = @"C:\Program Files (x86)\Mitel\MiCC Enterprise\Applications\Bin";

    public string? BridgeExecutablePath { get; set; }

    public TimeSpan ConnectTimeout { get; set; } = TimeSpan.FromSeconds(20);
}
