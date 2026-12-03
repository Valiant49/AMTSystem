using System.Windows;

using AMTSystem.Core;
using AMTSystem.Data;
using AMTSystem.Wpf.ViewModel;

namespace AMTSystem.Wpf;

/// <summary>
/// The single entry point the rest of the app touches: Start() and StopAsync().
/// Wires listener -> engine -> view model. A broker failure never reaches your other module.
/// </summary>
public sealed class TrackingModule
{
    public static TrackingModule Instance { get; } = new();

    private readonly TrackingConfig _config = new();
    private readonly TrackingEngine _engine;
    private readonly MqttListenerService _listener;
    private bool _started;

    public LiveTrackingViewModel ViewModel { get; } = new();

    private TrackingModule()
    {
        _engine = new TrackingEngine(_config);
        _listener = new MqttListenerService(_config);

        _listener.ReadingReceived += _engine.OnReading;
        _listener.NodeStatusChanged += s => { _engine.OnNodeStatus(s); ViewModel.SetNodeStatus(s); };
        _listener.ConnectionChanged += ViewModel.SetBrokerConnected;

        _engine.TagUpdated += ViewModel.ApplySnapshot;
        // Later: _engine.RoomChanged += (tag, from, to, at) => repository.SaveTransition(...);
    }

    public void Start()
    {
        if (_started) return;
        _started = true;
        _listener.Start();   // returns immediately; connects in the background
        MessageBox.Show("Started");
    }

    public async Task StopAsync()
    {
        await _listener.DisposeAsync();
        _engine.Dispose();
    }
}