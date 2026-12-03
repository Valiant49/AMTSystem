namespace AMTSystem.Core;

/// <summary>
/// All tracking settings in one place. Hard-coded for now (no database yet).
/// Later you can load these from your existing settings or from MySQL tables.
/// </summary>
public class TrackingConfig
{
    // The app runs on the same laptop as Mosquitto, so localhost is correct.
    public string BrokerHost { get; set; } = "localhost";
    public int BrokerPort { get; set; } = 1883;

    /// <summary>Readings older than this are ignored when scoring nodes.</summary>
    public int WindowSeconds { get; set; } = 10;

    /// <summary>A different node must beat the current room's node by at least this many dBm...</summary>
    public double SwitchMarginDbm { get; set; } = 6;

    /// <summary>...continuously for this many seconds before the room changes.</summary>
    public int SwitchPersistenceSeconds { get; set; } = 3;

    /// <summary>ESP32 node_id -> room name shown in the UI.</summary>
    public Dictionary<string, string> NodeRooms { get; set; } = new()
    {
        ["room_1"] = "Room 1",
        ["room_2"] = "Room 2",
    };

    /// <summary>Tag id ("major-minor") -> asset name shown in the UI.</summary>
    public Dictionary<string, string> TagAssets { get; set; } = new()
    {
        ["1-1"] = "Test Phone 1",
        ["1-2"] = "Test Phone 2",
        ["1-3"] = "Test Phone 3",
    };
}