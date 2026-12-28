using Darklands.Core.Events;
using Darklands.Core.World;

namespace Darklands.Core.Worlds;

/// <summary>
/// A sea passage from a port of the map being played to a port of another map (docs/WORLDS.md). The docks offer it on a line the
/// port leaves free.
/// </summary>
/// <param name="FromCity">The port it leaves from, a city of the map being played.</param>
/// <param name="ToWorld">The map it leads to: a world pack's id, or <see cref="WorldTravel.Home"/> for the game's own map.</param>
/// <param name="ToCity">The city of that map it lands at.</param>
/// <param name="PortName">That city's name, as the docks show it.</param>
// Not in the original: Darklands Lietuva's maps.
public sealed record Crossing(int FromCity, string ToWorld, int ToCity, string PortName);

/// <summary>What the game keeps of a map the party is not on: its places as the party left them, its events and the items stored there.</summary>
// Not in the original: Darklands Lietuva's maps.
public sealed class AwayWorld
{
    public List<Location> Places { get; } = [];

    /// <summary>The events that belong to that map (its quests, facts and grudges), in the order of their slots.</summary>
    public List<TimedEvent> Events { get; } = [];

    /// <summary>The items left at its places (<see cref="Items.ItemStores.File"/>).</summary>
    public byte[] Stores { get; set; } = [];
}

/// <summary>Which map the game is played on, what it keeps of the others, and the passages between them (docs/WORLDS.md).</summary>
// Not in the original: Darklands Lietuva's maps. A game that never leaves the game's own map has nothing here but its crossings.
public sealed class WorldTravel
{
    /// <summary>The id of the game's own map.</summary>
    public const string Home = "";

    /// <summary>The map being played.</summary>
    public string Current { get; set; } = Home;

    /// <summary>The number of the map being played, 0 for the game's own (the game's top loop sets it, and a crossing; not saved).</summary>
    public int Number { get; set; }

    /// <summary>One map's share of the numbers a place's own values are kept under (<see cref="PlaceKey"/>).</summary>
    public const int PlaceKeys = 10000;

    /// <summary>
    /// The number a value kept for a place goes by: two maps share the numbers of their places, so each map of our own has its thousands.
    /// A place of the game's own map goes by its number alone, as it always did.
    /// </summary>
    public static int PlaceKey(int world, int place) => world * PlaceKeys + place;

    /// <summary>The maps the party has been to and is not on now, by id.</summary>
    public Dictionary<string, AwayWorld> Away { get; } = [];

    /// <summary>The passages from the map being played (the game's top loop sets them; not saved).</summary>
    public IReadOnlyList<Crossing> Crossings { get; set; } = [];

    /// <summary>Whether a passage is offered now, or null: all are. A story may keep one closed (set by the game's top loop; not saved).</summary>
    public Func<Crossing, bool>? Offered { get; set; }

    /// <summary>The passage the party has just taken: the top loop changes the map before the next card (not saved: it never outlives the card).</summary>
    public Crossing? Taken { get; set; }

    /// <summary>True when the saved game's own format cannot say everything: the party is, or has been, on another map.</summary>
    public bool NeedsSaving => Current != Home || Away.Count > 0;

    /// <summary>
    /// The passage a port offers on line <paramref name="line"/> of its docks, or null: the crossings from <paramref name="city"/> take
    /// the lines whose port (<paramref name="ports"/>) is −1, in order.
    /// </summary>
    public Crossing? AtDocks(int city, IReadOnlyList<int> ports, int line)
    {
        ArgumentNullException.ThrowIfNull(ports);
        if (line < 0 || line >= ports.Count || ports[line] != -1)
        {
            return null;
        }
        var free = 0;
        for (var k = 0; k < line; k++)
        {
            free += ports[k] == -1 ? 1 : 0;
        }
        return Crossings.Where(c => c.FromCity == city).ElementAtOrDefault(free) is { } found && Offered?.Invoke(found) != false ? found : null;
    }
}
