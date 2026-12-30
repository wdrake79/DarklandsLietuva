using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.Battles;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Rules;
using Darklands.Core.World;
using Darklands.Core.Worlds;
using Darklands.Simulation;
using Darklands.Simulation.Mods;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <content>Sixty Names: the revolt of 1418 against Vytautas (stories/samogitia, cards 385 to 397).</content>
public sealed partial class StoryTests
{
    private const string Complaint = "samogitia:complaint";

    private const int Won = (int)BattleResult.Won, Fled = (int)BattleResult.Fled;

    private static int Named(Journey game, string state) => ModStates.Of(game.State, War).Read(state, null, ModStates.HourNumber(game.State.Date));

    private static string? Told1418(Journey game) => ModStates.Of(game.State, War).Quests.GetValueOrDefault("names")?.Entry;

    private static int Known(Journey game, string town) => game.State.Locations[Town(town)].Reputation;

    private static List<int> WarLines(Journey game, int menu) =>
        [.. (new ModAttachments(game.Mods.Attachments.Where(a => a.Mod == War).ToList(), new CardContext(game.State, game.World, new Choices())).At(menu) ?? [])
            .Select(l => Enumerable.Range(366, 40).First(n => game.Mods.Cards.NumberOf(War, n) == l.Card))];

    private static void Be(Journey game, string town, int month, int day, int hour = 10, int year = 1418)
    {
        SetDate(game, year, month, day, hour);
        game.State.CurrentLocation = Town(town);
    }

    // at the clerk's table in September; `eve` and `complaint` as the summer left them
    private static Journey AtTheTable(int complaint, int eve = 0)
    {
        var game = new Journey();
        ModStates.Of(game.State, War).Write("complaint", null, complaint, null);
        ModStates.Of(game.State, War).Write("eve", null, eve, null);
        Be(game, "raseiniai", 9, 5);
        Play(game, War, 397, 0);
        Assert.Equal("summoned", Told1418(game));
        Assert.Contains(392, WarLines(game, 0x06));
        Assert.DoesNotContain(385, WarLines(game, 0x06));
        return game;
    }

    // `reputation` with "at" takes a town by its number on the map it is played on; a new town must not move these
    [Fact]
    public void The_towns_the_revolt_speaks_of_keep_their_numbers() =>
        Assert.Equal((9, 19, 20), (Town("vilnius"), Town("raseiniai"), Town("varniai")));

