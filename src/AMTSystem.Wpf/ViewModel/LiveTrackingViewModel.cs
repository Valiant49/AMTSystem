using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

using AMTSystem.Core;

namespace AMTSystem.Wpf.ViewModel;

public class NotifyBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

public class TagRowViewModel : NotifyBase
{
    private string _assetName = "", _room = "-", _status = "", _lastSeen = "-", _signals = "";

    public string TagId { get; init; } = "";
    public string AssetName { get => _assetName; set => Set(ref _assetName, value); }
    public string Room { get => _room; set => Set(ref _room, value); }
    public string Status { get => _status; set => Set(ref _status, value); }
    public string LastSeen { get => _lastSeen; set => Set(ref _lastSeen, value); }
    public string Signals { get => _signals; set => Set(ref _signals, value); }
}

public class LiveTrackingViewModel : NotifyBase
{
    private readonly Dictionary<string, TagRowViewModel> _rows = new();
    private readonly Dictionary<string, bool> _nodeOnline = new();
    private string _brokerStatus = "Broker: connecting...";
    private string _nodesText = "Nodes: none heard yet";

    public ObservableCollection<TagRowViewModel> Tags { get; } = new();
    public string BrokerStatus { get => _brokerStatus; set => Set(ref _brokerStatus, value); }
    public string NodesText { get => _nodesText; set => Set(ref _nodesText, value); }

    // All of these are called from background threads, so hop to the UI thread first.
    private static void OnUi(Action a)
    {
        var d = Application.Current?.Dispatcher;
        if (d == null) return;
        if (d.CheckAccess()) a(); else d.InvokeAsync(a);
    }

    public void SetBrokerConnected(bool connected) =>
        OnUi(() => BrokerStatus = connected ? "Broker: connected" : "Broker: disconnected (retrying...)");

    public void SetNodeStatus(NodeStatusMessage s) => OnUi(() =>
    {
        _nodeOnline[s.NodeId] = s.IsOnline;
        NodesText = "Nodes: " + string.Join("  |  ",
            _nodeOnline.OrderBy(k => k.Key).Select(k => $"{k.Key}: {(k.Value ? "online" : "OFFLINE")}"));
    });

    public void ApplySnapshot(TagSnapshot s) => OnUi(() =>
    {
        if (!_rows.TryGetValue(s.TagId, out var row))
        {
            row = new TagRowViewModel { TagId = s.TagId };
            _rows[s.TagId] = row;
            Tags.Add(row);
        }
        row.AssetName = s.AssetName;
        row.Room = s.RoomName ?? "-";
        row.Status = s.IsDetected ? "Detected" : "Not detected (last known room)";
        row.LastSeen = s.LastSeenUtc?.ToLocalTime().ToString("HH:mm:ss") ?? "-";
        row.Signals = s.NodeScores.Count == 0
            ? "-"
            : string.Join("   ", s.NodeScores.OrderBy(k => k.Key).Select(k => $"{k.Key}: {k.Value:0} dBm"));
    });
}