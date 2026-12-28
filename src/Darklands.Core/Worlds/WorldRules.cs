using Darklands.Core.Characters;
using Darklands.Core.Events;
using Darklands.Core.World;

namespace Darklands.Core.Worlds;

/// <summary>The party goes from one map to another: what stays behind and what comes along (docs/WORLDS.md).</summary>
// Not in the original: Darklands Lietuva's maps.
public static class WorldRules
{
    /// <summary>
    /// The events that go with the party, not with the map: hired members' terms and members away, the boosts, protections and
    /// blessings on the members, a brew under way, and the copy-protection note. All others (quests, facts, grudges, prices, the
    /// lodgers at an inn) stay with the map, and those that ran out meanwhile end when the party is back.
    /// </summary>
    private static readonly HashSet<int> GoWithTheParty =
    [
        EventKinds.Brew, EventKinds.MemberTerm, EventKinds.MemberLeft, EventKinds.MemberAway, EventKinds.AttributeBoost,
        EventKinds.SkillBoost, EventKinds.PotionBonus, EventKinds.TravelBlessing, SparedFromAmbush, SaintsHour,
        EventKinds.SafeCamping, CopyProtectionAnswered,
    ];

    /// <summary>St. Genevieve's week without an ambush, the hour St. Gertrude and St. Vitus give (its meaning is not known), and the note that the copy protection was passed.</summary>
    private const int SparedFromAmbush = 0x4F, SaintsHour = 0x5D, CopyProtectionAnswered = 0x63;

    /// <summary>One map's share of the places a character may be left at (<see cref="Character.RosterLocation"/>).</summary>
    private const int LeftElsewhere = 1000;

    /// <summary>The most maps a game can hold besides its own (<see cref="Character.RosterLocation"/> is a 16-bit word).</summary>
    public const int MostWorlds = 31;

    /// <summary>True for an event that goes with the party to another map.</summary>
    public static bool Travels(TimedEvent e)
    {
        ArgumentNullException.ThrowIfNull(e);
        return GoWithTheParty.Contains(e.Kind);
    }

    /// <summary>
    /// The party leaves the map it is on for the map <paramref name="world"/>, landing at its city <paramref name="city"/>. The map left
    /// is kept as it is; the other is as the party left it, or <paramref name="fresh"/> when it has not been there.
    /// </summary>
    /// <param name="fromNumber">The number of the map left (0 the game's own), for the characters who stay there.</param>
    /// <param name="toNumber">The number of the map entered.</param>
    /// <param name="data">The game data of the map entered.</param>
    public static void Cross(GameState s, int fromNumber, string world, int toNumber, int city, IGameData data, Func<IEnumerable<Location>> fresh)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(fresh);
        var worlds = s.Worlds;
        var left = new AwayWorld { Stores = s.ItemStores.File };
        left.Places.AddRange(s.Locations);
        var events = s.Events.All().Select(e => e.Event).ToList();
        left.Events.AddRange(events.Where(e => !Travels(e)));
        worlds.Away[worlds.Current] = left;

        worlds.Away.Remove(world, out var entered);
        s.Locations.Clear();
        s.Locations.AddRange(entered?.Places ?? fresh());
        s.Events.Clear();
        // C: at most 300 events in all: those of the map come first, so a full table loses none of its quests
        var slot = 0;
        foreach (var e in (entered?.Events ?? []).Concat(events.Where(Travels)).Take(EventLog.Capacity))
        {
            s.Events.Put(slot++, e);
        }
        s.ItemStores.Load(entered?.Stores ?? Items.ItemStores.EmptyFile());
        MoveTheRoster(s, fromNumber, toNumber);

        worlds.Current = world;
        worlds.Number = toNumber;
        worlds.Taken = null;
        s.Data = data;
        s.CurrentLocation = city;
        s.City = data.LoadCity(city);
        s.MapPosition = s.Locations[city].Position;
        s.MapLeaveMode = 0;
        // the levels cleared in the last battle's place are of a place of the map left
        s.Battlefield.LastLocation = GameState.Wilderness;
        s.Battlefield.ClearedLevels = 0;
    }

    // Everyone the game knows is in one roster, and the events name its entries: the order stays. Who was left at an inn is found by the
    // number of the place alone, so while the party is on another map that number is set apart by the map's.
    private static void MoveTheRoster(GameState s, int from, int to)
    {
        s.Roster.Reconcile(s.Party);
        var records = new HashSet<Character>(ReferenceEqualityComparer.Instance);
        for (var i = 0; i < s.Roster.Characters.Count; i++)
        {
            records.Add(s.Roster.Characters[i]);
            records.Add(s.Roster.StoredRecord(i));
        }
        // (a member's own word is not a place: a battle leaves the member's position on the screen there)
        records.ExceptWith(s.Party.Slots);
        foreach (var c in records)
        {
            if (c.RosterLocation is >= 0 and < LeftElsewhere)
            {
                c.RosterLocation += (from + 1) * LeftElsewhere;
            }
            if (c.RosterLocation / LeftElsewhere == to + 1)
            {
                c.RosterLocation %= LeftElsewhere;
            }
        }
    }
}
