using System.Text.Json;
using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.Battles;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Events;
using Darklands.Core.Rules;
using Darklands.Presentation;
using Darklands.Simulation;
using Darklands.Simulation.Mods;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <content>The battle of Grünwald, 15 July 1410 (stories/grunwald, cards 366 to 378).</content>
public sealed partial class StoryTests
{
    private const string Grunwald = "grunwald";

    private static int Of1410(Journey game, string state) => ModStates.Of(game.State, Grunwald).Read(state, null, ModStates.HourNumber(game.State.Date));

    private static void Set1410(Journey game, string state, int value) => ModStates.Of(game.State, Grunwald).Write(state, null, value, null);

    private static string? Told1410(Journey game) => ModStates.Of(game.State, Grunwald).Quests.GetValueOrDefault("field")?.Entry;

    // which card of ours an arrival at Gilgenburg opens: 0 the village's own
    private static int AtGilgenburg(Journey game, int month, int day, int hour, int year = 1410)
    {
        Be(game, "gilgenburg", month, day, hour, year);
        var arrivals = new ModArrivals(game.Mods.Arrivals.Where(a => a.Mod == Grunwald).ToList(), new CardContext(game.State, game.World, new Choices()));
        return arrivals.At(Town("gilgenburg")) is { } card ? Enumerable.Range(366, 20).First(n => game.Mods.Cards.NumberOf(Grunwald, n) == card) : 0;
    }

    // plays on from card to card of the story, as the game does, until one of the game's own comes
    private static int Chain(Journey game, int card, ICardScreen screen, int roll, Func<int>? battle = null)
    {
        var next = game.Mods.Cards.NumberOf(Grunwald, card)!.Value;
        while (game.Mods.Cards.Find(next) is { } own && next >= 366)
        {
            next = own.Run(Context(game, screen, roll, battle));
        }
        return next;
    }

    private static int Chain(Journey game, int card, int roll, int battle, params int[] choices)
    {
        var screen = new Choices(choices);
        var next = Chain(game, card, screen, roll, () => battle);
        Assert.Equal(choices.Length, screen.Taken);
        return next;
    }

    // takes the line it is told as long as it is told, then the first that can be taken, and remembers where it could have gone otherwise
    private sealed class Explorer(int[] told, HashSet<int> seen) : ICardScreen
    {
        public List<(int Taken, List<int> Open)> Path { get; } = [];

        public void Show(string cardName, string picture)
        {
        }

        public void ShowPicture(string picture)
        {
        }

        public void Text(int block, TextFrame frame = TextFrame.OnPicture) => seen.Add(block);

        public int Choose(int block, IReadOnlyList<OptionState> options, Func<int, OptionHint>? hint = null)
        {
            seen.Add(block);
            var open = Enumerable.Range(0, options.Count).Where(i => options[i] == OptionState.Enabled).ToList();
            Assert.NotEmpty(open);
            Assert.True(Path.Count < 40, "the story goes round in a circle");
            var taken = Path.Count < told.Length ? told[Path.Count] : open[0];
            Path.Add((taken, open));
            return taken;
        }

        public void Post(GameMessage message)
        {
        }

        public void Tell(GameText message, int member = OptionHint.WholeParty)
        {
        }

        public void PassTime(int hours)
        {
        }
    }

    // every way through one card, with every test passed or failed and every fight ended in every way; where each led, and what was said
    private static HashSet<int> Every(int card, Action<Journey> ready, Action<Journey, int> then, bool fights = true, string story = Grunwald)
    {
        HashSet<int> seen = [];
        foreach (var roll in new[] { 0, 99 })
        {
            foreach (var battle in fights ? new[] { Won, Fled, (int)BattleResult.Lost } : [Won])
            {
                Stack<int[]> ways = new([[]]);
                while (ways.TryPop(out var told))
                {
                    var game = new Journey();
                    ready(game);
                    var screen = new Explorer(told, seen);
                    var next = game.Mods.Cards.Find(game.Mods.Cards.NumberOf(story, card)!.Value)!.Run(Context(game, screen, roll, () => battle));
                    // Gilgenburg has two pictures, before the fire and after it
                    if (story == Grunwald && card == 368 && next == game.Mods.Cards.NumberOf(Grunwald, 378))
                    {
                        next = game.Mods.Cards.Find(next)!.Run(Context(game, screen, roll));
                    }
                    then(game, Enumerable.Range(366, 20).FirstOrDefault(n => game.Mods.Cards.NumberOf(story, n) == next, next));
                    for (var i = told.Length; i < screen.Path.Count; i++)
                    {
                        foreach (var other in screen.Path[i].Open.Where(o => o != screen.Path[i].Taken))
                        {
                            ways.Push([.. screen.Path.Take(i).Select(p => p.Taken), other]);
                        }
                    }
                }
            }
        }
        return seen;
    }