    [Theory]
    [InlineData(0, 3, "given")]
    [InlineData(1, 4, "bare")]
    public void The_complaint_goes_to_Kesgaila_with_names_or_without(int cut, int state, string entry)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Be(game, "raseiniai", 4, 30);
        Assert.Contains(367, WarLines(game, 0x06));
        Be(game, "raseiniai", 5, 1);
        Assert.Equal([385], WarLines(game, 0x06));
        Play(game, War, 385, 0, 0);
        Assert.Equal((1, "asked"), (game.Carried(Complaint), Told1418(game)));
        Be(game, "varniai", 5, 10);
        Assert.Equal([386], WarLines(game, 0x1B));
        Play(game, War, 386, 0, cut);
        Assert.Equal((0, state, entry), (game.Carried(Complaint), Named(game, "complaint"), Told1418(game)));
        Assert.InRange(Known(game, "raseiniai"), cut == 0 ? 5 : 0, cut == 0 ? 14 : 0);
        Assert.Empty(WarLines(game, 0x1B));
    }

    [Fact]
    public void A_complaint_that_is_lost_does_not_end_the_quest()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Be(game, "raseiniai", 5, 1);
        // roll 99: the farmers will not cut off their names, and the party takes it as it is
        Play(game, War, 385, 99, 1);
        Assert.Equal(1, Named(game, "complaint"));
        Inventory.Take(game.State, game.State.Party.LeaderIndex, game.Code("item", Complaint));
        Assert.Equal(0, game.Carried(Complaint));
        Be(game, "varniai", 5, 10);
        Play(game, War, 386, 0);
        Assert.Equal((5, "lost"), (Named(game, "complaint"), Told1418(game)));
        Be(game, "raseiniai", 9, 5);
        Play(game, War, 392, 0, 0);
        Assert.Equal("elder", Told1418(game));
    }

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(1, 0, 2)]
    [InlineData(2, 0, 3)]
    [InlineData(3, 0, 4)]
    [InlineData(4, 0, 5)]
    [InlineData(0, 99, 5)]
    [InlineData(1, 99, 5)]
    [InlineData(2, 99, 5)]
    public void The_church_burns_whatever_the_party_does(int choice, int roll, int eve)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        Be(game, "varniai", 6, 20);
        var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == War).ToList(), new CardContext(s, game.World, new Choices()));
        Assert.Null(events.AtMenu(0x06));
        Be(game, "varniai", 6, 23, 21);
        Assert.Equal(game.Mods.Cards.NumberOf(War, 387), events.AtMenu(0x06));
        foreach (var member in Enumerable.Range(0, 4))
        {
            s.Party.Slots[member][Attribute.DivineFavor] = 40;
        }
        var virtue = game.Leader[Skill.Virtue];
        Play(game, War, 387, roll, choice);
        Assert.Equal((eve, "burned", 24, 6), (Named(game, "eve"), Told1418(game), (int)s.Date.Day, (int)s.Date.Hour));
        // (and one point for the night that passes)
        Assert.Equal(1 + (eve switch { 1 => 55, 3 => 45, 4 => 15, _ => 40 }), (int)game.Leader[Attribute.DivineFavor]);
        Assert.Equal(virtue + (eve switch { 1 or 2 => 1, 4 => -2, _ => 0 }), game.Leader[Skill.Virtue]);
        Assert.InRange(Known(game, "varniai"), eve switch { 1 => -19, 4 => 10, _ => 0 }, eve switch { 1 => -10, 4 => 19, _ => 0 });
        Assert.InRange(Known(game, "raseiniai"), eve == 4 ? 10 : 0, eve == 4 ? 19 : 0);
        // the bishop and his priests remember who helped them
        Be(game, "vilnius", 7, 20);
        Assert.Equal(eve is 1 or 3 ? [394] : [], WarLines(game, 0x13));
        if (eve is 1 or 3)
        {
            Play(game, War, 394, 0);
            Assert.Equal(eve == 1, Saints.Knows(s, s.Party.LeaderIndex, 118));
        }
    }

    [Fact]
    public void The_old_man_takes_her_place_and_the_bench_stays_empty()
    {
        if (Files is null)
        {
            return;
        }
        var game = AtTheTable(3);
        Play(game, War, 392, 0, 0);
        Assert.Equal((1, "elder"), (Named(game, "names"), Told1418(game)));
        Assert.InRange(Known(game, "raseiniai"), 5, 14);
        Assert.Equal([385], WarLines(game, 0x06));
        Be(game, "raseiniai", 6, 1, year: 1425);
        Assert.Equal([385], WarLines(game, 0x06));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void Dead_men_go_on_the_list_or_the_party_is_caught_at_it(int complaint)
    {
        if (Files is null)
        {
            return;
        }
        var game = AtTheTable(complaint);
        var (fame, virtue) = (game.State.Party.Fame, game.Leader[Skill.Virtue]);
        // the line is there twice: a list from memory (the second) is easier to cheat than the complaint itself
        var line = complaint == 3 ? 1 : 2;
        Play(game, War, 392, 0, line);
        Assert.Equal((2, "dead"), (Named(game, "names"), Told1418(game)));
        Assert.InRange(Known(game, "raseiniai"), 20, 39);
        Assert.InRange(Known(game, "varniai"), 20, 39);
        Assert.Equal((10, 2), (game.State.Party.Fame - fame, game.Leader[Skill.Virtue] - virtue));
        // the living dead heal the party, but not every day
        Play(game, War, 385, 0);
        Assert.True(Holds(game, War, "nursed"));
        Play(game, War, 385, 0);

        game = AtTheTable(complaint);
        Assert.Equal(4, Play(game, War, 392, 99, line));
        Assert.Equal((3, "caught"), (Named(game, "names"), Told1418(game)));
        Assert.InRange(Known(game, "vilnius"), -39, -20);
        var states = ModCityStates.Of(game.State, game.Mods.CityStates, game.World.CreateLocations(), game.World.CreateLocations())!;
        Assert.Contains(states.At(Town("vilnius")), x => x.Id == "wanted");
    }

    [Theory]
    [InlineData(0, Won, 4)]
    [InlineData(99, Won, 4)]
    [InlineData(99, Fled, 6)]
    public void The_barn_is_opened_quietly_or_with_a_fight(int roll, int battle, int names)
    {
        if (Files is null)
        {
            return;
        }
        var game = AtTheTable(3);
        var screen = new Choices(3);
        game.Mods.Cards.Find(game.Mods.Cards.NumberOf(War, 392)!.Value)!.Run(new CardContext(game.State, game.World, screen) { Rolls = (_, _) => roll, Battle = (_, _, _) => battle });
        Assert.Equal((names, names == 4 ? "barn" : "failed"), (Named(game, "names"), Told1418(game)));
        if (names == 4)
        {
            Assert.InRange(Known(game, "raseiniai"), 15, 29);
            Assert.InRange(Known(game, "vilnius"), -39, -20);
        }
    }

    [Fact]
    public void Only_who_walked_with_the_crowd_can_name_the_guilty()
    {
        if (Files is null)
        {
            return;
        }
        var other = AtTheTable(3, eve: 5);
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Play(other, War, 392, 0, 4));
        Play(other, War, 392, 0, 5);
        Assert.Equal(0, Named(other, "names"));

        var game = AtTheTable(3, eve: 4);
        game.State.Party.Purse = Money.From(0, 0, 0);
        Play(game, War, 392, 0, 4);
        Assert.Equal((5, "guilty", 15L * 240), (Named(game, "names"), Told1418(game), game.State.Party.Purse.TotalPfennigs));
        Assert.InRange(Known(game, "vilnius"), 15, 29);
        Assert.InRange(Known(game, "raseiniai"), -49, -40);
        Assert.InRange(Known(game, "varniai"), -49, -40);
        foreach (var (month, year, shut) in new[] { (10, 1418, true), (8, 1419, true), (10, 1419, false) })
        {
            SetDate(game, year, month, 1);
            var states = ModCityStates.Of(game.State, game.Mods.CityStates, game.World.CreateLocations(), game.World.CreateLocations())!;
            Assert.Equal(shut, states.At(Town("raseiniai")).Any(x => x.Id == "shutDoors"));
        }
    }

    [Fact]
    public void The_year_goes_on_without_the_party_and_only_in_the_east()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var abroad in new[] { true, false })
        {
            var game = new Journey(abroad);
            var s = game.State;
            var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == War).ToList(), new CardContext(s, game.World, new Choices()));
            var seen = new List<string>();
            foreach (var (month, day) in new[] { (5, 1), (6, 23), (6, 27), (9, 2), (9, 22), (10, 20) })
            {
                SetDate(game, 1418, month, day);
                (s.CurrentLocation, s.MapPosition) = (GameState.Wilderness, new(s.Locations[Town("kaunas")].X, s.Locations[Town("kaunas")].Y + 1));
                while (events.OnTheRoad() is { } card)
                {
                    var number = Enumerable.Range(366, 32).First(n => game.Mods.Cards.NumberOf(War, n) == card);
                    seen.Add($"{month}: {number}");
                    Play(game, War, number, 0);
                    ModStates.SetEncounterUnderWay(s, false);
                }
            }
            Assert.Equal(abroad ? ["6: 388", "9: 397", "9: 397"] : [], seen);
            if (abroad)
            {
                Assert.Equal((7, "missed"), (Named(game, "names"), Told1418(game)));
            }
        }
    }

    [Theory]
    [InlineData(5, 15, 1418, "newChurch", "")]
    [InlineData(6, 10, 1418, "newChurch,uneasy", "")]
    [InlineData(6, 24, 1418, "churchBurned", "")]
    [InlineData(7, 15, 1418, "churchBurned", "refugees")]
    [InlineData(9, 1, 1418, "soldiers", "")]
    [InlineData(3, 31, 1419, "soldiers", "")]
    [InlineData(4, 1, 1419, "", "")]
    public void The_towns_change_through_the_year(int month, int day, int year, string samogitia, string kaunas)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        SetDate(game, year, month, day);
        var states = ModCityStates.Of(game.State, game.Mods.CityStates, game.World.CreateLocations(), game.World.CreateLocations())!;
        string At(string town) => string.Join(",", states.At(Town(town)).Select(x => x.Id).Where(x => x != "elders").Order());
        Assert.Equal((samogitia, samogitia, kaunas, kaunas), (At("raseiniai"), At("varniai"), At("kaunas"), At("memel")));
    }

    [Theory]
    [InlineData(0, 1, 0, 0)]
    [InlineData(1, -1, 1, 1)]
    [InlineData(2, 0, 0, 0)]
    public void The_guest_at_Veliuona_asks_once(int answer, int vilnius, int raseiniai, int virtue)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Be(game, "veliuona", 9, 30);
        Assert.Null(Arrival(game, Town("veliuona")));
        Be(game, "veliuona", 10, 2);
        Assert.Equal(game.Mods.Cards.NumberOf(War, 395), Arrival(game, Town("veliuona")));
        var had = game.Leader[Skill.Virtue];
        Assert.Equal(242, Play(game, War, 395, 0, answer));
        Assert.Equal((vilnius, raseiniai, virtue), (Math.Sign(Known(game, "vilnius")), Math.Sign(Known(game, "raseiniai")), game.Leader[Skill.Virtue] - had));
        Assert.Null(Arrival(game, Town("veliuona")));
    }

    // every line of the four meetings on the road, with luck and without
    [Fact]
    public void The_roads_of_that_summer_lead_back_to_the_map()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var (card, options) in new[] { (389, 4), (390, 4), (391, 3) })
        {
            for (var choice = 0; choice < options; choice++)
            {
                foreach (var roll in new[] { 0, 99 })
                {
                    var game = new Journey();
                    Be(game, "raseiniai", 7, 10);
                    Assert.Equal(TheMap, Play(game, War, card, roll, choice));
                }
            }
        }
        var free = AtTheTable(3);
        Play(free, War, 392, 0, 3);
        Assert.Equal(TheMap, Play(free, War, 393, 0));
    }
}
