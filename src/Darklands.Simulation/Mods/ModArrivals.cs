using System.Text.Json;
using Darklands.Cards;

namespace Darklands.Simulation.Mods;

/// <summary>A scene of a mod's in place of a town's or a place's own card, when the party arrives there on a map of our own.</summary>
/// <param name="Mod">The mod's id.</param>
/// <param name="World">The map's id.</param>
/// <param name="Place">The town's or place's number there.</param>
/// <param name="Card">The mod's card.</param>
/// <param name="If">What must hold for the scene to be shown, or null: always.</param>
// Not in the original: Darklands Lituvia's stories (docs/WORLDS.md "Stories").
public sealed record ArrivalEntry(string Mod, string World, int Place, int Card, CardCondition? If);

/// <summary>The played mods' scenes on arrival, asked as the party steps from the map into a place (<see cref="Core.GameState.ArrivalScene"/>).</summary>
/// <remarks>Nothing is written to the place: without the mod, or while its <c>if</c> does not hold, the place's own card is shown. No random draw.</remarks>
public sealed class ModArrivals(IReadOnlyList<ArrivalEntry> entries, CardContext context)
{
    /// <summary>The card shown on arriving at <paramref name="place"/>, where the party already stands: the first scene that holds, or null.</summary>
    public int? At(int place) =>
        entries.FirstOrDefault(e => e.Place == place && e.World == context.State.Worlds.Current && (e.If is null || e.If.Holds(context)))?.Card;
}

/// <content>The mod's <c>arrivals</c>.</content>
public sealed partial class ModFolder
{
    /// <summary>The mod's scenes on arriving at a place of a map of our own, in the order written.</summary>
    public IReadOnlyList<ArrivalEntry> Arrivals { get; private init; } = [];

    /// <summary>
    /// The <c>arrivals</c>: a list of <c>{ "at": "lithuania:kernave", "card": 366, "if": ... }</c>. A problem line for each one that cannot be
    /// used, a warning for a card that saves as none (a game saved in it could not be loaded without the mod).
    /// </summary>
    private static List<ArrivalEntry> ReadArrivals(JsonElement root, string id, IReadOnlyList<DataCardDefinition> cards, CardReader conditions,
        List<string> problems, List<string> warnings)
    {
        var arrivals = new List<ArrivalEntry>();
        if (!root.TryGetProperty("arrivals", out var list))
        {
            return arrivals;
        }
        if (list.ValueKind != JsonValueKind.Array)
        {
            problems.Add($"{id}: \"arrivals\" in {ManifestName} must be a list, e.g. [{{ \"at\": \"lithuania:kernave\", \"card\": 366 }}]");
            return arrivals;
        }
        var index = 0;
        foreach (var e in list.EnumerateArray())
        {
            var where = $"{id}: arrival #{++index}";
            if (e.ValueKind != JsonValueKind.Object)
            {
                problems.Add($"{where} must be an object");
                continue;
            }
            if (e.EnumerateObject().Select(p => p.Name).FirstOrDefault(n => n is not ("at" or "card" or "if" or "//")) is { } unknown)
            {
                problems.Add($"{where} knows at, card and if, not \"{unknown}\"");
                continue;
            }
            var named = (e.TryGetProperty("at", out var at) && at.ValueKind == JsonValueKind.String ? at.GetString()! : "").Split(':');
            if (named.Length != 2 || conditions.Worlds.FirstOrDefault(w => w.Id == named[0]) is not { } world || world.NumberOf(named[1]) is not { } place)
            {
                problems.Add($"{where} needs an \"at\": a map of ours and the id of a town or place there, as \"lithuania:kernave\"");
                continue;
            }
            if (!e.TryGetProperty("card", out var c) || !WholeNumber(c, out var number) || cards.FirstOrDefault(d => d.Number == number) is not { } card
                || card.Number <= CardRegistry.LastOriginalCard)
            {
                problems.Add($"{where} needs a \"card\": the number of one of the mod's own new cards ({CardRegistry.LastOriginalCard + 1} and up)");
                continue;
            }
            CardCondition? condition = null;
            if (e.TryGetProperty("if", out var asked))
            {
                var before = conditions.Problems.Count;
                condition = conditions.Condition(asked, $"{where}, \"if\"");
                problems.AddRange(conditions.Problems.Skip(before));
                if (condition is null)
                {
                    continue;
                }
            }
            if (card.SavesAs is null)
            {
                warnings.Add($"{where}: card {card.Number} names no \"savesAs\"; a game saved in it cannot be loaded without the mod");
            }
            arrivals.Add(new ArrivalEntry(id, world.Id, place, card.Number, condition));
        }
        return arrivals;
    }
}
