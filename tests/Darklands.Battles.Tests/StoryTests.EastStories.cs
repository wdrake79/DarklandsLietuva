using Darklands.Cards;
using Darklands.Content;
using Darklands.Core;
using Darklands.Core.Characters;
using Darklands.Simulation;
using Darklands.Core.Economy;
using Darklands.Core.Rules;
using Darklands.Core.Time;
using Darklands.Core.World;
using Darklands.Core.Worlds;
using Darklands.Simulation.Mods;
using Darklands.Simulation.Overland;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <content>The way to the eastern map (stories/amber-road) and the uprisings there (stories/samogitia).</content>
public sealed partial class StoryTests
{
    private const string Road = "amber-road", War = "samogitia", Bone = "amber-road:bone", Token = "amber-road:oak-token";

    private const int Danzig = 39, Marienburg = 40, ByBoat = 90, TheMap = 12;

    private static int Town(string id) => Lithuania.NumberOf(id)!.Value;

    [Theory]
    [InlineData(""" "passages": [ { "to": "lithuania" } ], """, "\"passages\" in mod.json is a list")]
    [InlineData(""" "passages": [ { "to": "livonia", "if": "world(home)" } ], """, "\"passages\" in mod.json is a list")]
    [InlineData(""" "cityStates": { "ashes": { "dates": [ { "from": { "day": 1, "month": 5, "year": 1402 }, "until": { "day": 1, "month": 6, "year": 1402 } } ] } }, """, "\"in\"")]
    [InlineData(""" "cityStates": { "ashes": { "in": ["lithuania:memel"] } }, """, "\"dates\"")]
    public void A_closed_passage_and_a_dated_state_need_all_they_ask_for(string rest, string said)
    {
        var log = new List<string>();
        Assert.Empty(Load(rest, log: log).Played);
        Assert.Contains(log, l => l.Contains(said, StringComparison.Ordinal));
    }

    // the game enters the first place in its list within reach of the square, not the nearest: tools/worlds/draw_lithuania.py keeps them apart
    [Fact]
    public void Every_place_of_the_eastern_map_opens_itself()
    {
        if (Files is null)
        {
            return;
        }
        var view = Files.ForOneGame();
        view.SetWorld(Lithuania.Id, Lithuania.Compile(view.Read));
        var map = MapSquares.Of(GameData.For(view));
        var entered = map.PlacesFrom(map.MainLand);
        var open = map.Places.Select((place, number) => (place, number))
            .Where(p => p.place.ArrivalCard != CardDispatcher.EndOfCards && p.place.X < map.Width && p.place.Y < map.Height).ToList();
        Assert.NotEmpty(open);
        foreach (var (place, number) in open)
        {
            Assert.True(entered.Contains(number), $"the party cannot walk into {place.Name}");
            var reach = Terrain.PlaceIconCode(place.Icon) == Terrain.City ? 4 : 1;
            foreach (var column in new[] { place.X, place.X - 1 })
            {
                var first = open.First(p => p.place.X >= column - reach && p.place.X <= column + reach + 1 && p.place.Y >= place.Y - reach && p.place.Y <= place.Y + reach + 1);
                Assert.True(first.number == number, $"{place.Name} opens {first.place.Name}");
            }
        }
    }

    [Fact]
    public void A_village_of_the_eastern_map_opens_its_square()
    {
        if (Files is null)
        {
            return;
        }
        const int Village = 8, Square = 0x85;
        var villages = new Journey().State.Locations.Where(p => p.Icon == Village).ToList();
        Assert.NotEmpty(villages);
        Assert.All(villages, v => Assert.Equal(Square, v.ArrivalCard));
    }

