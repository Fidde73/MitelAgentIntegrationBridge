using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;

namespace Mitel.AgentIntegration.Sdk;

public sealed partial class AgentClient : IAsyncDisposable
{
    private readonly AgentClientOptions _options;
    private readonly ConcurrentDictionary<long, TaskCompletionSource<JsonElement>> _pending = new();
    private readonly CancellationTokenSource _closed = new();
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private NamedPipeClientStream? _pipe;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private Process? _bridgeProcess;
    private long _nextId;
    private Task? _readLoop;

    public AgentClient(AgentClientOptions? options = null)
    {
        _options = options ?? new AgentClientOptions();
    }

    public event EventHandler<AgentIntegrationEventArgs>? EventReceived;

    public event EventHandler<Exception>? EventHandlerException;

    public bool IsConnected => _pipe?.IsConnected == true;

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        if (IsConnected)
        {
            return;
        }

        var bridgePath = ResolveBridgePath();
        var pipeName = "mitel-agent-integration-" + Guid.NewGuid().ToString("N");

        var startInfo = new ProcessStartInfo
        {
            FileName = bridgePath,
            Arguments = $"--pipe {pipeName} --agent-bin \"{_options.AgentBinPath}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(bridgePath)!
        };

        _bridgeProcess = Process.Start(startInfo)
            ?? throw new AgentIntegrationException("Could not start the Mitel bridge process.");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _closed.Token);
        timeout.CancelAfter(_options.ConnectTimeout);

        _pipe = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
        await _pipe.ConnectAsync(timeout.Token).ConfigureAwait(false);
        _reader = new StreamReader(_pipe, Encoding.UTF8);
        _writer = new StreamWriter(_pipe, new UTF8Encoding(false)) { AutoFlush = true };
        _readLoop = Task.Run(ReadLoopAsync, CancellationToken.None);

        await InvokeAsync<bool>("$Ping", cancellationToken).ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync()
    {
        _closed.Cancel();
        _writer?.Dispose();
        _reader?.Dispose();
        _pipe?.Dispose();

        if (_readLoop != null)
        {
            try { await _readLoop.ConfigureAwait(false); }
            catch { }
        }

        if (_bridgeProcess is { HasExited: false })
        {
            _bridgeProcess.Kill(entireProcessTree: true);
        }

        _bridgeProcess?.Dispose();
        _closed.Dispose();
        _writeLock.Dispose();
    }

    public async Task<T?> InvokeAsync<T>(string method, params object?[] args)
    {
        return await InvokeAsync<T>(method, CancellationToken.None, args).ConfigureAwait(false);
    }

    public async Task<T?> InvokeAsync<T>(string method, CancellationToken cancellationToken, params object?[] args)
    {
        await EnsureConnectedAsync(cancellationToken).ConfigureAwait(false);

        var id = Interlocked.Increment(ref _nextId);
        var tcs = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;

        var request = JsonSerializer.Serialize(new RpcRequest { Id = id, Method = method, Args = args }, ProtocolJson.Options);

        await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await _writer!.WriteLineAsync(request.AsMemory(), cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _writeLock.Release();
        }

        await using var registration = cancellationToken.Register(() => tcs.TrySetCanceled(cancellationToken));
        var result = await tcs.Task.ConfigureAwait(false);
        return Deserialize<T>(result);
    }

    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        if (!IsConnected)
        {
            await ConnectAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ReadLoopAsync()
    {
        try
        {
            while (!_closed.IsCancellationRequested)
            {
                var line = await _reader!.ReadLineAsync(_closed.Token).ConfigureAwait(false);
                if (line == null)
                {
                    break;
                }

                DispatchMessage(line);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            foreach (var pending in _pending.Values)
            {
                pending.TrySetException(ex);
            }
        }
    }

    private void DispatchMessage(string line)
    {
        using var document = JsonDocument.Parse(line);
        var root = document.RootElement;

        if (root.TryGetProperty("Id", out var idElement) || root.TryGetProperty("id", out idElement))
        {
            var id = idElement.GetInt64();
            if (!_pending.TryRemove(id, out var tcs))
            {
                return;
            }

            var response = root.Deserialize<RpcResponse>(ProtocolJson.Options)!;
            if (response.Success)
            {
                tcs.TrySetResult(response.Result.Clone());
            }
            else
            {
                tcs.TrySetException(new AgentIntegrationException(response.Error ?? "The bridge returned an error.", response.ErrorType));
            }

            return;
        }

        var evt = root.Deserialize<RpcEvent>(ProtocolJson.Options);
        if (evt != null)
        {
            PublishEvent(new AgentIntegrationEventArgs(evt.Event, evt.Args.Select(a => a.Clone()).ToArray()));
        }
    }

    private void PublishEvent(AgentIntegrationEventArgs args)
    {
        PublishTypedEvent(args);

        var handlers = EventReceived?.GetInvocationList();
        if (handlers == null)
        {
            return;
        }

        foreach (EventHandler<AgentIntegrationEventArgs> handler in handlers)
        {
            try
            {
                handler(this, args);
            }
            catch (Exception ex)
            {
                EventHandlerException?.Invoke(this, ex);
            }
        }
    }

    private static T? Deserialize<T>(JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return default;
        }

        if (typeof(T) == typeof(JsonElement))
        {
            return (T)(object)element.Clone();
        }

        return element.Deserialize<T>(ProtocolJson.Options);
    }

    private string ResolveBridgePath()
    {
        if (!string.IsNullOrWhiteSpace(_options.BridgeExecutablePath))
        {
            return _options.BridgeExecutablePath;
        }

        var baseDirectory = AppContext.BaseDirectory;
        var local = Path.Combine(baseDirectory, "Mitel.AgentIntegration.Bridge.Net48.exe");
        if (File.Exists(local))
        {
            return local;
        }

        throw new FileNotFoundException(
            "BridgeExecutablePath was not set and Mitel.AgentIntegration.Bridge.Net48.exe was not found beside the application.",
            local);
    }
}
