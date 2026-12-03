using AMTSystem.Core;

namespace AMTSystem.Core;

/// <summary>
/// Pure logic: no UI, no MQTT, no database. Feed it readings; it decides the room.
/// Every second it scores each node per tag over a rolling window, then applies
/// a margin + persistence rule (hysteresis) so a tag doesn't flicker between rooms.
/// </summary>
public sealed class TrackingEngine : IDisposable
{
    private readonly TrackingConfig _config;
    private readonly object _lock = new();
    private readonly Dictionary<string, TagState> _tags = new();
    private readonly HashSet<string> _offlineNodes = new();
    private readonly Timer _timer;

    /// <summary>Raised every second for every known tag (background thread!).</summary>
    public event Action<TagSnapshot>? TagUpdated;

    /// <summary>Raised when a tag's room changes: tagId, oldNode, newNode, time. Hook your DB here later.</summary>
    public event Action<string, string?, string, DateTime>? RoomChanged;

    private sealed class TagState
    {
        public readonly Dictionary<string, List<(DateTime T, int Rssi, int Samples)>> ByNode = new();
        public string? CurrentNode;
        public string? CandidateNode;
        public DateTime CandidateSince;
        public DateTime? LastSeenUtc;
    }

    public TrackingEngine(TrackingConfig config)
    {
        _config = config;
        _timer = new Timer(_ => Evaluate(), null, 1000, 1000);
    }

    public void OnReading(RssiReading r)
    {
        lock (_lock)
        {
            if (!_tags.TryGetValue(r.TagId, out var st)) _tags[r.TagId] = st = new TagState();
            if (!st.ByNode.TryGetValue(r.NodeId, out var list)) st.ByNode[r.NodeId] = list = new();
            list.Add((r.ReceivedUtc, r.Rssi, r.Samples));
            st.LastSeenUtc = r.ReceivedUtc;
        }
    }

    public void OnNodeStatus(NodeStatusMessage s)
    {
        lock (_lock)
        {
            if (s.IsOnline) _offlineNodes.Remove(s.NodeId); else _offlineNodes.Add(s.NodeId);
        }
    }

    private void Evaluate()
    {
        var snapshots = new List<TagSnapshot>();
        var changes = new List<(string Tag, string? From, string To, DateTime At)>();
        DateTime now = DateTime.UtcNow;

        lock (_lock)
        {
            foreach (var (tagId, st) in _tags)
            {
                // 1) Score each node: sample-weighted average RSSI inside the window.
                var scores = new Dictionary<string, double>();
                DateTime cutoff = now.AddSeconds(-_config.WindowSeconds);
                foreach (var (node, list) in st.ByNode)
                {
                    list.RemoveAll(s => s.T < cutoff);
                    if (list.Count == 0 || _offlineNodes.Contains(node)) continue;
                    double weight = list.Sum(s => s.Samples);
                    scores[node] = list.Sum(s => s.Rssi * (double)s.Samples) / weight;
                }

                // 2) Decide the room with hysteresis.
                bool detected = scores.Count > 0;
                if (detected)
                {
                    string best = scores.MaxBy(kv => kv.Value).Key;

                    if (st.CurrentNode == null)
                    {
                        st.CurrentNode = best;
                        changes.Add((tagId, null, best, now));
                    }
                    else if (best == st.CurrentNode)
                    {
                        st.CandidateNode = null;
                    }
                    else
                    {
                        double current = scores.TryGetValue(st.CurrentNode, out var c) ? c : double.NegativeInfinity;
                        if (scores[best] - current >= _config.SwitchMarginDbm)
                        {
                            if (st.CandidateNode != best)
                            {
                                st.CandidateNode = best;
                                st.CandidateSince = now;
                            }
                            else if ((now - st.CandidateSince).TotalSeconds >= _config.SwitchPersistenceSeconds)
                            {
                                changes.Add((tagId, st.CurrentNode, best, now));
                                st.CurrentNode = best;
                                st.CandidateNode = null;
                            }
                        }
                        else
                        {
                            st.CandidateNode = null;
                        }
                    }
                }

                // 3) Build a snapshot for the UI. If nothing is heard, keep the last known room.
                string asset = _config.TagAssets.TryGetValue(tagId, out var a) ? a : $"Unregistered tag {tagId}";
                string? room = st.CurrentNode == null ? null
                    : _config.NodeRooms.TryGetValue(st.CurrentNode, out var rn) ? rn : st.CurrentNode;
                snapshots.Add(new TagSnapshot(tagId, asset, room, st.CurrentNode, detected, st.LastSeenUtc, scores));
            }
        }

        // Raise events outside the lock.
        foreach (var c in changes) RoomChanged?.Invoke(c.Tag, c.From, c.To, c.At);
        foreach (var s in snapshots) TagUpdated?.Invoke(s);
    }

    public void Dispose() => _timer.Dispose();
}