    // the pages of a card that say something
    private static int Texts(int card, string story = Grunwald)
    {
        Assert.Contains(Stories, s => s.Id == story);
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "stories", story, "mod.json")), new() { CommentHandling = JsonCommentHandling.Skip });
        return json.RootElement.GetProperty("cards").EnumerateArray().First(c => c.GetProperty("number").GetInt32() == card)
            .GetProperty("pages").EnumerateArray().Count(p => p.TryGetProperty("text", out _));
    }

    [Fact]
    public void The_towns_Grunwald_speaks_of_keep_their_numbers() =>
        Assert.Equal((9, 19, 20, 28), (Town("vilnius"), Town("raseiniai"), Town("varniai"), Town("smolensk")));

    [Fact]
    public void The_towns_hear_of_it_in_June_and_the_inns_take_over_from_the_war()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var (town, day, comes) in new[] { ("kaunas", 2, false), ("kaunas", 3, true), ("grodno", 20, true), ("trakai", 20, true), ("riga", 20, false) })
        {
            var game = new Journey();
            Be(game, town, 6, 1, 10, 1410);
            var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == Grunwald).ToList(), new CardContext(game.State, game.World, new Choices()));
            Assert.Null(events.AtMenu(0x06));
            Be(game, town, 6, day, 10, 1410);
            Assert.Equal(comes ? game.Mods.Cards.NumberOf(Grunwald, 366) : null, events.AtMenu(0x06));
        }
        var inn = new Journey();
        foreach (var (year, month, day, ours) in new[] { (1410, 6, 2, false), (1410, 6, 3, true), (1410, 7, 12, true), (1410, 8, 1, true), (1411, 1, 5, true), (1411, 6, 1, true), (1412, 1, 1, false) })
        {
            Be(inn, "kaunas", month, day, 10, year);
            Assert.Equal(ours, Lines(inn, Grunwald, 0x1D).Count == 1);
            Assert.Equal(!ours && year < 1412, WarLines(inn, 0x1D).Contains(381));
            Play(inn, Grunwald, 367, 0);
        }
    }

    [Theory]
    [InlineData(7, 8, 12, 1410, 0)]
    [InlineData(7, 9, 12, 1410, 368)]
    [InlineData(7, 18, 23, 1410, 368)]
    [InlineData(7, 19, 0, 1410, 376)]
    [InlineData(9, 30, 12, 1410, 376)]
    [InlineData(10, 1, 12, 1410, 0)]
    [InlineData(3, 11, 12, 1413, 0)]
    [InlineData(3, 12, 12, 1413, 377)]
    [InlineData(8, 1, 12, 1430, 377)]
    public void Gilgenburg_knows_the_day(int month, int day, int hour, int year, int card)
    {
        if (Files is not null)
        {
            Assert.Equal(card, AtGilgenburg(new Journey(), month, day, hour, year));
        }
    }

    // whenever the party comes, and whatever it does there, it is never too late for the storm by waiting, and never lands on a wrong day
    [Fact]
    public void The_road_to_Gilgenburg_leads_to_the_storm_the_dawn_or_the_field()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var (day, hour, ahead) in from d in Enumerable.Range(9, 10)
                                           from h in d is < 13 or > 15 ? new[] { 0, 20, 21 } : [0, 3, 4, 8, 9, 17, 18, 20, 21, 23]
                                           let at = (d * 100) + h
                                           select (d, h, at < 1504 ? 369 : at < 1509 ? 370 : 373))
        {
            HashSet<int> led = [];
            Every(368, game => Assert.Equal(368, AtGilgenburg(game, 7, day, hour)), (game, next) =>
            {
                led.Add(next);
                var now = (game.State.Date.Day * 100) + game.State.Date.Hour;
                if (next == 369)
                {
                    Assert.InRange(now, 1421, 1503);
                }
                else if (next == 373)
                {
                    Assert.True(now >= 1518);
                }
            }, fights: false);
            Assert.Contains(ahead, led);
            Assert.All(led, l => Assert.True(l == ahead || l == 12, $"{day} July, {hour}: {l}"));
        }
    }

    [Fact]
    public void Every_choice_before_the_field_leads_on_and_every_text_is_reached()
    {
        if (Files is null)
        {
            return;
        }
        Assert.Equal(Texts(369), Every(369, g => Be(g, "gilgenburg", 7, 14, 21, 1410), (g, next) =>
        {
            Assert.Equal((370, 15, 4, "storm"), (next, (int)g.State.Date.Day, (int)g.State.Date.Hour, Told1410(g)));
            Assert.InRange(Of1410(g, "cellar"), 1, 6);
        }).Count);

        HashSet<int> dawn = [];
        foreach (var started in new[] { true, false })
        {
            dawn.UnionWith(Every(370, g =>
            {
                Be(g, "gilgenburg", 7, 15, 8, 1410);
                if (started)
                {
                    Play(g, Grunwald, 369, 0, 3);
                    Be(g, "gilgenburg", 7, 15, 4, 1410);
                }
            }, (g, next) => Assert.Equal((371, Of1410(g, "side") != 4), (next, Of1410(g, "straw") != 0))));
        }
        Assert.Equal(Texts(370), dawn.Count);

        HashSet<int> wing = [];
        foreach (var side in Enumerable.Range(1, 4))
        {
            wing.UnionWith(Every(371, g =>
            {
                Be(g, "gilgenburg", 7, 15, 4, 1410);
                Set1410(g, "side", side);
            }, (g, next) =>
            {
                Assert.True(next is 372 or 373);
                Assert.Equal(next == 372 ? 15 : 16, g.State.Date.Day);
                Assert.InRange((int)g.State.Date.Hour, next == 372 ? 8 : 6, next == 372 ? 15 : 6);
            }));
        }
        Assert.Equal(Texts(371), wing.Count);

        HashSet<int> wagons = [];
        foreach (var straw in new[] { 0, 1 })
        {
            wagons.UnionWith(Every(372, g =>
            {
                Be(g, "gilgenburg", 7, 15, 9, 1410);
                Set1410(g, "straw", straw);
            }, (g, next) => Assert.True(next == 373 && (g.State.Date.Day, g.State.Date.Hour) is (15, 18) or (16, 6))));
        }
        Assert.Equal(Texts(372), wagons.Count);
    }

    [Fact]
    public void The_field_has_three_days_and_then_it_is_left()
    {
        if (Files is null)
        {
            return;
        }
        HashSet<int> seen = [];
        foreach (var (day, hour, started, most) in new[] { (15, 18, true, 3), (16, 6, true, 3), (18, 12, false, 1), (18, 20, false, 0) })
        {
            foreach (var fought in day == 16 ? new[] { 0 } : [1])
            {
                seen.UnionWith(Every(373, g =>
                {
                    Be(g, "gilgenburg", 7, day, hour, 1410);
                    Set1410(g, "fought", fought);
                    if (started)
                    {
                        Set1410(g, "side", 1);
                    }
                }, (g, next) =>
                {
                    Assert.Equal((12, fought == 1 ? "fought" : "seen"), (next, Told1410(g)));
                    Assert.True(ModStates.Of(g.State, Grunwald).Quests["field"].Status == QuestStatus.Done);
                    Assert.True(g.State.Date.Day <= 19);
                    var done = new[] { "master", "carried", "purses" }.Sum(n => Of1410(g, n));
                    Assert.InRange(done, 0, most);
                    // the place is a burned village from then on
                    Assert.Equal(376, AtGilgenburg(g, 7, 18, 12));
                }, fights: false));
            }
        }
        Assert.Equal(Texts(373), seen.Count);
    }

    [Fact]
    public void What_the_party_did_comes_back()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var (choice, roll, cellar, standing) in new[] { (0, 0, 1, 1), (1, 0, 3, 0), (2, 0, 2, -1), (3, 0, 4, 0), (0, 99, 5, 0), (1, 99, 6, 0) })
        {
            var game = new Journey();
            Be(game, "gilgenburg", 7, 14, 21, 1410);
            Play(game, Grunwald, 369, roll, choice);
            Assert.Equal(cellar, Of1410(game, "cellar"));
            Be(game, "kaunas", 9, 10, 10, 1410);
            var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == Grunwald).ToList(), new CardContext(game.State, game.World, new Choices()));
            Assert.Null(events.AtMenu(0x06));
            Be(game, "kaunas", 9, 20, 10, 1410);
            Assert.Equal(cellar < 4 ? game.Mods.Cards.NumberOf(Grunwald, 374) : null, events.AtMenu(0x06));
            if (cellar < 4)
            {
                var before = Known(game, "kaunas");
                Play(game, Grunwald, 374, 0);
                Assert.Equal(standing, Math.Sign(Known(game, "kaunas") - before));
            }
        }

        var carter = new Journey();
        Be(carter, "gilgenburg", 7, 15, 9, 1410);
        Set1410(carter, "straw", 1);
        Play(carter, Grunwald, 372, 0, 2);
        Be(carter, "kaunas", 10, 20, 10, 1410);
        Assert.Equal(carter.Mods.Cards.NumberOf(Grunwald, 375), new ModEvents(carter.Mods.Events.Where(e => e.Mod == Grunwald).ToList(), new CardContext(carter.State, carter.World, new Choices())).OnTheRoad());
        Assert.Equal(12, Play(carter, Grunwald, 375, 0));
    }

    [Fact]
    public void The_chapel_is_passed_once()
    {
        if (Files is null)
        {
            return;
        }
        var stranger = new Journey();
        Assert.Equal(377, AtGilgenburg(stranger, 5, 1, 12, 1413));
        Assert.Equal(133, Play(stranger, Grunwald, 377, 0));
        Assert.Equal(0, AtGilgenburg(stranger, 5, 1, 12, 1413));
        foreach (var choice in Enumerable.Range(0, 3))
        {
            var game = new Journey();
            Be(game, "gilgenburg", 7, 16, 10, 1410);
            Play(game, Grunwald, 373, 0, 5);
            game.State.Party.Purse = Money.From(0, 2, 0);
            Assert.Equal(377, AtGilgenburg(game, 5, 1, 12, 1413));
            Assert.Equal(133, Play(game, Grunwald, 377, 0, choice));
        }
    }

    // from the lantern to the last fire in one go, as a player would
    [Fact]
    public void A_party_goes_through_the_whole_of_it()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var (s, leader) = (game.State, game.Leader);
        Assert.Equal(368, AtGilgenburg(game, 7, 10, 12));
        var (fame, virtue, purse) = (s.Party.Fame, leader[Skill.Virtue], s.Party.Purse.TotalPfennigs);
        // wait; out of the cellar; with the Tatars; ask, and stay with Smolensk; over the wagons; the Master, the church, the fire; the army leaves
        Assert.Equal(12, Chain(game, 368, 0, Won, 1, 0, 1, 2, 1, 0, 0, 1, 2, 0));
        Assert.Equal((1, 2, 2, 1), (Of1410(game, "cellar"), Of1410(game, "side"), Of1410(game, "wing"), Of1410(game, "wagons")));
        Assert.Equal((19, "fought"), ((int)s.Date.Day, Told1410(game)));
        Assert.Equal(10 + 25 + 25 + 3, s.Party.Fame - fame);
        Assert.Equal(virtue + 2, leader[Skill.Virtue]);
        Assert.Equal(5 * 240, s.Party.Purse.TotalPfennigs - purse);
        Assert.True(Known(game, "smolensk") >= 10 && Known(game, "raseiniai") >= 10 && Known(game, "vilnius") >= 5);
        Assert.Equal(376, AtGilgenburg(game, 7, 20, 12));
    }
}
