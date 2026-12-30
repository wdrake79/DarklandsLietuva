using Attribute = Darklands.Core.Characters.Attribute;
using Darklands.Cards;
using Darklands.Content.Worlds;
using Darklands.Content;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Events;
using Darklands.Core.Randomness;
using Darklands.Core.Rules;
using Darklands.Core.Time;
using Darklands.Core.Worlds;
using Darklands.Core;
using Darklands.Persistence;
using Darklands.Presentation;
using Darklands.Simulation.Mods;
using Darklands.Simulation.Overland;
using Darklands.Simulation;

namespace Darklands.Battles.Tests;

/// <content>The last fire of Samogitia (stories/old-faith, cards 390 to 397): an ember of 1401, and what becomes of it until 1417.</content>
public sealed partial class StoryTests
{
    private const string Old = "old-faith";

    private const int MainStreet = 6, Church = 0x34, Village = 0x85;

    private static string? Entry(Journey game, string quest) => ModStates.Of(game.State, Old).Quests.GetValueOrDefault(quest)?.Entry;

    // the lines of the old faith alone: the uprisings have theirs in the same streets
    private static List<int> OldLines(Journey game, int menu) =>
        [.. (new ModAttachments(game.Mods.Attachments.Where(a => a.Mod == Old).ToList(), new CardContext(game.State, game.World, new Choices())).At(menu) ?? [])
            .Select(l => Enumerable.Range(366, 40).First(n => game.Mods.Cards.NumberOf(Old, n) == l.Card))];

    // the card of the old faith that comes by itself on the road now, or none
    private static int? Due(Journey game)
    {
        var card = new ModEvents(game.Mods.Events.Where(e => e.Mod == Old).ToList(), new CardContext(game.State, game.World, new Choices())).OnTheRoad();
        return card is null ? null : Enumerable.Range(366, 40).First(n => game.Mods.Cards.NumberOf(Old, n) == card);
    }

    private static int? Meets(Journey game, string place)
    {
        game.State.CurrentLocation = Town(place);
        var card = Arrival(game, game.State.CurrentLocation);
        return card is null ? null : Enumerable.Range(366, 40).First(n => game.Mods.Cards.NumberOf(Old, n) == card);
    }

    // the pot is taken on Satrija in the summer of 1401
    private static Journey WithThePot(int path = 0)
    {
        var game = new Journey();
        SetDate(game, 1401, 6, 1);
        game.State.Party.Purse = Money.From(20, 0, 0);
        game.Told.Write("path", null, path, null);
        game.Told.Write("standing", null, 10, null);
        Assert.Equal(390, Meets(game, "satrija"));
        Assert.Equal(TheMap, Play(game, Old, 390, 0, path == 2 ? [0, 0, 0] : [0, 0]));
        Assert.Equal((3, "asked"), (Value(game, "ember"), Entry(game, "ember")));
        Assert.Null(Meets(game, "satrija"));
        return game;
    }

    private static void Night(Journey game, int roll, params int[] choices)
    {
        TimePassage.AdvanceDays(game.State, 1);
        Assert.Equal(391, Due(game));
        Play(game, Old, 391, roll, choices);
        Assert.Null(Due(game));
    }

