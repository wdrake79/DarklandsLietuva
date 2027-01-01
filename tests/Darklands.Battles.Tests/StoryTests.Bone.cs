using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.Battles;
using Darklands.Core.Characters;
using Darklands.Core.Rules;
using Darklands.Simulation;
using Darklands.Simulation.Mods;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <content>The Bone Comes Home: the shore of St. Adalbert after the Amber Road (stories/amber-road, cards 377 to 385).</content>
public sealed partial class StoryTests
{
    private const int TheShrine = 251;

    private static int Shore(Journey game, string state) => ModStates.Of(game.State, Road).Read(state, null, ModStates.HourNumber(game.State.Date));

    private static void OnShore(Journey game, params (string State, int Value)[] values)
    {
        foreach (var (state, value) in values)
        {
            ModStates.Of(game.State, Road).Write(state, null, value, null);
        }
    }

    private static (string? Entry, QuestStatus? Status) Told(Journey game, string quest) =>
        ModStates.Of(game.State, Road).Quests.GetValueOrDefault(quest) is { } told ? (told.Entry, told.Status) : (null, null);

    // the card that opens when the party comes to the shrine; 0 is the game's own
    private static int AtTheShore(Journey game, int hour, int year = 1405, int month = 6, int day = 1)
    {
        Be(game, "st-adalbert", month, day, hour, year);
        var arrivals = new ModArrivals(game.Mods.Arrivals.Where(a => a.Mod == Road).ToList(), new CardContext(game.State, game.World, new Choices()));
        return arrivals.At(Town("st-adalbert")) is { } card ? Enumerable.Range(366, 20).First(n => game.Mods.Cards.NumberOf(Road, n) == card) : 0;
    }

    // the light is known, and the relic of the Amber Road is on its way or has found its end
    private static Journey Summoned(bool bone, int where = 0)
    {
        var game = new Journey();
        Be(game, "koenigsberg", 6, 1, 12, 1405);
        ModStates.Of(game.State, Road).Quests["relic"] = new ModQuest { StartHour = ModStates.HourNumber(game.State.Date) };
        if (bone)
        {
            game.Give(Bone);
        }
        OnShore(game, ("bone", where));
        Assert.Single(Lines(game, Road, 0x1F));
        Play(game, Road, 377, 0);
        Assert.Empty(Lines(game, Road, 0x1F));
        Assert.Equal(("light", QuestStatus.Active), Told(game, "bone"));
        return game;
    }

    [Fact]
    public void The_shore_changes_with_the_light_and_with_its_end()
    {
        if (Files is null)
        {
            return;
        }
        // nobody spoke of it: by day the shrine is as ever, at night the light is there; from 1422 a real chapel stands on the shore
        Assert.Equal((0, 379), (AtTheShore(new Journey(), 12), AtTheShore(new Journey(), 23)));
        Assert.Equal(0, AtTheShore(new Journey(), 23, 1422));
        // with the bone unburied the Amber Road's own end comes first
        var game = new Journey();
        ModStates.Of(game.State, Road).Quests["relic"] = new ModQuest { StartHour = ModStates.HourNumber(game.State.Date) };
        game.Give(Bone);
        Assert.Equal(374, AtTheShore(game, 12));
        Assert.Equal(TheMap, Play(game, Road, 374, 0, 0));
        Assert.Equal(1, Shore(game, "bone"));
        // it is quiet for twenty days; then the news comes by itself, in any town of the map
        Assert.Equal((0, 0), (AtTheShore(game, 12), AtTheShore(game, 23)));
        Be(game, "elbing", 6, 5, 12, 1405);
        Assert.Null(News(game));
        Be(game, "elbing", 6, 25, 12, 1405);
        Assert.Equal(game.Mods.Cards.NumberOf(Road, 377), News(game));
        Play(game, Road, 377, 0);
        Assert.Equal((378, 379), (AtTheShore(game, 12, day: 26), AtTheShore(game, 23, day: 26)));
        // a month after its end the shore shows once what became of it
        Assert.Equal(TheMap, Play(game, Road, 379, 0, 0, 1));
        Assert.Equal((0, 0), (AtTheShore(game, 12, day: 28), AtTheShore(game, 23, day: 28)));
        Assert.Equal(384, AtTheShore(game, 12, month: 8, day: 28));
        Assert.Equal(TheShrine, Play(game, Road, 384, 0));
        Assert.Equal(0, AtTheShore(game, 12, month: 8, day: 28));

        static int? News(Journey game) =>
            new ModEvents(game.Mods.Events.Where(e => e.Mod == Road).ToList(), new CardContext(game.State, game.World, new Choices())).AtMenu(0x06);
    }

