using System.Text.Json;

using AMTSystem.Core;

using MQTTnet;

namespace AMTSystem.Data;

/// <summary>
/// Connects to Mosquitto, subscribes to the ESP32 topics, and raises events.
/// Reconnects forever. It never throws into the rest of the app.
/// </summary>
public sealed class MqttListenerService : IAsyncDisposable
{
    private readonly TrackingConfig _config;
    private readonly IMqttClient _client;
    private readonly MqttClientOptions _options;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    public event Action<RssiReading>? ReadingReceived;
    public event Action<NodeStatusMessage>? NodeStatusChanged;
    public event Action<bool>? ConnectionChanged;   // true = connected to broker

    public MqttListenerService(TrackingConfig config)
    {
        _config = config;
        _client = new MqttClientFactory().CreateMqttClient();
        _options = new MqttClientOptionsBuilder()
            .WithTcpServer(_config.BrokerHost, _config.BrokerPort)
            .WithClientId("amts-wpf-" + Environment.MachineName)
            .WithCleanSession()
            .Build();

        _client.ApplicationMessageReceivedAsync += OnMessageAsync;
        _client.DisconnectedAsync += _ =>
        {
            ConnectionChanged?.Invoke(false);
            return Task.CompletedTask;
        };
    }

    public void Start()
    {
        if (_loop != null) return;
        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => ReconnectLoopAsync(_cts.Token));
    }

    private async Task ReconnectLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            if (!_client.IsConnected)
            {
                try
                {
                    await _client.ConnectAsync(_options, ct);
                    await _client.SubscribeAsync("assets/+/rssi", cancellationToken: ct);
                    await _client.SubscribeAsync("assets/+/status", cancellationToken: ct);
                    ConnectionChanged?.Invoke(true);
                }
                catch (OperationCanceledException) { break; }
                catch
                {
                    ConnectionChanged?.Invoke(false);   // broker not up yet; retry below
                }
            }

            try { await Task.Delay(TimeSpan.FromSeconds(5), ct); }
            catch (OperationCanceledException) { break; }
        }
    }

    // Keep this handler fast: parse, raise event, return.
    private Task OnMessageAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        try
        {
            string[] parts = e.ApplicationMessage.Topic.Split('/');   // assets/<node>/<kind>
            if (parts.Length != 3 || parts[0] != "assets") return Task.CompletedTask;

            string payload = e.ApplicationMessage.ConvertPayloadToString();

            if (parts[2] == "rssi")
            {
                var p = JsonSerializer.Deserialize<RssiPayload>(payload);
                if (p?.TargetId == null) return Task.CompletedTask;
                ReadingReceived?.Invoke(new RssiReading(
                    p.NodeId ?? parts[1], p.TargetId, p.Rssi, Math.Max(1, p.Samples), DateTime.UtcNow));
            }
            else if (parts[2] == "status")
            {
                NodeStatusChanged?.Invoke(new NodeStatusMessage(parts[1], payload.Trim() == "online"));
            }
        }
        catch
        {
            // Malformed message: ignore it, never crash the handler.
            
        }
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _cts?.Cancel();
        if (_loop != null) { try { await _loop; } catch { } }
        try { if (_client.IsConnected) await _client.DisconnectAsync(); } catch { }
        _client.Dispose();
        _cts?.Dispose();
    }
}