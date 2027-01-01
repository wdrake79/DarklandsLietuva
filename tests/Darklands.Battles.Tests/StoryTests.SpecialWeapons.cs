using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Rules;
using Darklands.Core.Worlds;
using Darklands.Simulation.Mods;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <content>The two special weapons of the eastern map (stories/welded-blade and stories/seventh-spear).</content>
public sealed partial class StoryTests
{
    private const string Weld = "welded-blade", Seventh = "seventh-spear", Blade = "welded-blade:blade", Spear = "seventh-spear:spear";

    private static ModState Mem(Journey game, string story) => ModStates.Of(game.State, story);

    private static int Val(Journey game, string story, string name) => Mem(game, story).Read(name, null, ModStates.HourNumber(game.State.Date));

    private static string? At(Journey game, string story, string quest) => Mem(game, story).Quests.GetValueOrDefault(quest)?.Entry;

    private static int Held(Journey game, string item) => game.State.Party.Slots.Select((_, i) => i).Sum(i => Inventory.Count(game.State, i, game.Code("item", item)));

    // the card of a story that comes by itself now, or none
    private static int? DueOf(Journey game, string story)
    {
        var card = new ModEvents(game.Mods.Events.Where(e => e.Mod == story).ToList(), new CardContext(game.State, game.World, new Choices())).OnTheRoad();
        return card is null ? null : Enumerable.Range(366, 40).First(n => game.Mods.Cards.NumberOf(story, n) == card);
    }

    private static int? ForgeAt(Journey game, int column, int row) =>
        new ModMapEvents(game.Mods.MapEvents.Where(e => e.Mod == Weld).ToList(), new CardContext(game.State, game.World, new Choices())).At(column, row)?.Card is null ? null : 367;

    // at the cutler's, with the errand taken
    private static Journey Asked()
    {
        var game = new Journey();
        game.State.CurrentLocation = Vilnius;
        SetDate(game, 1405, 6, 1);
        game.State.Party.Purse = Money.From(20, 0, 0);
        Assert.NotEmpty(Lines(game, Weld, ArmsMakers));
        Play(game, Weld, 366, 0, 1, 0, 0);
        Assert.Equal("asked", At(game, Weld, "blade"));
        return game;
    }

