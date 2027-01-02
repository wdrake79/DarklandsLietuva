using Darklands.Cards;
using Darklands.Content;
using Darklands.Core;
using Darklands.Core.Battles;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Rules;
using Darklands.Simulation;
using Darklands.Simulation.Mods;
using Darklands.Simulation.Overland;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <content>By the Wayside: a scene at every kind of place, and on the road (stories/wayside, cards 366 to 402).</content>
public sealed partial class StoryTests
{
    private const string Wayside = "wayside";

    private static int Met(Journey game, string state) => ModStates.Of(game.State, Wayside).Read(state, null, ModStates.HourNumber(game.State.Date));

    private static void Meet(Journey game, string state, int value) => ModStates.Of(game.State, Wayside).Write(state, null, value, null);

    private static int? Ours(Journey game, int? card) => card is null ? null : Enumerable.Range(366, 40).First(n => game.Mods.Cards.NumberOf(Wayside, n) == card);

    private static IReadOnlyList<int> WayLines(Journey game, int menu) =>
        [.. (new ModAttachments(game.Mods.Attachments.Where(a => a.Mod == Wayside).ToList(), new CardContext(game.State, game.World, new Choices())).At(menu) ?? []).Select(l => Ours(game, l.Card)!.Value)];

    private static int? Comes(Journey game, bool road = true)
    {
        var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == Wayside).ToList(), new CardContext(game.State, game.World, new Choices()));
        return Ours(game, road ? events.OnTheRoad() : events.AtMenu(0x06));
    }

    public static TheoryData<int> WaysideCards() => [.. Enumerable.Range(366, 37)];

    [Theory]
    [MemberData(nameof(WaysideCards))]
    public void Every_scene_by_the_wayside_leads_on_and_every_text_is_reached(int card)
    {
        if (Files is null)
        {
            return;
        }
        HashSet<int> seen = [];
        foreach (var goat in card switch { 370 => [0, 1], 399 or 401 => [1, 2, 3], _ => new[] { 0 } })
        {
            seen.UnionWith(Every(card, g =>
            {
                Be(g, "kaunas", 6, 1, 12, 1420);
                g.State.Party.Purse = Money.From(20, 0, 0);
                Give(g, "item:58");
                Meet(g, "goat", goat);
                Meet(g, "answer", goat);
                foreach (var member in g.State.Party.Slots.Where(m => m.OccupiesSlot && card == 370))
                {
                    member[Skill.Stealth] = goat * 99; // well hidden with any roll, so that the needle can slip
                }
            }, (_, next) => Assert.Contains(next, (int[])[0, 12, 29, 133, 242, 245, 368, 374, 376, 379, 385, 386, 394, 400, 401, 402]),
                fights: card is 371 or 372 or 375 or 383 or 392 or 397 or 398 or 399 or 402, story: Wayside));
        }
        Assert.True(Texts(card, Wayside) == seen.Count, $"card {card}: {seen.Count} of {Texts(card, Wayside)}");
    }

    // the check reads the squares on the game's own map; the party walks on ours
    [Fact]
    public void Every_spot_by_the_wayside_can_be_walked_to_and_is_beside_its_place()
    {
        if (Files is null)
        {
            return;
        }
        var view = Files.ForOneGame();
        view.SetWorld(Lithuania.Id, Lithuania.Compile(view.Read));
        var map = MapSquares.Of(GameData.For(view));
        var spots = new Journey().Mods.MapEvents.Where(e => e.Mod == Wayside).ToList();
        Assert.Equal(53, spots.Count);
        foreach (var spot in spots)
        {
            var (column, row) = spot.At.In(new Journey().State)!.Value;
            Assert.Equal(SquareCheck.Good, map.ForEvent(column, row, 2));
            Assert.True(map.CanWalkTo(column, row, map.MainLand), spot.Id);
            Assert.True(map.Places.Any(p => MapSquares.Within(p.X, p.Y, column, row, 3)), spot.Id);
        }
    }

    [Fact]
    public void A_scene_at_a_gate_or_a_table_is_offered_until_it_was_met()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        foreach (var (place, menu, card, state) in new[] { ("dubingiai", 242, 367, "coach"), ("olesko", 242, 367, "coach"), ("asveja", 245, 384, "sorcerer"), ("wachock", 245, 384, "sorcerer"), ("lublin", 29, 387, "gentleman"), ("kaunas", 29, 387, "gentleman") })
        {
            Be(game, place, 6, 1, 12, 1420);
            Assert.Equal([card], WayLines(game, menu));
            Meet(game, state, 1);
            Assert.Empty(WayLines(game, menu));
            Meet(game, state, 0);
        }
        Be(game, "vilnius", 6, 1, 12, 1420);
        Assert.Empty(WayLines(game, 29));

        // the log is dragged in the last days of December, and every year
        foreach (var (month, day, lines) in new[] { (12, 19, 0), (12, 20, 1), (1, 2, 0) })
        {
            Be(game, "betygala", month, day, 12, 1420);
            Assert.Equal(lines, WayLines(game, 133).Count);
        }
        Be(game, "betygala", 12, 24, 12, 1420);
        Play(game, Wayside, 366, 50, 1);
        Assert.Empty(WayLines(game, 133));
        Be(game, "betygala", 12, 24, 12, 1421);
        Assert.Equal([366], WayLines(game, 133));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    public void The_wolves_remember_the_goat(int choice, int goat)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        game.State.Party.Purse = Money.From(9, 0, 0);
        Be(game, "kaunas", 12, 5, 12, 1420);
        Play(game, Wayside, 398, 50, choice == 2 ? [2, 0] : [choice]);
        Assert.Equal(goat, Met(game, "goat"));
        SetDate(game, 1420, 12, 13);
        Assert.Null(Comes(game));
        SetDate(game, 1420, 12, 15);
        Assert.Equal(399, Comes(game));
    }

    [Fact]
    public void The_eyes_come_back_after_three_weeks()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Be(game, "kaunas", 7, 1, 12, 1420);
        var before = game.Leader[Attribute.Perception];
        Play(game, Wayside, 390, 50, 2);
        Assert.Equal(before - 8, game.Leader[Attribute.Perception]);
        SetDate(game, 1420, 7, 23);
        Assert.Equal(391, Comes(game));
        Play(game, Wayside, 391, 50);
        Assert.Equal(before, game.Leader[Attribute.Perception]);
    }

    [Fact]
    public void The_stranger_pays_his_debt_and_the_promise_is_called_in()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Be(game, "kaunas", 7, 1, 12, 1420);
        Play(game, Wayside, 396, 50, 0);
        SetDate(game, 1420, 7, 21);
        Assert.Equal(397, Comes(game));
        var purse = game.State.Party.Purse;
        Play(game, Wayside, 397, 50, 0);
        Assert.NotEqual(purse, game.State.Party.Purse);
        Assert.Equal(0, Met(game, "favour"));

        game = new Journey();
        Be(game, "kaunas", 7, 1, 12, 1420);
        Play(game, Wayside, 387, 50, 0);
        Assert.Equal(1, Met(game, "promise"));
        SetDate(game, 1420, 7, 15);
        Assert.Equal(388, Comes(game));
        Play(game, Wayside, 388, 50, 0);
        Assert.Equal(0, Met(game, "promise"));
    }

    [Fact]
    public void The_smith_teaches_at_night_whoever_says_who_taught_him()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var skill = game.State.Party.Slots.Where(m => m.OccupiesSlot).Max(m => m[Skill.Artifice]);
        Be(game, "slutsk", 7, 1, 12, 1420);
        Assert.Equal(game.Mods.Cards.NumberOf(Wayside, 374), Play(game, Wayside, 373, 50, 1));
        Assert.Equal(1, Met(game, "smith"));
        Assert.Equal(12, Play(game, Wayside, 374, 50, 2));
        Assert.Equal(skill + 4, game.State.Party.Slots.Where(m => m.OccupiesSlot).Max(m => m[Skill.Artifice]));
        Assert.Equal(2, Met(game, "smith"));
    }
}
