namespace SacredDefence;

/// <summary>What kind of news a log entry is. The campaign view filters and marks entries by it.</summary>
public enum LogKind
{
    /// <summary>Anything else.</summary>
    News,
    /// <summary>A sign of war coming, or of a supplier turning away.</summary>
    Warning,
    /// <summary>The war's course: its start and end, ceasefires, landings, the enemy fleet's moves.</summary>
    War,
    /// <summary>A battle, an air strike, or a ship lost to a mine.</summary>
    Battle,
    /// <summary>A ship heading home for fuel or stores.</summary>
    Fuel,
    /// <summary>A ship or mines delivered.</summary>
    Delivery,
    /// <summary>Refits, crews and retirements.</summary>
    Fleet,
    /// <summary>The sea state.</summary>
    Weather,
    /// <summary>The government and the budget.</summary>
    Politics,
    /// <summary>Peacetime tasks at sea: distress calls, rival warships in the player's waters, and incidents.</summary>
    Sea,
}

/// <summary>One entry in the campaign's log: when, what, what kind, and where, or -1.</summary>
public class LogEntry
{
    public Phase Phase;
    public int Month, WarMinute;
    public string Text;
    public LogKind Kind;
    public int Zone = -1;
}