    // he stands there by day, and offers these lines and no others; the hidden ones count too
    private static void AtTheCutlers(Journey game, params int[] shown)
    {
        Assert.Single(Lines(game, Weld, ArmsMakers));
        Assert.Empty(Lines(game, Arms, ArmsMakers));
        var screen = new Choices(game.State.Date.Year >= 1410 ? 4 : 3);
        game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Weld, 366)!.Value)!.Run(Context(game, screen, 0));
        Assert.Equal(shown.Order(), Enumerable.Range(0, screen.Offered.Count).Where(i => screen.Offered[i] == OptionState.Enabled));
    }

    // one cutler in Vilnius: the knife is to be had before, during and after the errand
    [Theory]
    [InlineData(1409, "long-knife", 0, 8)]
    [InlineData(1410, "long-knife", 0, 8)]
    [InlineData(1410, "thrusting-sword", 1, 30)]
    public void The_cutler_of_Vilnius_always_sells_his_knives(int year, string item, int line, int groschen)
    {
        if (Files is null)
        {
            return;
        }
        var late = year >= 1410 ? 1 : 0;
        var game = new Journey();
        var s = game.State;
        s.CurrentLocation = Vilnius;
        SetDate(game, year, 6, 1, hour: 23);
        Assert.Empty(Lines(game, Weld, ArmsMakers));
        SetDate(game, year, 6, 1);
        s.Party.Purse = Money.From(20, 0, 0);
        var code = game.Code("item", $"{Arms}:{item}");
        void Buy(int held, params int[] shown)
        {
            AtTheCutlers(game, shown);
            var before = s.Party.Purse.TotalPfennigs;
            Play(game, Weld, 366, 0, line, 3 + late);
            Assert.Equal((before - (groschen * 12), held), (s.Party.Purse.TotalPfennigs, Inventory.Count(s, s.Party.LeaderIndex, code)));
        }

        int[] always = late == 1 ? [0, 1, 4] : [0, 3];
        Buy(1, [.. always, 1 + late]);
        Play(game, Weld, 366, 0, 1 + late, 0, 0);
        Assert.Equal("asked", At(game, Weld, "blade"));
        Buy(2, [.. always, 2 + late]);
        // asked again, he says which way
        Play(game, Weld, 366, 0, 2 + late);
        Play(game, Weld, 367, 0, 2);
        Assert.Equal("cold", At(game, Weld, "blade"));
        s.CurrentLocation = Vilnius;
        SetDate(game, year, 7, 1);
        Buy(3, always);
    }

    [Fact]
    public void The_forge_is_heard_in_the_marsh_at_night_by_those_who_were_told()
    {
        if (Files is null)
        {
            return;
        }
        var stranger = new Journey();
        SetDate(stranger, 1405, 6, 1, hour: 23);
        Assert.Null(ForgeAt(stranger, 143, 333));

        var game = Asked();
        Assert.Null(ForgeAt(game, 143, 333));
        SetDate(game, 1405, 6, 1, hour: 23);
        // not from the road itself
        Assert.Null(ForgeAt(game, 149, 333));
        Assert.Equal(367, ForgeAt(game, 144, 333));
        Assert.Equal(TheMap, Play(game, Weld, 367, 0, 3));
        Assert.Null(ForgeAt(game, 144, 333));
        ForgeAt(game, 149, 333);
        // on another night it is there again, on the game's own map never
        SetDate(game, 1405, 6, 3, hour: 23);
        game.State.Worlds.Current = WorldTravel.Home;
        Assert.Null(ForgeAt(game, 144, 333));
        game.State.Worlds.Current = Lithuania.Id;
        Assert.Equal(367, ForgeAt(game, 144, 333));

        // the square is land that can be walked on, in the marsh
        var rows = File.ReadAllLines(Path.Combine(Root, "worlds", "lithuania", "map.txt"));
        Assert.Equal('%', rows[333][143]);
    }

    [Fact]
    public void A_months_work_buys_the_secret_and_the_smith_calls_for_the_blade()
    {
        if (Files is null)
        {
            return;
        }
        var game = Asked();
        var s = game.State;
        game.Leader[Skill.Virtue] = 20;
        var day = ModStates.DayNumber(s.Date);
        Assert.Equal(TheMap, Play(game, Weld, 367, 0, 0, 0));
        Assert.Equal((30, 18, 1, 1, "secret"), (ModStates.DayNumber(s.Date) - day, game.Leader[Skill.Virtue], Val(game, Weld, "secret"), Val(game, Weld, "served"), At(game, Weld, "blade")));

        // a cracked blade costs the money; the next one holds
        s.CurrentLocation = Vilnius;
        s.Party.Purse = Money.From(20, 0, 0);
        Play(game, Weld, 366, 99, 2, 0);
        Assert.Equal((17 * 240L, 0), (s.Party.Purse.TotalPfennigs, Held(game, Blade)));
        var standing = s.Locations[Vilnius].Reputation;
        var fame = s.Party.Fame;
        Play(game, Weld, 366, 0, 2, 0, 0, 0);
        Assert.Equal((14 * 240L, 1, "taught"), (s.Party.Purse.TotalPfennigs, Held(game, Blade), At(game, Weld, "blade")));
        Assert.Equal(10, s.Party.Fame - fame);
        Assert.InRange(s.Locations[Vilnius].Reputation - standing, 5, 12);
        SetDate(game, s.Date.Year, s.Date.Month + 1, s.Date.Day);
        AtTheCutlers(game, 0, 3);
        Assert.Equal(60, Inventory.BestQuality(s, s.Party.LeaderIndex, game.Code("item", Blade)));

        Assert.Null(DueOf(game, Weld));
        TimePassage.AdvanceDays(s, 121);
        Assert.Equal(368, DueOf(game, Weld));
        Assert.Equal(TheMap, Play(game, Weld, 368, 0, 0));
        Assert.Equal(0, Held(game, Blade));
        Assert.Null(DueOf(game, Weld));
    }

    // the character sheet draws a weapon by its type: a sword's, and not the dagger's; it fights with its own numbers
    [Theory]
    [InlineData(Blade, 4, 12, 4, 50)]
    [InlineData("eastern-arms:thrusting-sword", 3, 11, 4, 60)]
    [InlineData("eastern-arms:sabre", 4, 11, 2, 45)]
    public void A_sword_of_ours_looks_like_a_sword_and_keeps_its_numbers(string item, int like, int damage, int penetration, int blowTime)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var ours = game.State.Item(game.Code("item", item));
        Assert.Equal(game.State.Item(like).Type, ours.Type);
        var own = ours.NewItem!.Weapon!.Value;
        Assert.Equal((damage, penetration, blowTime), (own.Damage, own.Penetration, own.Speed));
    }

    // how the call ends: the choices, every roll, the battle's result, whether the party still has the blade
    [Theory]
    [InlineData(new[] { 0 }, 0, Won, 0)]
    [InlineData(new[] { 1 }, 0, Won, 1)]
    [InlineData(new[] { 1, 0 }, 99, Won, 0)]
    [InlineData(new[] { 1, 1 }, 99, Won, 1)]
    [InlineData(new[] { 2 }, 0, Won, 1)]
    [InlineData(new[] { 2 }, 0, Fled, 1)]
    [InlineData(new[] { 2 }, 0, 3, 0)]
    [InlineData(new[] { 2 }, 0, 4, 0)]
    public void The_smith_may_be_answered(int[] choices, int roll, int battle, int left)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        game.Give(Blade);
        var screen = new Choices(choices);
        Assert.Equal(TheMap, game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Weld, 368)!.Value)!.Run(Context(game, screen, roll, () => battle)));
        Assert.Equal((choices.Length, left), (screen.Taken, Held(game, Blade)));
    }

    [Fact]
    public void The_secret_can_be_stolen_kept_or_lost()
    {
        if (Files is null)
        {
            return;
        }
        // seen from the reeds: nobody calls afterwards
        var game = Asked();
        var s = game.State;
        Assert.Equal(TheMap, Play(game, Weld, 367, 0, 1));
        Assert.Equal((1, 0), (Val(game, Weld, "secret"), Val(game, Weld, "served")));
        s.CurrentLocation = Vilnius;
        s.Party.Purse = Money.From(20, 0, 0);
        // left on its nails first, and fetched later
        Play(game, Weld, 366, 0, 2, 0, 1);
        Assert.Equal((1, 0), (Val(game, Weld, "blade"), Held(game, Blade)));
        Play(game, Weld, 366, 0, 2, 0, 1);
        Assert.Equal((19 * 240L, 1, "kept"), (s.Party.Purse.TotalPfennigs, Held(game, Blade), At(game, Weld, "blade")));
        TimePassage.AdvanceDays(s, 200);
        Assert.Null(DueOf(game, Weld));

        // caught in the reeds, there is no second try
        var caught = Asked();
        Play(caught, Weld, 367, 99, 1, 1);
        Assert.Equal((0, 1), (Val(caught, Weld, "secret"), Val(caught, Weld, "caught")));
        var screen = new Choices(2);
        caught.Mods.Cards.Find(caught.Mods.Cards.NumberOf(Weld, 367)!.Value)!.Run(Context(caught, screen, 0));
        Assert.Equal("cold", At(caught, Weld, "blade"));
        caught.State.CurrentLocation = Vilnius;
        SetDate(caught, 1405, 7, 20);
        AtTheCutlers(caught, 0, 3);
        SetDate(caught, 1405, 7, 20, hour: 23);
        Assert.Null(ForgeAt(caught, 143, 333));
    }

    [Fact]
    public void Nobody_says_who_the_smith_is()
    {
        var text = string.Join("\n", File.ReadAllLines(Path.Combine(Root, "stories", Weld, "mod.json")).Where(l => !l.TrimStart().StartsWith("//", StringComparison.Ordinal)));
        Assert.DoesNotContain("devil", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("velnias", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("fiend", text, StringComparison.OrdinalIgnoreCase);
    }

    // at the shrine by day; the old man has shown the spear
    private static Journey AtTheShrine(params int[] house)
    {
        var game = new Journey();
        SetDate(game, 1405, 6, 1);
        game.State.CurrentLocation = Town("st-adalbert");
        Assert.Equal(game.Mods.Cards.NumberOf(Seventh, 366), Arrival(game, game.State.CurrentLocation));
        foreach (var member in game.State.Party.Slots)
        {
            (member[Skill.Virtue], member[Attribute.DivineFavor]) = (20, 10);
            member.AttributeMaximums[(int)Attribute.DivineFavor] = 60;
        }
        Assert.Equal(TheMap, Play(game, Seventh, 366, 0, [0, .. house]));
        return game;
    }

    [Fact]
    public void The_shore_keeps_its_own_scene_for_the_bone()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var shrine = Town("st-adalbert");
        game.State.CurrentLocation = shrine;
        SetDate(game, 1405, 6, 1, hour: 23);
        // at night it is the light in the sea that is seen (The Bone Comes Home)
        Assert.Equal(game.Mods.Cards.NumberOf(Road, 379), Arrival(game, shrine));
        SetDate(game, 1405, 6, 1);
        // the way on to the shrine itself
        var screen = new Choices(3);
        Assert.Equal(251, game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Seventh, 366)!.Value)!.Run(Context(game, screen, 0)));
        Assert.Null(At(game, Seventh, "spear"));
        ModStates.Of(game.State, Road).Quests["relic"] = new ModQuest();
        Assert.Equal(game.Mods.Cards.NumberOf(Road, 374), Arrival(game, shrine));
    }

    [Fact]
    public void The_spear_comes_to_the_cathedral_or_to_the_sand()
    {
        if (Files is null)
        {
            return;
        }
        var game = AtTheShrine(0, 1);
        var s = game.State;
        Assert.Equal((1, 1, 1, "promised"), (Held(game, Spear), Val(game, Seventh, "looked"), Val(game, Seventh, "spear"), At(game, Seventh, "spear")));
        Assert.Equal(65, Inventory.BestQuality(s, s.Party.LeaderIndex, game.Code("item", Spear)));
        Assert.Null(Arrival(game, Town("st-adalbert")));
        s.CurrentLocation = Town("koenigsberg");
        SetDate(game, 1405, 6, 9);
        Assert.NotEmpty(Lines(game, Seventh, Church));
        var (fame, standing) = (s.Party.Fame, s.Locations[s.CurrentLocation].Reputation);
        Play(game, Seventh, 367, 0, 0);
        Assert.Equal((0, "cathedral", 10, 21, 15), (Held(game, Spear), At(game, Seventh, "spear"), s.Party.Fame - fame, game.Leader[Skill.Virtue], game.Leader[Attribute.DivineFavor]));
        Assert.True(s.Locations[s.CurrentLocation].Reputation > standing);
        Assert.Empty(Lines(game, Seventh, Church));

        // promised and lost on the way
        var lost = AtTheShrine(1);
        Assert.True(new CardAction.TakeItem(lost.Code("item", Spear), 1, CardWho.Anyone).Apply(new CardContext(lost.State, lost.World, new Choices())));
        lost.State.CurrentLocation = Town("koenigsberg");
        Assert.NotEmpty(Lines(lost, Seventh, Church));
        Play(lost, Seventh, 367, 0);
        Assert.Equal("lost", At(lost, Seventh, "spear"));
        Assert.Empty(Lines(lost, Seventh, Church));

        var buried = AtTheShrine(2);
        Assert.Equal((0, "shore", 23, 20), (Held(buried, Spear), At(buried, Seventh, "spear"), buried.Leader[Skill.Virtue], buried.Leader[Attribute.DivineFavor]));
        Assert.Null(Arrival(buried, Town("st-adalbert")));

        // not decided: he is there tomorrow
        var later = AtTheShrine(5);
        Assert.NotNull(Arrival(later, Town("st-adalbert")));
        Play(later, Seventh, 366, 0, 2);
        Assert.Equal("shore", At(later, Seventh, "spear"));
    }

    [Theory]
    [InlineData(1405, true)]
    [InlineData(1450, true)]
    [InlineData(1405, false)]
    public void The_Order_asks_whoever_kept_it(int year, bool sell)
    {
        if (Files is null)
        {
            return;
        }
        var game = AtTheShrine(3, 0);
        var s = game.State;
        Assert.Equal((1, "kept", 20), (Held(game, Spear), At(game, Seventh, "spear"), game.Leader[Skill.Virtue]));
        SetDate(game, year, 9, 1);
        // not in the east, but where the Order is at home
        s.CurrentLocation = Vilnius;
        Assert.Null(DueOf(game, Seventh));
        s.CurrentLocation = Town("koenigsberg");
        Assert.Equal(368, DueOf(game, Seventh));
        s.Party.Purse = Money.From(1, 0, 0);
        Assert.Equal(("raseiniai", "varniai"), (Lithuania.NumberOf("raseiniai") == 19 ? "raseiniai" : "", Lithuania.NumberOf("varniai") == 20 ? "varniai" : ""));
        var before = s.Locations[19].Reputation;
        Play(game, Seventh, 368, 0, sell ? 0 : 1);
        Assert.Equal((sell ? 13 * 240L : 240L, sell ? 0 : 1, sell ? "sold" : null), (s.Party.Purse.TotalPfennigs, Held(game, Spear), At(game, Seventh, "after")));
        Assert.Equal(sell, s.Locations[19].Reputation < before);
        if (!sell)
        {
            // it may still go to the cathedral
            Assert.NotEmpty(Lines(game, Seventh, Church));
            Play(game, Seventh, 367, 0, 0);
            Assert.Equal(("kept", "cathedral", 0), (At(game, Seventh, "spear"), At(game, Seventh, "after"), Held(game, Spear)));
        }
    }

    // the sons on the road: the choice, the roll, the battle, whether the spear is still there, the Virtue, the journal
    [Theory]
    [InlineData(0, 0, Won, 0, 18, "returned")]
    [InlineData(1, 0, Won, 1, 15, "thief")]
    [InlineData(1, 0, Fled, 1, 17, "thief")]
    [InlineData(1, 0, 3, 0, 17, "returned")]
    [InlineData(2, 0, Won, 1, 17, "thief")]
    [InlineData(2, 99, Won, 1, 15, "thief")]
    public void A_stolen_spear_has_two_sons_behind_it(int choice, int roll, int battle, int left, int virtue, string entry)
    {
        if (Files is null)
        {
            return;
        }
        var game = AtTheShrine(4, 0);
        Assert.Equal((1, 17, "stolen"), (Held(game, Spear), game.Leader[Skill.Virtue], At(game, Seventh, "spear")));
        Assert.Null(DueOf(game, Seventh));
        TimePassage.AdvanceDays(game.State, 3);
        Assert.Equal(369, DueOf(game, Seventh));
        game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Seventh, 369)!.Value)!.Run(Context(game, new Choices(choice), roll, () => battle));
        Assert.Equal((left, virtue, entry), (Held(game, Spear), game.Leader[Skill.Virtue], At(game, Seventh, "spear")));
    }

    [Fact]
    public void A_spear_that_was_stolen_twice_is_lost()
    {
        if (Files is null)
        {
            return;
        }
        var game = AtTheShrine(4, 0);
        TimePassage.AdvanceDays(game.State, 3);
        new CardAction.TakeItem(game.Code("item", Spear), 1, CardWho.Anyone).Apply(new CardContext(game.State, game.World, new Choices()));
        Play(game, Seventh, 369, 0);
        Assert.Equal("lost", At(game, Seventh, "spear"));

        // pushed back into the thatch, nothing has happened
        var back = AtTheShrine(4, 1);
        Assert.Equal((0, 20, "asked"), (Held(back, Spear), back.Leader[Skill.Virtue], At(back, Seventh, "spear")));
        Assert.NotNull(Arrival(back, Town("st-adalbert")));
    }

    // no road through these two stories ends in nothing, whatever is chosen and carried
    [Theory]
    [InlineData(Weld, 366, 368)]
    [InlineData(Seventh, 366, 369)]
    public void No_choice_about_the_two_weapons_leads_nowhere(string story, int first, int last)
    {
        if (Files is null)
        {
            return;
        }
        var random = new Random(1);
        for (var journey = 0; journey < 25; journey++)
        {
            var game = new Journey();
            for (var step = 0; step < 40; step++)
            {
                TimePassage.AdvanceDays(game.State, random.Next(30));
                game.State.CurrentLocation = Town(story == Weld ? "vilnius" : random.Next(2) == 0 ? "koenigsberg" : "st-adalbert");
                game.State.Party.Purse = Money.From(random.Next(2) * 30, 0, 0);
                if (random.Next(4) == 0)
                {
                    game.Give(story == Weld ? Blade : Spear);
                }
                var context = Context(game, new AnyChoice(random), 0, () => random.Next(5));
                context.Rolls = (_, _) => random.Next(100);
                Assert.InRange(game.Mods.Cards.Find(game.Mods.Cards.NumberOf(story, random.Next(first, last + 1))!.Value)!.Run(context), -1, 365);
                if (game.State.Party.Slots.Take(4).Any(m => m[Attribute.Endurance] <= 0))
                {
                    break;
                }
            }
        }
    }
}
