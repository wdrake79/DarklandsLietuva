using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.Battles;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Rules;
using Darklands.Simulation;
using Darklands.Simulation.Mods;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <content>The Song of the Swans, 1409 to 1410 (stories/swans, cards 366 to 382).</content>
public sealed partial class StoryTests
{
    private const string Swans = "swans", HalfSash = "swans:half-sash", Sash = "swans:sash";

    private static int Sung(Journey game, string state) => ModStates.Of(game.State, Swans).Read(state, null, ModStates.HourNumber(game.State.Date));

    private static void Sing(Journey game, params (string State, int Value)[] values)
    {
        foreach (var (state, value) in values)
        {
            ModStates.Of(game.State, Swans).Write(state, null, value, null);
        }
    }

    private static (string? Entry, QuestStatus? Status) Song(Journey game) =>
        ModStates.Of(game.State, Swans).Quests.GetValueOrDefault("song") is { } quest ? (quest.Entry, quest.Status) : (null, null);

    private static int AtNemunaitis(Journey game, int year, int month, int day, int hour = 12)
    {
        Be(game, "nemunaitis", month, day, hour, year);
        var arrivals = new ModArrivals(game.Mods.Arrivals.Where(a => a.Mod == Swans).ToList(), new CardContext(game.State, game.World, new Choices()));
        return arrivals.At(Town("nemunaitis")) is { } card ? Enumerable.Range(366, 20).First(n => game.Mods.Cards.NumberOf(Swans, n) == card) : 0;
    }