    [Fact]
    public void Every_choice_on_the_shore_leads_on_and_every_text_is_reached()
    {
        if (Files is null)
        {
            return;
        }
        void All(int card, int[] leads, params Action<Journey>[] ways)
        {
            HashSet<int> seen = [];
            foreach (var way in ways)
            {
                seen.UnionWith(Every(card, g =>
                {
                    Be(g, "st-adalbert", 6, 1, 12, 1405);
                    way(g);
                }, (g, next) => Assert.Contains(next, leads), fights: card == 383, story: Road));
            }
            Assert.True(Texts(card, Road) == seen.Count, $"card {card}: {seen.Count} of {Texts(card, Road)}");
        }

        Action<Journey> With(params (string, int)[] values) => g => OnShore(g, values);
        void Carrying(Journey g) => g.Give(Bone);
        void Known(Journey g)
        {
            g.Give(Token);
            Saints.Learn(g.State, g.State.Party.LeaderIndex, g.Code("saint", "amber-road:adalbert"));
        }

        All(377, [0], _ => { }, With(("bone", 1)));
        All(378, [12, 379, 381, 382, 383], _ => { }, Carrying, With(("bone", 1)), With(("bone", 2)), With(("fair", 1), ("priest", 1), ("master", 1), ("light", 1)));
        All(379, [12, 380], _ => { }, Carrying);
        All(380, [12], _ => { }, Known);
        All(381, [12], _ => { }, Carrying);
        All(382, [12], _ => { }, Carrying);
        All(383, [12], With(("bone", 1)), With(("bone", 2)), Carrying, g =>
        {
            Known(g);
            OnShore(g, ("bone", 1));
        }, g =>
        {
            // quick feet get away with any roll, so that the riders can see the party first
            OnShore(g, ("bone", 1));
            foreach (var member in g.State.Party.Slots.Take(4))
            {
                member.AttributeMaximums[(int)Attribute.Agility] = 99;
                member[Attribute.Agility] = 99;
            }
        });
        All(385, [0], [.. Enumerable.Range(1, 4).Select(heard => With(("heard", heard)))]);
        All(384, [12, TheShrine], [.. Enumerable.Range(1, 5).Select(end => With(("end", end)))]);
    }

    [Fact]
    public void The_old_woman_asks_the_bishop_in()
    {
        if (Files is null)
        {
            return;
        }
        var game = Summoned(bone: false);
        var (s, leader) = (game.State, game.Leader);
        // the priest is heard; without the bone, and before the night, there is no place to show him and nothing to hide
        Assert.Equal(12, Play(game, Road, 378, 0, 0, 1, 2, 9));
        var saint = game.Code("saint", "amber-road:adalbert");
        Assert.False(Saints.Knows(s, 1, saint));
        // refused once, and asked again another night
        Assert.Equal(game.Mods.Cards.NumberOf(Road, 380), Play(game, Road, 379, 0, 0, 0));
        Assert.Equal(TheMap, Play(game, Road, 380, 99, 2));
        Assert.Equal(QuestStatus.Active, Told(game, "bone").Status);
        s.Date = s.Date with { Hour = 22 };
        game.Give(Token);
        var (virtue, fame) = (leader[Skill.Virtue], s.Party.Fame);
        Play(game, Road, 379, 0, 0, 0);
        Assert.Equal(TheMap, Play(game, Road, 380, 0, 0));
        Assert.Equal(("asked", QuestStatus.Done), Told(game, "bone"));
        Assert.Equal((virtue + 2, true, 1), (leader[Skill.Virtue], s.Party.Fame > fame, game.Carried(Token)));
        Assert.True(Saints.Knows(s, 1, saint));
        Assert.Equal(6, s.Date.Hour);
    }

