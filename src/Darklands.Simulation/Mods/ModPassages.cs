using System.Text.Json;
using Darklands.Cards;
using Darklands.Core.Worlds;

namespace Darklands.Simulation.Mods;

/// <summary>A sea passage a mod keeps closed: from the game's own map to a map of ours, offered only while <paramref name="If"/> holds.</summary>
/// <param name="World">The map's id.</param>
// Not in the original: Darklands Lietuva's stories (docs/WORLDS.md "Stories").
public sealed record PassageEntry(string Mod, string World, CardCondition If);

/// <summary>Which passages the played mods leave open (<see cref="WorldTravel.Offered"/>).</summary>
public static class ModPassages
{
    /// <summary>
    /// Whether a passage is offered now: the way home always, and the way to a map the party has been to already (a game saved before the
    /// story was there); any other only when every mod that names it agrees. No random draw.
    /// </summary>
    public static bool Offered(IReadOnlyList<PassageEntry> entries, CardContext context, Crossing crossing)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(crossing);
        return crossing.ToWorld == WorldTravel.Home || context.State.Worlds.Away.ContainsKey(crossing.ToWorld)
            || entries.All(e => e.World != crossing.ToWorld || e.If.Holds(context));
    }
}

/// <content>The mod's <c>passages</c>.</content>
public sealed partial class ModFolder
{
    /// <summary>The passages to maps of our own that the mod keeps closed until something holds.</summary>
    public IReadOnlyList<PassageEntry> Passages { get; private init; } = [];

    /// <summary>The <c>passages</c>: a list of <c>{ "to": "lithuania", "if": ... }</c>, both needed. A problem line for each one that cannot be used.</summary>
    private static List<PassageEntry> ReadPassages(JsonElement root, string id, CardReader conditions, List<string> problems)
    {
        var passages = new List<PassageEntry>();
        if (!root.TryGetProperty("passages", out var list))
        {
            return passages;
        }
        foreach (var e in list.ValueKind == JsonValueKind.Array ? list.EnumerateArray().ToList() : [list])
        {
            if (e.ValueKind != JsonValueKind.Object || e.EnumerateObject().Any(p => p.Name is not ("to" or "if" or "//"))
                || Text(e, "to") is not { } to || conditions.Worlds.All(w => w.Id != to) || !e.TryGetProperty("if", out var asked))
            {
                problems.Add($"{id}: \"passages\" in {ManifestName} is a list of a map of ours and what must hold for a ship to sail there: [{{ \"to\": \"lithuania\", \"if\": \"quest.relic.done\" }}]");
                continue;
            }
            var before = conditions.Problems.Count;
            if (conditions.Condition(asked, $"{id}: passage to \"{to}\", \"if\"") is { } condition)
            {
                passages.Add(new PassageEntry(id, to, condition));
            }
            problems.AddRange(conditions.Problems.Skip(before));
        }
        return passages;
    }
}

public abstract partial record CardAction
{
    /// <summary>
    /// <c>sail</c>: the party takes the passage to the map <paramref name="World"/> without paying at the docks: two to four days at sea, and it
    /// lands at the passage's port, whatever card comes next. Nothing where there is no such passage. A closed one is taken all the same.
    /// </summary>
    public sealed record Sail(string World) : CardAction
    {
        public override bool Apply(CardContext c)
        {
            if (c.State.Worlds.Crossings.FirstOrDefault(x => x.ToWorld == World) is { } crossing)
            {
                // as the docks have it: 48 to 95 hours (Docks.Passage)
                c.PassHours(c.Random(0x30) + 0x30);
                c.State.Worlds.Taken = crossing;
            }
            return true;
        }
    }
}
