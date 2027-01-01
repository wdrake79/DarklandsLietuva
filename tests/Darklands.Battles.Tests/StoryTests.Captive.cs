using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.Battles;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Rules;
using Darklands.Simulation;
using Darklands.Simulation.Mods;

namespace Darklands.Battles.Tests;

/// <content>The Lot of the Captive, 1402 to 1404 or the summer of 1409 (stories/captive, cards 366 to 378).</content>
public sealed partial class StoryTests
{
    private const string Lot = "captive", Ring = "captive:ring";

    private static int Lots(Journey game, string state) => ModStates.Of(game.State, Lot).Read(state, null, ModStates.HourNumber(game.State.Date));

    private static void Cast(Journey game, params (string State, int Value)[] values)
    {
        foreach (var (state, value) in values)
        {
            ModStates.Of(game.State, Lot).Write(state, null, value, null);
        }
    }

    private static (string? Entry, QuestStatus? Status) Captive(Journey game) =>
        ModStates.Of(game.State, Lot).Quests.GetValueOrDefault("lot") is { } quest ? (quest.Entry, quest.Status) : (null, null);

    // the party has come to the grove with a load of birch, at ten in the morning
    private static Journey InTheGrove(int year = 1402)
    {
        var game = new Journey();
        Be(game, "varniai", 7, 1, 10, year);
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 368), Play(game, Lot, 367, 0, 0));
        Assert.Equal(("grove", QuestStatus.Active), Captive(game));
        game.State.Party.Purse = Money.From(50, 0, 0);
        return game;
    }

    private static int? LotEvent(Journey game, bool road = true)
    {
        var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == Lot).ToList(), new CardContext(game.State, game.World, new Choices()));
        return (road ? events.OnTheRoad() : events.AtMenu(0x06)) is { } card ? Enumerable.Range(366, 20).First(n => game.Mods.Cards.NumberOf(Lot, n) == card) : null;
    }

    [Theory]
    [InlineData(1401, 12, 20, false)]
    [InlineData(1402, 1, 5, true)]
    [InlineData(1404, 5, 21, true)]
    [InlineData(1404, 5, 22, false)]
    [InlineData(1409, 5, 20, false)]
    [InlineData(1409, 6, 1, true)]
    [InlineData(1409, 9, 30, true)]
    [InlineData(1409, 10, 1, false)]
    [InlineData(1410, 7, 1, false)]
    public void The_inn_of_Varniai_is_empty_while_there_is_war(int year, int month, int day, bool told)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        Be(game, "varniai", month, day, 12, year);
        Assert.Equal(told ? 1 : 0, Lines(game, Lot, 0x1D).Count);
        Be(game, "raseiniai", month, day, 12, year);
        Assert.Empty(Lines(game, Lot, 0x1D));
    }

    [Fact]
    public void Every_choice_in_the_grove_leads_on_and_every_text_is_reached()
    {
        if (Files is null)
        {
            return;
        }
        void All(int card, int hour, int[] leads, params Action<Journey>[] ways)
        {
            HashSet<int> seen = [];
            foreach (var way in ways)
            {
                seen.UnionWith(Every(card, g =>
                {
                    Be(g, "varniai", 7, 1, hour, 1402);
                    way(g);
                }, (g, next) => Assert.Contains(next, leads), fights: card is 370 or 372, story: Lot));
            }
            if (card == 370)
            {
                // the second throw of the dice falls on the son: high, then low
                var game = InTheGrove();
                var context = Context(game, new Explorer([0], seen), 0);
                var rolls = new Queue<int>([99, 0]);
                context.Rolls = (_, _) => rolls.TryDequeue(out var roll) ? roll : 0;
                Assert.Equal(game.Mods.Cards.NumberOf(Lot, 371), game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Lot, 370)!.Value)!.Run(context));
                Assert.Equal(1, Lots(game, "son"));
            }
            Assert.True(Texts(card, Lot) == seen.Count, $"card {card}: {seen.Count} of {Texts(card, Lot)}: {string.Join(" ", seen.Order())}");
        }

        void Rich(Journey g) => g.State.Party.Purse = Money.From(50, 0, 0);
        void Good(Journey g)
        {
            Rich(g);
            foreach (var member in g.State.Party.Slots.Take(4))
            {
                member[Skill.Virtue] = 90;
            }
        }
        Action<Journey> With(params (string, int)[] values) => g =>
        {
            Rich(g);
            Cast(g, values);
        };

        All(366, 18, [0], _ => { });
        All(367, 12, [12, 368], _ => { }, With(("old", 1)));
        All(368, 12, [12, 369, 370, 371, 372, 373, 374], Rich, With(("knight", 1)), With(("old", 1), ("caster", 1), ("knight", 1), ("son", 1)));
        All(369, 12, [368, 375], _ => { }, g => Saints.Learn(g.State, g.State.Party.LeaderIndex, g.Code("saint", Rite)));
        All(370, 12, [12, 368, 369, 371, 372, 374, 375], Rich, Good);
        All(371, 12, [375], _ => { });
        All(372, 23, [12, 375], _ => { });
        All(372, 23, [12, 375], _ => { });
        All(373, 12, [375], Rich);
        All(374, 20, [0, 12], _ => { }, With(("watching", 1)));
        All(375, 12, [12], _ => { });
        All(376, 12, [0], _ => { });
        All(377, 18, [0], [.. Enumerable.Range(1, 3).Select(oath => With(("oath", oath)))]);
        All(378, 12, [0], _ => { });
    }

    [Fact]
    public void The_gods_are_given_a_knight_with_nobody_in_him()
    {
        if (Files is null)
        {
            return;
        }
        var game = InTheGrove();
        var (s, leader) = (game.State, game.Leader);
        // without the old man's story there is no such thought: he is heard first
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 369), Play(game, Lot, 368, 0, 0, 4));
        var (fame, virtue, favor) = (s.Party.Fame, leader[Skill.Virtue], leader[Darklands.Core.Characters.Attribute.DivineFavor]);
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 375), Play(game, Lot, 369, 0, 1));
        Assert.Equal((10, virtue + 2, favor), (s.Party.Fame - fame, leader[Skill.Virtue], leader[Darklands.Core.Characters.Attribute.DivineFavor]));
        Assert.Equal(TheMap, Play(game, Lot, 375, 0, 0));
        Assert.Equal((1, 1, 1, ("armour", QuestStatus.Done)), (Lots(game, "fate"), Lots(game, "oath"), game.Carried(Ring), Captive(game)));
        // the fire is called off
        Be(game, "varniai", 8, 1, 12, 1402);
        Assert.Null(LotEvent(game));

        // at the wagons he knows the ring, and the evening goes on without a fight
        Be(game, "varniai", 7, 15, 12, 1410);
        ModStates.Of(s, Grunwald).Write("straw", null, 1, null);
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 377), Play(game, Grunwald, 372, 0, 3));
        Assert.Equal(0, Play(game, Lot, 377, 0));
        Assert.Equal(0, game.Carried(Ring));
        Assert.Equal(game.Mods.Cards.NumberOf(Grunwald, 373), Play(game, Grunwald, 372, 0));
        // without the ring nobody knows anybody
        var stranger = new Journey();
        Be(stranger, "varniai", 7, 15, 12, 1410);
        ModStates.Of(stranger.State, Grunwald).Write("straw", null, 1, null);
        Assert.Throws<Xunit.Sdk.EqualException>(() => Play(stranger, Grunwald, 372, 0, 3));
    }

    [Fact]
    public void Who_watches_pays_for_it_and_who_leaves_sees_the_smoke()
    {
        if (Files is null)
        {
            return;
        }
        var game = InTheGrove(1409);
        var favor = game.Leader[Darklands.Core.Characters.Attribute.DivineFavor] = 60;
        var virtue = game.Leader[Skill.Virtue] = 30;
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 374), Play(game, Lot, 368, 0, 9));
        Assert.Equal(TheMap, Play(game, Lot, 374, 0));
        Assert.Equal((virtue - 2, favor - 25, "watched"), (game.Leader[Skill.Virtue], game.Leader[Darklands.Core.Characters.Attribute.DivineFavor], Captive(game).Entry));

        game = InTheGrove();
        Assert.Equal(TheMap, Play(game, Lot, 368, 0, 10));
        Be(game, "varniai", 7, 2, 12, 1402);
        Assert.Null(LotEvent(game));
        Be(game, "varniai", 7, 3, 12, 1402);
        Assert.Equal(374, LotEvent(game));
        Assert.Equal(0, Play(game, Lot, 374, 0));
        Assert.Equal(("smoke", QuestStatus.Failed), Captive(game));
        Assert.Equal((virtue, 0), (30, game.Carried(Ring)));
    }

    [Fact]
    public void Freed_by_night_he_pays_and_the_raid_knows_the_path()
    {
        if (Files is null)
        {
            return;
        }
        var game = InTheGrove();
        var s = game.State;
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 372), Play(game, Lot, 368, 0, 8));
        Assert.Equal(23, s.Date.Hour);
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 375), Play(game, Lot, 372, 0, 0));
        Play(game, Lot, 375, 0, 2);
        Assert.Equal((4, 3), (Lots(game, "fate"), Lots(game, "oath")));
        Be(game, "koenigsberg", 7, 25, 12, 1402);
        Assert.Equal(376, LotEvent(game, road: false));
        var purse = s.Party.Purse.TotalPfennigs;
        Assert.Equal(0, Play(game, Lot, 376, 0));
        Assert.Equal(purse + 2400, s.Party.Purse.TotalPfennigs);
        Be(game, "varniai", 9, 10, 12, 1402);
        Assert.Equal(378, LotEvent(game));
        // but not after the peace
        Be(game, "varniai", 9, 10, 12, 1404);
        Assert.Null(LotEvent(game));
    }

    [Fact]
    public void Bought_or_named_the_captive_goes_free_and_the_guide_may_too()
    {
        if (Files is null)
        {
            return;
        }
        var game = InTheGrove();
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 373), Play(game, Lot, 368, 0, 7));
        Play(game, Lot, 373, 0);
        Assert.Equal((30L * 240, "bought"), (game.State.Party.Purse.TotalPfennigs, Captive(game).Entry));

        // the knight tells of a torn ear, and sharp eyes find it
        game = InTheGrove();
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 371), Play(game, Lot, 368, 0, 1, 3, 6));
        Assert.Equal(game.Mods.Cards.NumberOf(Lot, 375), Play(game, Lot, 371, 0, 0));
        Assert.Equal((3, "both"), (Lots(game, "fate"), Captive(game).Entry));

        // nobody speaks for him, and he burns
        game = InTheGrove();
        Cast(game, ("son", 1));
        game.Leader[Skill.Virtue] = 30;
        Play(game, Lot, 371, 0, 2);
        Assert.Equal((2, "guide", 28), (Lots(game, "fate"), Captive(game).Entry, game.Leader[Skill.Virtue]));
    }
}