    [Fact]
    public void The_bone_can_be_given_sold_or_hidden_and_the_Amber_Road_ends_with_it()
    {
        if (Files is null)
        {
            return;
        }
        // to the priest
        var game = Summoned(bone: true);
        Assert.Equal(game.Mods.Cards.NumberOf(Road, 381), Play(game, Road, 378, 0, 0, 3));
        Assert.Equal(TheMap, Play(game, Road, 381, 0));
        Assert.Equal((0, "chapel", "chapel"), (game.Carried(Bone), Told(game, "relic").Entry, Told(game, "bone").Entry));

        // to the Amber Master: ten florins, better liked in Königsberg, less virtue
        game = Summoned(bone: true);
        var (florins, virtue, known) = (game.State.Party.Purse.TotalPfennigs, game.Leader[Skill.Virtue], Known(game, "koenigsberg"));
        Play(game, Road, 378, 0, 1, 5);
        Assert.Equal(TheMap, Play(game, Road, 382, 0));
        Assert.Equal((0, "silver", "closed"), (game.Carried(Bone), Told(game, "relic").Entry, Told(game, "bone").Entry));
        Assert.Equal((florins + 2400, virtue - 1), (game.State.Party.Purse.TotalPfennigs, game.Leader[Skill.Virtue]));
        Hear(game);
        Assert.True(Known(game, "koenigsberg") > known);

        // hidden by night, unseen: nobody in Königsberg hears of it, and the old woman gives the token
        game = Summoned(bone: true);
        known = Known(game, "koenigsberg");
        Play(game, Road, 378, 0, 2, 7);
        Assert.Equal(TheMap, Play(game, Road, 383, 0, 0));
        Assert.Equal((0, 1, "hidden", "hidden"), (game.Carried(Bone), game.Carried(Token), Told(game, "relic").Entry, Told(game, "bone").Entry));
        Assert.Equal((0, known), (Shore(game, "heard"), Known(game, "koenigsberg")));

        // the bone the party sold is cut out of the Order's tent; seen, it draws the riders off
        game = Summoned(bone: false, where: 2);
        foreach (var member in game.State.Party.Slots.Take(4))
        {
            member.AttributeMaximums[(int)Attribute.Agility] = 50;
            member[Attribute.Agility] = 50;
            member[Skill.Stealth] = 1;
        }
        known = Known(game, "koenigsberg");
        Play(game, Road, 378, 0, 2, 7);
        Assert.Equal(TheMap, Play(game, Road, 383, 60, 0, 1));
        Assert.Equal(3, Shore(game, "heard"));
        Assert.Equal("hidden", Told(game, "bone").Entry);
        Hear(game);
        Assert.True(Known(game, "koenigsberg") < known);

        // the news takes three days to reach the city
        static void Hear(Journey game)
        {
            Be(game, "koenigsberg", 6, 6, 12, 1405);
            var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == Road).ToList(), new CardContext(game.State, game.World, new Choices()));
            Assert.Equal(game.Mods.Cards.NumberOf(Road, 385), events.AtMenu(0x06));
            Assert.Equal(0, Play(game, Road, 385, 0));
        }
    }

    [Fact]
    public void The_words_said_for_her_and_the_riders_who_win()
    {
        if (Files is null)
        {
            return;
        }
        // buried under the light itself: the Amber Road ends, and the party asks him in
        var game = Summoned(bone: true);
        game.State.Date = game.State.Date with { Hour = 22 };
        Assert.Equal(TheMap, Play(game, Road, 379, 0, 1, 1));
        Assert.Equal((0, "shore", "said"), (game.Carried(Bone), Told(game, "relic").Entry, Told(game, "bone").Entry));

        // beaten on the shore: the bone goes to Lochstedt, and both quests are over
        game = Summoned(bone: true);
        var screen = new Choices(2);
        Assert.Equal(TheMap, game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Road, 383)!.Value)!.Run(Context(game, screen, 0, () => (int)BattleResult.Lost)));
        Assert.Equal((0, 2), (game.Carried(Bone), Shore(game, "end")));
        Assert.Equal((("seized", QuestStatus.Failed), ("caught", QuestStatus.Failed)), (Told(game, "relic"), Told(game, "bone")));
    }
}