    [Theory]
    [InlineData(1401, 3, 12, false)]
    [InlineData(1401, 3, 13, true)]
    [InlineData(1404, 5, 21, true)]
    [InlineData(1404, 5, 22, false)]
    public void The_old_man_keeps_his_fire_while_Samogitia_is_up(int year, int month, int day, bool there)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Assert.Equal(317, game.State.Locations[Town("satrija")].ArrivalCard);
        SetDate(game, year, month, day);
        Assert.Equal(there ? 390 : null, Meets(game, "satrija"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void The_ember_is_carried_to_the_sea_and_warms_who_is_hurt(int path)
    {
        if (Files is null)
        {
            return;
        }
        var game = WithThePot(path);
        var s = game.State;
        Night(game, 0, path == 1 ? 0 : 1);
        Night(game, 0, 1, 0);
        Night(game, 0, 0);
        Assert.Equal((3, 3), (Value(game, "ember"), Value(game, "road")));
        TimePassage.AdvanceDays(s, 3);
        Assert.Null(Due(game));
        Assert.Equal(392, Meets(game, "birutes-hill"));
        Assert.Equal(TheMap, Play(game, Old, 392, 0));
        Assert.Equal((1, 0, 16, "sea"), (Value(game, "fire"), Value(game, "ember"), game.Standing, Entry(game, "ember")));

        // a night beside it, once a month, and not used up by those who are well
        var hurt = s.Party.Slots[1];
        Play(game, Old, 392, 0, 0, 4);
        Assert.Equal(0, Value(game, "warmed"));
        hurt[Attribute.Endurance] = 5;
        Play(game, Old, 392, 0, 0, 4);
        Assert.Equal((hurt.AttributeMaximums[(int)Attribute.Endurance], 1), (hurt[Attribute.Endurance], Value(game, "warmed")));
        hurt[Attribute.Endurance] = 5;
        Play(game, Old, 392, 0, 0, 4);
        Assert.Equal(1, Value(game, "warmed"));
        Assert.True(hurt[Attribute.Endurance] < hurt.AttributeMaximums[(int)Attribute.Endurance]);
    }

    [Fact]
    public void Three_failures_put_it_out_and_flint_warms_nobody()
    {
        if (Files is null)
        {
            return;
        }
        var game = WithThePot();
        Night(game, 99, 1);
        Night(game, 99, 1, 1);
        Assert.Equal(1, Value(game, "ember"));
        TimePassage.AdvanceDays(game.State, 1);
        // kicked over for the third time: out, and struck again
        var context = Context(game, new Choices(0, 0), 0);
        var rolls = 0;
        context.Rolls = (_, _) => rolls++ == 0 ? 99 : 0;
        game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Old, 391)!.Value)!.Run(context);
        Assert.Equal((1, 1), (Value(game, "ember"), Value(game, "flint")));
        TimePassage.AdvanceDays(game.State, 5);
        Assert.Null(Due(game));

        Meets(game, "birutes-hill");
        Play(game, Old, 392, 0);
        Assert.Equal((2, 0, 16, "sea"), (Value(game, "fire"), Value(game, "flint"), game.Standing, Entry(game, "ember")));
        game.State.Party.Slots[1][Attribute.Endurance] = 5;
        Play(game, Old, 392, 0, 0, 4);
        Assert.Equal(0, Value(game, "warmed"));

        // seen with the flint, the story ends there
        var seen = WithThePot();
        TimePassage.AdvanceDays(seen.State, 1);
        Play(seen, Old, 391, 99, 3, 0);
        Assert.Equal((4, "cold"), (Value(seen, "fire"), Entry(seen, "ember")));
        Assert.Null(Due(seen));
    }

    [Fact]
    public void The_pot_can_be_given_to_the_friar_or_sold()
    {
        if (Files is null)
        {
            return;
        }
        var friar = WithThePot();
        Night(friar, 0, 1);
        var virtue = friar.Leader[Skill.Virtue];
        Night(friar, 0, 0);
        Assert.Equal((3, 0, virtue + 2, "lamp"), (Value(friar, "fire"), Value(friar, "ember"), friar.Leader[Skill.Virtue], Entry(friar, "ember")));
        friar.State.CurrentLocation = Town("kaunas");
        Assert.Equal([397], OldLines(friar, Church));

        var sold = WithThePot();
        Night(sold, 0, 1);
        Night(sold, 0, 1, 0);
        var purse = sold.State.Party.Purse.TotalPfennigs;
        Night(sold, 0, 3);
        Assert.Equal((4, 4, 6 * 240L, "sold"), (Value(sold, "fire"), sold.Standing, sold.State.Party.Purse.TotalPfennigs - purse, Entry(sold, "ember")));
        // in 1409 they know with whom it ended
        SetDate(sold, 1409, 6, 1);
        sold.State.CurrentLocation = Town("raseiniai");
        Assert.Equal([393], OldLines(sold, MainStreet));
        Play(sold, Old, 393, 0);
        Assert.Equal(5, Value(sold, "hearths"));
        Assert.Empty(OldLines(sold, MainStreet));
    }