    [Fact]
    public void A_party_that_has_been_abroad_keeps_its_passage()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var context = new CardContext(game.State, game.World, new Choices());
        Assert.True(ModPassages.Offered(game.Mods.Passages, context, new Crossing(0, WorldTravel.Home, Danzig, "Danzig")));
        game.State.Worlds.Away[Lithuania.Id] = new AwayWorld();
        Assert.True(ModPassages.Offered(game.Mods.Passages, context, Lithuania.FromHome[0]));
        game.State.Worlds.Away.Remove(Lithuania.Id);
        Assert.False(ModPassages.Offered(game.Mods.Passages, context, Lithuania.FromHome[0]));
    }

    // screens that only know how a battle ends: 0 won
    private sealed class Outcomes(Func<int> battle) : IGameScreens
    {
        public void Barter(int shop, string name, long categories) { }
        public void Camp(int mode) { }
        public void Alchemy(int member, int place) { }
        public void ItemStore() { }
        public void CharacterSheet(int member) { }
        public void PartyInfo() { }
        public void Loot(IList<ItemStack> items, Money money) { }
        public int Battle(BattleRequest request) => battle();
    }

    private static CardContext Context(Journey game, ICardScreen screen, int roll, Func<int>? battle = null) =>
        new(game.State, game.World, screen) { Rolls = (_, _) => roll, Screens = new Outcomes(battle ?? (() => 0)), Battle = (_, _, _) => (battle ?? (() => 0))() };

    private static int Play(Journey game, string story, int card, int roll, params int[] choices)
    {
        var screen = new Choices(choices);
        var next = game.Mods.Cards.Find(game.Mods.Cards.NumberOf(story, card)!.Value)!.Run(Context(game, screen, roll));
        Assert.Equal(choices.Length, screen.Taken);
        return next;
    }

    private static bool Holds(Journey game, string story, string expression)
    {
        // read as the story itself reads it: a mod's state is its own
        var told = ModStates.Of(game.State, story);
        var hour = ModStates.HourNumber(game.State.Date);
        return told.Read(expression, null, hour) != 0;
    }

    private static IReadOnlyList<string> Lines(Journey game, string story, int card) =>
        [.. (new ModAttachments(game.Mods.Attachments.Where(a => a.Mod == story).ToList(), new CardContext(game.State, game.World, new Choices())).At(card) ?? []).Select(l => l.ToString()!)];

    private static void SetDate(Journey game, int year, int month, int day, int hour = 10) => game.State.Date = new GameDate((short)hour, (short)day, (short)(month - 1), (short)year);

    [Fact]
    public void The_bone_is_found_carried_east_and_laid_in_the_sand()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey(abroad: false);
        var s = game.State;
        s.Worlds.Crossings = Lithuania.FromHome;
        SetDate(game, 1400, 6, 1);
        s.CurrentLocation = Danzig;
        s.Party.Purse = Money.From(20, 0, 0);
        bool Open() => ModPassages.Offered(game.Mods.Passages, new CardContext(s, game.World, new Choices()), s.Worlds.Crossings.First(c => c.ToWorld == Lithuania.Id));
        Assert.False(Open());

        // the priest; the workshop, where nothing is found; ale for the porters
        Assert.Empty(Lines(game, Road, 0x1F));
        Play(game, Road, 366, 99, 0, 0);
        Assert.Single(Lines(game, Road, 0x1F));
        Play(game, Road, 367, 99, 0);
        Play(game, Road, 368, 99, 0);
        Assert.True(Holds(game, Road, "trail"));

        // the fire is rushed, and won; the knight is told nothing, and the ale girl knows the wood
        Assert.Equal(TheMap, Play(game, Road, 369, 50, 0));
        Assert.Equal(10, game.Carried(Amber));
        s.CurrentLocation = Marienburg;
        Assert.Single(Lines(game, Road, 0x1D));
        Play(game, Road, 370, 99, 3);
        Assert.True(Holds(game, Road, "wood"));

        // the old man is heard, given a piece of amber, and gives the bone
        foreach (var member in s.Party.Slots.Take(4))
        {
            (member[Skill.Virtue], member[Skill.Religion]) = (20, 20);
        }
        Assert.Equal(TheMap, Play(game, Road, 371, 99, 2, 0));
        Assert.Equal((9, 1, 1), (game.Carried(Amber), game.Carried(Bone), game.Carried(Token)));
        Assert.True(Saints.Knows(s, s.Party.LeaderIndex, game.Code("saint", "amber-road:adalbert")));

        // the captain: from now on the boat goes, and a piece of amber is the fare
        s.CurrentLocation = Danzig;
        Assert.False(Open());
        Assert.Equal(ByBoat, Play(game, Road, 372, 0, 1));
        Assert.True(Open());
        Assert.Equal(Lithuania.Id, s.Worlds.Taken!.ToWorld);
        Assert.Equal((8, 19L * 240), (game.Carried(Amber), s.Party.Purse.TotalPfennigs));
    }

    [Fact]
    public void The_shore_ends_the_road_and_a_party_without_the_bone_finds_a_shore()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        game.State.CurrentLocation = Town("st-adalbert");
        Assert.Equal(251, Play(game, Road, 374, 0));
        game.Give(Bone);
        Assert.Equal(TheMap, Play(game, Road, 374, 0, 0));
        Assert.Equal(0, game.Carried(Bone));
        Assert.True(Saints.Knows(game.State, game.State.Party.LeaderIndex, game.Code("saint", "amber-road:adalbert")));
    }

    [Theory]
    [InlineData(1401, 3, 12, false, false)]
    [InlineData(1401, 3, 13, true, false)]
    [InlineData(1402, 5, 24, true, false)]
    [InlineData(1402, 5, 25, true, true)]
    [InlineData(1402, 11, 1, true, false)]
    [InlineData(1404, 5, 21, true, false)]
    [InlineData(1404, 5, 22, false, false)]
    [InlineData(1409, 5, 25, false, false)]
    [InlineData(1409, 5, 26, true, false)]
    [InlineData(1410, 7, 15, true, false)]
    public void The_elders_hold_Samogitia_while_it_is_up_and_Memel_lies_in_ashes(int year, int month, int day, bool elders, bool ashes)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        SetDate(game, year, month, day);
        var states = ModCityStates.Of(s, game.Mods.CityStates, game.World.CreateLocations(), game.World.CreateLocations())!;
        bool OtherLord(int place) => (states.FlagsSeen(place, 0) & Core.World.Location.UprisingFlag) != 0;
        Assert.Equal((elders, elders, false), (OtherLord(Town("raseiniai")), OtherLord(Town("varniai")), OtherLord(Vilnius)));
        Assert.Equal(ashes, states.At(Town("memel")).Any(x => x.Id == "burnt"));

        // the lord's name follows: the first of the two, or the other
        (s.CurrentLocation, s.CityStates) = (Town("raseiniai"), states);
        Assert.Equal(elders, LocationRules.Query(s, s.CurrentLocation, 32) < 0);
        Assert.Equal((0, 0), (s.City.CityType, s.City.OtherCityType));

        // the same numbers on the game's own map are other towns
        (s.Worlds.Current, s.Worlds.Number) = (WorldTravel.Home, 0);
        Assert.False(OtherLord(Town("raseiniai")));
        Assert.Empty(states.At(Town("memel")));
    }

    [Fact]
    public void The_hostages_come_home_by_day_or_by_night()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var night in new[] { false, true })
        {
            var game = new Journey();
            var s = game.State;
            SetDate(game, 1401, 4, 2);
            s.CurrentLocation = Town("raseiniai");
            // the token of the old Prussian opens the door that words may not
            game.Give(Token);
            Assert.Single(Lines(game, War, 0x06));
            // (roll 0: the thanks promised at the start are drawn with it)
            Play(game, War, 367, 0, 0);
            Assert.True(Holds(game, War, "side"));

            s.CurrentLocation = Town("koenigsberg");
            SetDate(game, 1401, 4, 9, night ? 23 : 10);
            Play(game, War, 368, 0, 0);
            Assert.True(Holds(game, War, "freed"));

            s.CurrentLocation = Town("raseiniai");
            SetDate(game, 1401, 4, 20);
            var known = s.Locations[Town("raseiniai")].Reputation = 50;
            Play(game, War, 367, 99);
            Assert.Contains(Enumerable.Range(0, 4), m => Inventory.Count(s, m, 68) > 0);
            // the elders' thanks are sure: no roll, however well the party is known there
            Assert.InRange(s.Locations[Town("raseiniai")].Reputation - known, 25, 45);
        }
    }

    [Fact]
    public void The_letter_goes_to_Livonia_or_to_the_elders()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var betrayed in new[] { false, true })
        {
            var game = new Journey();
            var s = game.State;
            SetDate(game, 1401, 4, 2);
            s.Party.Purse = Money.From(0, 0, 0);
            s.CurrentLocation = Town("memel");
            Play(game, War, 383, 0, 0);
            Assert.Equal(1, game.Carried("samogitia:letter"));
            s.CurrentLocation = Town(betrayed ? "raseiniai" : "goldingen");
            Play(game, War, betrayed ? 367 : 384, 0, betrayed ? [0] : []);
            Assert.Equal((0, betrayed ? 0 : 8L * 240), (game.Carried("samogitia:letter"), s.Party.Purse.TotalPfennigs));
            // Memel, which sent the letter, thanks the party for it; a letter given away earns nothing there
            Assert.InRange(s.Locations[Town("memel")].Reputation, betrayed ? 0 : 15, betrayed ? 0 : 30);
            Assert.Equal(betrayed ? 1 : -1, ModStates.Of(s, War).Read("side", null, ModStates.HourNumber(s.Date)));
        }
    }

    [Fact]
    public void Each_day_of_the_war_comes_once_and_only_in_the_east()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var abroad in new[] { true, false })
        {
            var game = new Journey(abroad);
            var s = game.State;
            var context = new CardContext(s, game.World, new Choices());
            SetDate(game, 1400, 1, 1);
            var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == War).ToList(), context);
            var seen = new List<string>();
            foreach (var (year, month, day, town) in new[]
                     {
                         (1401, 3, 12, "kaunas"), (1401, 3, 14, "kaunas"), (1401, 10, 5, "kaunas"), (1402, 1, 20, "minsk"), (1402, 7, 12, "asmena"), (1404, 5, 30, "riga"),
                         (1409, 6, 1, "riga"), (1409, 10, 7, "riga"), (1409, 10, 9, "riga"),
                     })
            {
                SetDate(game, year, month, day);
                (s.CurrentLocation, s.MapPosition) = (GameState.Wilderness, new(s.Locations[Town(town)].X, s.Locations[Town(town)].Y + 1));
                while (events.OnTheRoad() is { } card)
                {
                    seen.Add($"{year}: {Enumerable.Range(366, 19).First(n => game.Mods.Cards.NumberOf(War, n) == card)}");
                    ModStates.SetEncounterUnderWay(s, false);
                }
                // the truce is of 8 October, not a day before
                Assert.Equal(abroad && (year, month, day) == (1409, 10, 9), seen.Contains("1409: 380"));
            }
            Assert.Equal(abroad ? ["1401: 366", "1401: 369", "1402: 370", "1402: 374", "1404: 375", "1409: 378", "1409: 380"] : [], seen);
        }
    }

    // every page is a page that can be played: cards from anywhere in the stories, at every stage of the war, with whatever is chosen and rolled
    [Theory]
    [InlineData(Road, 366, 376)]
    [InlineData(War, 366, 397)]
    [InlineData("old-faith", 366, 397)]
    public void No_choice_in_the_stories_leads_nowhere(string story, int first, int last)
    {
        if (Files is null)
        {
            return;
        }
        var random = new Random(1);
        for (var journey = 0; journey < 25; journey++)
        {
            var game = new Journey(abroad: story != Road);
            var s = game.State;
            if (story == Road)
            {
                s.Worlds.Crossings = Lithuania.FromHome;
            }
            // (every second journey of the war is one of 1418)
            SetDate(game, story == War && journey % 2 == 1 ? 1418 : 1400, 3, 1);
            for (var step = 0; step < 60; step++)
            {
                TimePassage.AdvanceDays(s, random.Next(story == War ? journey % 2 == 1 ? 12 : 90 : story != Road && journey % 2 == 1 ? 220 : 5));
                TimePassage.Advance(s, random.Next(24), _ => { });
                s.CurrentLocation = story == Road ? random.Next(Danzig, Marienburg + 1)
                    : Town((story == War ? new[] { "raseiniai", "koenigsberg", "memel", "goldingen", "vilnius", "varniai", "veliuona" }
                        : ["kernave", "rambynas", "ragnit", "betygala", "vilnius", "maisiagala", "kukaveitis", "raseiniai", "satrija", "birutes-hill", "kaunas"])[random.Next(story == War ? 7 : 11)]);
                s.Party.Purse = Money.From(random.Next(2) * 30, 0, 0);
                foreach (var item in new[] { Bone, Token, "amber-road:safe-conduct", Amber, "old-faith:splinter", "old-faith:sword", "samogitia:complaint" }.Where(_ => random.Next(4) == 0))
                {
                    new CardAction.GiveItem(game.Code("item", item), 1, null, CardWho.Leader).Apply(new CardContext(s, game.World, new Choices()));
                }
                var context = Context(game, new AnyChoice(random), 0, () => random.Next(5));
                context.Rolls = (_, _) => random.Next(100);
                var number = random.Next(first, last + 1);
                // Raven's Rest leads into a castle, which only the main loop can play (Ravens_Rest_is_built_and_entered)
                if (story == "old-faith" && number == 375)
                {
                    continue;
                }
                var card = game.Mods.Cards.NumberOf(story, number)!.Value;
                var next = game.Mods.Cards.Find(card)!.Run(context);
                // (a card may lead to another of the stories' cards, never round and round)
                for (var further = 0; next > 365 && further < 3; further++)
                {
                    next = game.Mods.Cards.Find(next)!.Run(context);
                }
                Assert.InRange(next, -1, 365);
                // the dead and the lost make room for the next journey
                if (s.Party.Slots.Take(4).Any(m => m[Attribute.Endurance] <= 0))
                {
                    break;
                }
            }
        }
    }

    // takes any option that is offered
    private sealed class AnyChoice(Random random) : ICardScreen
    {
        public void Show(string cardName, string picture) { }
        public void ShowPicture(string picture) { }
        public void Text(int block, TextFrame frame = TextFrame.OnPicture) { }
        public int Choose(int block, IReadOnlyList<OptionState> options, Func<int, OptionHint>? hint = null)
        {
            var enabled = Enumerable.Range(0, options.Count).Where(i => options[i] == OptionState.Enabled).ToList();
            Assert.NotEmpty(enabled);
            return enabled[random.Next(enabled.Count)];
        }
        public void Post(GameMessage message) { }
        public void Tell(GameText message, int member = OptionHint.WholeParty) { }
        public void PassTime(int hours) { }
    }
}
