using System.Globalization;
using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.World;

namespace Darklands.Simulation.Mods;

/// <summary>
/// One state of a mod's <c>cityStates</c> (docs/MODS.md "City states"): the mod's own name for it, what it does while it lasts
/// (<see cref="Look"/>), and the pictures of the mod it shows.
/// </summary>
/// <param name="Look">What is different in a city or village while the state lasts there.</param>
/// <param name="Title">Its name for people: the Workshop and the check show it, the game never does.</param>
/// <param name="Pictures">The mod's own pictures its menus show.</param>
public sealed record CityStateEntry(CityState Look, string Title, IReadOnlyList<ModPicture> Pictures)
{
    /// <summary>When and where it is on by the calendar, or null: only where a card begins it.</summary>
    public CityStateDates? Dates { get; init; }

    /// <summary>The mod's id.</summary>
    public string Mod => Look.Owner;

    /// <summary>The state's own name, which cards start and end it by and conditions read (<c>state.besieged</c>).</summary>
    public string Id => Look.Id;

    /// <summary>What the shops may ask, in % of the game's prices (decision CITY-4).</summary>
    public const int LeastBuy = 50, MostBuy = 300;

    /// <summary>What the shops may pay, in %; never more than they ask for the same goods (<see cref="Core.Rules.Trading"/>).</summary>
    public const int LeastSell = 50, MostSell = 150;

    /// <summary>The words <c>"conditions"</c> takes, with the condition each puts on and what it is in plain words.</summary>
    public static readonly IReadOnlyList<(string Word, CityConditions Condition, string Words)> ConditionWords =
    [
        ("precautions", CityConditions.Precautions, "preparing for war"),
        ("siege", CityConditions.Siege, "besieged"),
        ("alert", CityConditions.Alert, "on its guard"),
        ("ban", CityConditions.Ban, "looking for the party"),
        ("fair", CityConditions.Fair, "holding a fair"),
        ("otherLord", CityConditions.OtherLord, "held by its other lord"),
    ];
}

/// <summary>
/// When and where a city state is on by the calendar (<c>"dates"</c> and <c>"in"</c>, docs/MODS.md "City states"): from hour to hour, at the
/// places given, wherever the party is and whether or not a card ran. Nothing of it is saved.
/// </summary>
/// <param name="Times">The hours (<see cref="ModStates.HourNumber"/>) it is on from and until.</param>
/// <param name="Places">The places, by their key (<see cref="Core.Worlds.WorldTravel.PlaceKey"/>).</param>
public sealed record CityStateDates(IReadOnlyList<(int From, int Until)> Times, IReadOnlySet<int> Places)
{
    /// <summary>Whether it is on at a place at an hour.</summary>
    public bool On(int? place, int hour) => place is { } p && Places.Contains(p) && Times.Any(t => hour >= t.From && hour < t.Until);
}

/// <summary>Builds the game's layer of city states (<see cref="CityStates"/>) from the played mods' declarations.</summary>
/// <remarks>
/// Not in the original: the 1.3 mods' city states. A state is remembered as a yes or no of its mod per place, with an end
/// (<see cref="ModState"/>): it is saved in the companion file with the rest of the mod's state, never in the .SAV, waits there while
/// the mod is not loaded, and ends by itself.
/// </remarks>
public static class ModCityStates
{
    /// <summary>
    /// The layer for <paramref name="game"/>, or null when no played mod declares a state: nothing asks then, and every rule is the
    /// original's.
    /// </summary>
    /// <param name="world">The places as a game begins with them, to see which the game's own story has changed since.</param>
    /// <param name="original">The same without mods: a game begun without a places mod keeps those.</param>
    public static CityStates? Of(GameState game, IReadOnlyList<CityStateEntry> entries, IReadOnlyList<Location> world, IReadOnlyList<Location> original)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(entries);
        if (entries.Count == 0)
        {
            return null;
        }
        bool Began(Location place, IReadOnlyList<Location> places) =>
            place.Index < places.Count && places[place.Index].ArrivalCard == place.ArrivalCard;
        var dates = entries.Where(e => e.Dates is not null).ToDictionary(e => (e.Mod, e.Id), e => e.Dates!);
        return new CityStates(game, [.. entries.Select(e => e.Look)], (state, place) => IsOn(game, state, place)
                || dates.TryGetValue((state.Owner, state.Id), out var on) && on.On(Core.Worlds.WorldTravel.PlaceKey(game.Worlds.Number, place), ModStates.HourNumber(game.Date)),
            place => Began(place, world) || Began(place, original));
    }

    /// <summary>Whether a card of the mod started the state at a place and it has not ended.</summary>
    public static bool IsOn(GameState game, CityState state, int place) =>
        ModStates.All(game).TryGetValue(state.Owner, out var mod) && mod.Read(state.Id, Core.Worlds.WorldTravel.PlaceKey(game.Worlds.Number, place), ModStates.HourNumber(game.Date)) != 0;

    /// <summary>The way in's cards a menu entry changes, with the hours: both cards of a place that has one for the night, its one card at the hours asked for.</summary>
    internal static IEnumerable<(int Card, bool? ByDay)> Cards(WayIn way, AttachmentTime when) =>
        way.Hours == WayHours.TwoCards || when == AttachmentTime.Any
            ? way.Cards(when).Select(card => (card, (bool?)null))
            : [(way.DayCard, when == AttachmentTime.Day)];
}

public abstract partial record CardAction
{
    /// <summary>
    /// <c>cityState</c>: a state of the mod begins at one place or several, for <paramref name="ForHours"/> hours (null: until a card ends
    /// it). Started where it is already on, it has the new end.
    /// </summary>
    /// <param name="At">Where: here, or the places of a list.</param>
    public sealed record StartCityState(string Mod, string State, IReadOnlyList<CardPlace> At, int? ForHours) : CardAction
    {
        public override bool Apply(CardContext c)
        {
            var now = ModStates.HourNumber(c.State.Date);
            foreach (var place in At)
            {
                ModStates.Of(c.State, Mod).Write(State, place.Key(c), 1, ForHours is { } hours ? now + hours : null);
            }
            return true;
        }
    }

    /// <summary><c>endCityState</c>: a state of the mod ends now, at the places named or everywhere (null).</summary>
    public sealed record EndCityState(string Mod, string State, IReadOnlyList<CardPlace>? At) : CardAction
    {
        public override bool Apply(CardContext c)
        {
            var mod = ModStates.Of(c.State, Mod);
            foreach (var place in At?.Select(p => p.Key(c)).ToList() ?? [.. mod.Places.Keys])
            {
                mod.Write(State, place, 0, null);
            }
            return true;
        }
    }
}