    private static int SwanEvent(Journey game, bool road)
    {
        var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == Swans).ToList(), new CardContext(game.State, game.World, new Choices()));
        var card = road ? events.OnTheRoad() : events.AtMenu(0x06);
        return card is null ? 0 : Enumerable.Range(366, 20).First(n => game.Mods.Cards.NumberOf(Swans, n) == card);
    }

    private static void Give(Journey game, string item) =>
        Assert.True(new CardAction.GiveItem(item.StartsWith("item:", StringComparison.Ordinal) ? int.Parse(item[5..], System.Globalization.CultureInfo.InvariantCulture) : game.Code("item", item), 1, null, CardWho.Leader)
            .Apply(new CardContext(game.State, game.World, new Choices())));

    // in anybody's pack: the party may give the sash to whom it likes
    private static int Packs(Journey game, string item) =>
        Enumerable.Range(0, game.State.Party.Slots.Count).Where(m => game.State.Party.Slots[m] is not null).Sum(m => Inventory.Count(game.State, m, game.Code("item", item)));

    // the party on its way with him in May 1410, the half sash in a pack; the fifth place is free
    private static Journey WithJonas()
    {
        var game = new Journey();
        Assert.Equal(368, AtNemunaitis(game, 1410, 5, 1));
        Assert.Equal(12, Play(game, Swans, 368, 0, 1, 0));
        Assert.Equal((2, 1, "with"), (Sung(game, "brother"), Packs(game, HalfSash), Song(game).Entry));
        return game;
    }

    [Theory]
    [InlineData(1409, 4, 30, 0)]
    [InlineData(1409, 5, 1, 367)]
    [InlineData(1410, 3, 31, 367)]
    [InlineData(1410, 4, 1, 368)]
    [InlineData(1410, 6, 2, 368)]
    [InlineData(1410, 6, 3, 369)]
    [InlineData(1410, 8, 8, 369)]
    [InlineData(1410, 8, 9, 370)]
    [InlineData(1410, 12, 20, 370)]
    [InlineData(1411, 1, 2, 0)]
    public void Nemunaitis_knows_the_day(int year, int month, int day, int card)
    {
        if (Files is null)
        {
            return;
        }
        Assert.Equal(card, AtNemunaitis(new Journey(), year, month, day));
        Assert.Equal(0, AtNemunaitis(new Journey(), year, month, day, 23));
    }

    [Fact]
    public void Every_choice_leads_on_and_every_text_is_reached()
    {
        if (Files is null)
        {
            return;
        }
        void All(int card, (int Year, int Month, int Day) date, int[] leads, params Action<Journey>[] ways)
        {
            HashSet<int> seen = [];
            foreach (var way in ways)
            {
                seen.UnionWith(Every(card, g =>
                {
                    Be(g, "nemunaitis", date.Month, date.Day, 12, date.Year);
                    ModStates.Of(g.State, Swans).Write("met", null, 0, null);
                    way(g);
                }, (g, next) => Assert.Contains(next, leads), fights: card == 371, story: Swans));
            }
            Assert.True(Texts(card, Swans) == seen.Count, $"card {card}: {seen.Count} of {Texts(card, Swans)}");
        }

        void Rich(Journey g) => g.State.Party.Purse = Money.From(9, 0, 0);
        All(367, (1409, 6, 1), [133], _ => { }, g => Sing(g, ("met", 1)));
        All(368, (1410, 5, 1), [12, 133], g =>
        {
            Rich(g);
            Give(g, "item:3");
            Give(g, "item:42");
        }, g => PartyRules.AddMember(g.State, "Wolf Bauer", "Wolf", "F01", 100, 7));
        All(369, (1410, 7, 1), [133], _ => { }, g => Sing(g, ("brother", 1)));
        All(370, (1410, 9, 1), [12, 133], _ => { }, g => Give(g, HalfSash), g => Saints.Learn(g.State, g.State.Party.LeaderIndex, g.Code("saint", Rite)), g => Give(g, "amber-road:oak-token"));
        All(371, (1410, 7, 16), [0], g => Sing(g, ("brother", 4)), g => Sung1410(g, 1, 0), g => Sung1410(g, 1, 1), g => Sung1410(g, 3, 0), g =>
        {
            // sharp eyes find him with any roll, so that the later rolls can fail
            Sung1410(g, 3, 0);
            g.Leader[Attribute.Perception] = 99;
        });
        All(372, (1410, 7, 25), [12], g => Sing(g, ("brother", 6)), g => Sing(g, ("brother", 6), ("healer", 1)));
        All(373, (1410, 8, 1), [133], g => Sing(g, ("brother", 6)));
        All(374, (1410, 6, 5), [0], g => Sing(g, ("brother", 2)));
        All(375, (1410, 6, 5), [0], g => Sing(g, ("brother", 2)));
        All(382, (1410, 5, 5), [0], g => Sing(g, ("brother", 2)));
        All(376, (1410, 6, 16), [0], g => Sing(g, ("brother", 2)));
        All(377, (1410, 9, 5), [0], _ => { }, g => Give(g, HalfSash));
        All(378, (1410, 9, 9), [133], _ => { });
        All(379, (1410, 9, 9), [12, 133], _ => { }, g => Give(g, Sash), g => Sing(g, ("body", 1)), g => Sing(g, ("ours", 1)));
        All(380, (1410, 11, 1), [0], _ => { });
        All(381, (1410, 9, 1), [12, 133], _ => { }, g => Sing(g, ("hid", 1)));

        void Sung1410(Journey g, int brother, int armed)
        {
            Rich(g);
            Give(g, HalfSash);
            Sing(g, ("brother", brother), ("armed", armed));
        }
    }

    [Fact]
    public void The_brother_who_was_brought_to_Grodno_comes_home()
    {
        if (Files is null)
        {
            return;
        }
        var game = WithJonas();
        var (s, leader) = (game.State, game.Leader);
        Be(game, "grodno", 6, 5, 10, 1410);
        Assert.Equal(374, SwanEvent(game, road: false));
        Play(game, Swans, 374, 0);
        Assert.Equal((3, 4), (Sung(game, "brother"), s.Party.Slots.Count(p => p is not null)));

        // the field of Grünwald leads here with the sash in the pack, and not without it
        Be(game, "gilgenburg", 7, 16, 8, 1410);
        s.Party.Purse = Money.From(9, 0, 0);
        Assert.Equal(game.Mods.Cards.NumberOf(Swans, 371), Play(game, Grunwald, 373, 0, 3));
        Play(game, Swans, 371, 0, 2, 0);
        Assert.Equal((6, 0, 1, 17), (Sung(game, "brother"), Packs(game, HalfSash), Sung(game, "healer"), (int)s.Date.Day));
        Be(game, "alytus", 7, 23, 12, 1410);
        Assert.Equal(372, SwanEvent(game, road: true));
        Play(game, Swans, 372, 0);

        Assert.Equal(373, AtNemunaitis(game, 1410, 8, 2, 23));
        var (fame, virtue) = (s.Party.Fame, leader[Skill.Virtue]);
        Assert.Equal(133, Play(game, Swans, 373, 0));
        Assert.Equal((25, 2, 1), (s.Party.Fame - fame, leader[Skill.Virtue] - virtue, Packs(game, Sash)));
        Assert.Equal(("home", QuestStatus.Done), Song(game));
        Assert.Equal(0, AtNemunaitis(game, 1410, 9, 1));
        Assert.Equal(0, SwanEvent(game, road: true));
    }

    [Fact]
    public void The_brother_who_rode_alone_is_found_by_the_list()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var lost in new[] { false, true })
        {
            var game = new Journey();
            AtNemunaitis(game, 1410, 5, 1);
            Play(game, Swans, 368, 0, 0, 2);
            Assert.Equal((1, 1), (Sung(game, "brother"), Packs(game, HalfSash)));
            Assert.Equal(369, AtNemunaitis(game, 1410, 7, 1));
            Assert.Equal(370, AtNemunaitis(game, 1410, 8, 20));
            Play(game, Swans, 370, 0, 0);
            Assert.Equal(1, Packs(game, HalfSash));
            Assert.Equal(0, AtNemunaitis(game, 1410, 8, 21));
            Be(game, "grodno", 8, 30, 10, 1410);
            Assert.Single(Lines(game, Swans, 0x34));
            if (lost)
            {
                Assert.True(new CardAction.TakeItem(game.Code("item", HalfSash), 1, CardWho.Anyone).Apply(new CardContext(game.State, game.World, new Choices())));
            }
            Play(game, Swans, 377, 0);
            Assert.Empty(Lines(game, Swans, 0x34));
            Assert.Equal(lost ? 378 : 379, AtNemunaitis(game, 1411, 2, 1));
            if (lost)
            {
                Play(game, Swans, 378, 0);
                Assert.Equal(("unknown", QuestStatus.Failed), Song(game));
            }
            else
            {
                // the lie, and the nine days; and in time somebody comes who was there
                var virtue = game.Leader[Skill.Virtue];
                Play(game, Swans, 379, 0, 1, 0);
                Assert.Equal((virtue, 10, "mourned"), (game.Leader[Skill.Virtue], (int)game.State.Date.Day, Song(game).Entry));
                Be(game, "kaunas", 3, 17, 10, 1411);
                Assert.Equal(0, SwanEvent(game, road: false));
                Be(game, "kaunas", 3, 20, 10, 1411);
                Assert.Equal(380, SwanEvent(game, road: false));
            }
            Assert.Equal(0, AtNemunaitis(game, 1411, 4, 1));
        }
    }

    [Fact]
    public void He_does_not_wait_for_ever_and_the_one_held_back_does_not_ride()
    {
        if (Files is null)
        {
            return;
        }
        var late = WithJonas();
        Be(late, "kaunas", 6, 15, 12, 1410);
        Assert.Equal(0, SwanEvent(late, road: true));
        Be(late, "kaunas", 6, 16, 12, 1410);
        Assert.Equal(376, SwanEvent(late, road: true));
        Play(late, Swans, 376, 0);
        Assert.Equal((1, 4), (Sung(late, "brother"), late.State.Party.Slots.Count(p => p is not null)));
        Assert.Equal(0, SwanEvent(late, road: true));

        // he fell on the road beside the party
        var fallen = WithJonas();
        new CardContext(fallen.State, fallen.World, new Choices()).DeleteMember(CardAction.JoinParty.Find(fallen.State));
        Be(fallen, "kaunas", 5, 5, 12, 1410);
        Assert.Equal(375, SwanEvent(fallen, road: true));
        Play(fallen, Swans, 375, 0);
        Assert.Equal((5, 1, 1), (Sung(fallen, "brother"), Sung(fallen, "ours"), Packs(fallen, Sash)));
        Assert.Equal(379, AtNemunaitis(fallen, 1410, 5, 9));

        // or was sent away at an inn
        var sent = WithJonas();
        new CardContext(sent.State, sent.World, new Choices()).DeleteMember(CardAction.JoinParty.Find(sent.State));
        Be(sent, "kaunas", 5, 5, 12, 1410);
        Assert.Equal(382, SwanEvent(sent, road: false));
        Play(sent, Swans, 382, 0);
        Assert.Equal((1, 0, 1), (Sung(sent, "brother"), SwanEvent(sent, road: true), Packs(sent, HalfSash)));

        foreach (var (choice, hid) in new[] { (2, 0), (3, 1) })
        {
            var held = new Journey();
            AtNemunaitis(held, 1410, 5, 1);
            Assert.Equal(12, Play(held, Swans, 368, 0, choice));
            Assert.Equal((4, hid, 0), (Sung(held, "brother"), Sung(held, "hid"), Packs(held, HalfSash)));
            Assert.Equal(0, AtNemunaitis(held, 1410, 7, 20));
            Assert.Equal(381, AtNemunaitis(held, 1410, 8, 9));
            Play(held, Swans, 381, 0, 0);
            Assert.Equal(("stranger", QuestStatus.Done), Song(held));
            Assert.Equal(0, AtNemunaitis(held, 1410, 10, 9));
        }
    }

    [Fact]
    public void The_swans_are_seen_once_from_May_1409()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Be(game, "kaunas", 4, 30, 12, 1409);
        Assert.Equal(0, SwanEvent(game, road: true));
        Be(game, "kaunas", 5, 1, 12, 1409);
        Assert.Equal(366, SwanEvent(game, road: true));
        Play(game, Swans, 366, 0);
        Assert.Equal("swans", Song(game).Entry);
        Assert.Equal(0, SwanEvent(game, road: true));
        Assert.Equal(367, AtNemunaitis(game, 1409, 5, 20));
    }
}
