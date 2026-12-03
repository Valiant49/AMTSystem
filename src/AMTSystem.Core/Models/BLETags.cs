using System.Text.Json.Serialization;

namespace AMTSystem.Core;

/// <summary>JSON sent by the ESP32: {"node_id":"room_1","target_id":"1-1","rssi":-66,"samples":4}</summary>
public class RssiPayload
{
    [JsonPropertyName("node_id")] public string? NodeId { get; set; }
    [JsonPropertyName("target_id")] public string? TargetId { get; set; }
    [JsonPropertyName("rssi")] public int Rssi { get; set; }
    [JsonPropertyName("samples")] public int Samples { get; set; }
}

public record RssiReading(string NodeId, string TagId, int Rssi, int Samples, DateTime ReceivedUtc);

public record NodeStatusMessage(string NodeId, bool IsOnline);

/// <summary>What the engine currently believes about one tag. Immutable, safe to pass to the UI.</summary>
public record TagSnapshot(
    string TagId,
    string AssetName,
    string? RoomName,
    string? NodeId,
    bool IsDetected,
    DateTime? LastSeenUtc,
    IReadOnlyDictionary<string, double> NodeScores);