    [Fact]
    public void Refused_the_old_man_loses_his_fire_to_the_riders()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        SetDate(game, 1401, 6, 1);
        Meets(game, "satrija");
        Play(game, Old, 390, 0, 0, 1);
        TimePassage.AdvanceDays(game.State, 9);
        Assert.Null(Due(game));
        Assert.Equal(390, Meets(game, "satrija"));
        TimePassage.AdvanceDays(game.State, 1);
        Assert.Equal(394, Due(game));
        Play(game, Old, 394, 0);
        Assert.Equal(5, Value(game, "fire"));
        Assert.Null(Meets(game, "satrija"));
        Assert.Null(Due(game));
    }

    // fire 0: a party that comes late; 1: it carried the ember; 2: it lied; 3: the friar has it
    [Theory]
    [InlineData(0, 2, 6)]
    [InlineData(1, 2, 6)]
    [InlineData(2, 3, 3)]
    [InlineData(3, 2, 6)]
    public void Every_hearth_is_lit_from_one_fire(int fire, int hearths, int trust)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        game.Told.Write("fire", null, fire, null);
        s.CurrentLocation = Town("raseiniai");
        SetDate(game, 1409, 5, 25);
        Assert.Empty(OldLines(game, MainStreet));
        SetDate(game, 1409, 5, 26);
        Assert.Equal([393], OldLines(game, MainStreet));
        Play(game, Old, 393, 0, 0);
        Assert.Equal((1, fire == 3 ? "lamp" : "hill"), (Value(game, "hearths"), Entry(game, "hearths")));

        void Fetch()
        {
            if (fire == 3)
            {
                Play(game, Old, 397, 0, 0);
            }
            else
            {
                Assert.Equal(392, Meets(game, "birutes-hill"));
                Assert.Equal(TheMap, Play(game, Old, 392, 0, 1));
            }
            Assert.Equal(fire == 2 ? 1 : 0, Value(game, "flint"));
        }

        // drowned in the rain and left; there is another where it came from
        Fetch();
        Night(game, 99, 0, 1);
        Assert.Equal((0, 1), (Value(game, "ember"), Value(game, "hearths")));
        Fetch();
        Night(game, 0, 0);
        s.CurrentLocation = Town("raseiniai");
        s.Date = s.Date with { Hour = 10 };
        Assert.Equal([393], OldLines(game, MainStreet));
        Play(game, Old, 393, 0);
        Assert.Equal((hearths, trust, 0, 0, "lit"), (Value(game, "hearths"), game.Standing, Value(game, "ember"), Value(game, "flint"), Entry(game, "hearths")));
        Assert.Empty(OldLines(game, MainStreet));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Who_lied_can_own_up(bool later)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        game.Told.Write("fire", null, 2, null);
        game.Told.Write("standing", null, 10, null);
        SetDate(game, 1409, 7, 1);
        game.State.CurrentLocation = Town("raseiniai");
        if (later)
        {
            Play(game, Old, 393, 0, 0);
            Play(game, Old, 393, 0, 0);
        }
        else
        {
            Play(game, Old, 393, 0, 1);
        }
        Assert.Equal((4, 6, "owned"), (Value(game, "hearths"), game.Standing, Entry(game, "hearths")));
        Assert.Empty(OldLines(game, MainStreet));
    }

    [Theory]
    [InlineData(1, 0, 0, 0, 1, 0, "water")]
    [InlineData(1, 0, 1, 0, 2, 18, "stove")]
    [InlineData(4, 0, 1, 0, 2, 18, "stove")]
    [InlineData(1, 0, 1, 99, 4, 12, "out")]
    [InlineData(1, 0, 2, 40, 4, 10, "out")]
    [InlineData(1, 3, 3, 40, 3, 12, "lamp")]
    [InlineData(3, 0, 4, 0, 4, 10, "out")]
    public void The_party_chooses_its_side_on_the_last_evening(int fire, int path, int choice, int roll, int dubysa, int standing, string entry)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        game.Told.Write("fire", null, fire, null);
        game.Told.Write("path", null, path, null);
        game.Told.Write("standing", null, 10, null);
        foreach (var member in s.Party.Slots)
        {
            (member[Attribute.Charisma], member[Skill.Religion], member[Skill.Stealth]) = (10, 10, 20);
        }
        SetDate(game, 1413, 10, 19);
        Assert.Null(Due(game));
        SetDate(game, 1413, 10, 20);
        Assert.Equal(394, Due(game));
        Play(game, Old, 394, 0);
        Assert.Equal("news", Entry(game, "dubysa"));
        s.CurrentLocation = Betygala;
        Assert.DoesNotContain(395, OldLines(game, Village));
        SetDate(game, 1413, 11, 5);
        Assert.Contains(395, OldLines(game, Village));
        var virtue = game.Leader[Skill.Virtue];
        Assert.Equal(TheMap, Play(game, Old, 395, roll, 0, choice));
        Assert.Equal(dubysa == 1 ? 1 : 0, game.Leader[Skill.Virtue] - virtue);
        Assert.Equal((dubysa, standing, entry), (Value(game, "dubysa"), game.Standing, Entry(game, "dubysa")));
        Assert.DoesNotContain(395, OldLines(game, Village));

        // the hill by the sea is dark from then on, and the keeper at Kernave teaches nothing to who poured the water
        SetDate(game, 1413, 12, 2);
        Assert.Null(Due(game));
        if (dubysa == 1)
        {
            game.Told.Write("met", null, 1, null);
            game.Told.Write("standing", null, 30, null);
            game.Leader[Skill.Woodwise] = 60;
            s.CurrentLocation = Kernave;
            game.Play(366, 0, Learn, Leave);
            Assert.Equal((false, 0), (game.Knows, Value(game, "asked")));
        }
        // the stove warms like the fire did, if it is that fire
        s.CurrentLocation = Betygala;
        Assert.Equal(dubysa == 2, OldLines(game, Village).Contains(396));
        if (dubysa == 2)
        {
            s.Party.Slots[1][Attribute.Endurance] = 5;
            Play(game, Old, 396, 0, 0);
            Assert.Equal(fire == 1 ? 1 : 0, Value(game, "warmed"));
        }

        // 1417: a child asks, once
        SetDate(game, 1417, 10, 1);
        Assert.Contains(396, OldLines(game, Village));
        var fame = s.Party.Fame;
        Play(game, Old, 396, 0, 0);
        Assert.Equal((9, 3), (Value(game, "hearths"), s.Party.Fame - fame));
        Play(game, Old, 396, 0, dubysa == 2 ? [1] : []);
    }

    [Fact]
    public void The_king_comes_and_goes_without_the_party_too()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        SetDate(game, 1409, 7, 1);
        Assert.Null(Due(game));
        Play(game, Old, 393, 0, 0);
        SetDate(game, 1413, 11, 1);
        Assert.Equal(394, Due(game));
        Play(game, Old, 394, 0);
        // the hearths were not waiting any longer
        Assert.Equal((5, "late"), (Value(game, "hearths"), Entry(game, "hearths")));
        // nobody of the party had to do with the fire before: somebody else carried it
        Assert.Equal(1, Value(game, "fire"));
        SetDate(game, 1413, 12, 1);
        Assert.Equal(394, Due(game));
        Play(game, Old, 394, 0);
        Assert.Equal((4, "out"), (Value(game, "dubysa"), Entry(game, "dubysa")));
        Assert.Null(Due(game));

        // a party that was abroad all that time: the fire by the sea was not put out
        var away = new Journey();
        away.Told.Write("fire", null, 1, null);
        SetDate(away, 1417, 11, 1);
        Assert.Null(Due(away));
        Assert.Equal(392, Meets(away, "birutes-hill"));
        Assert.Equal(away.Mods.Cards.NumberOf(Old, 396)!.Value, Play(away, Old, 392, 0, 2));
        Play(away, Old, 396, 0, 1);
        Assert.Equal(9, Value(away, "hearths"));
    }
}
