using Darklands.Cards;
using Darklands.Content;
using Darklands.Content.Worlds;
using Darklands.Core;
using Darklands.Core.Characters;
using Darklands.Core.Events;
using Darklands.Core.Randomness;
using Darklands.Core.Rules;
using Darklands.Core.Worlds;
using Darklands.Persistence;
using Darklands.Presentation;
using Darklands.Simulation;
using Darklands.Simulation.Mods;
using Darklands.Simulation.Overland;
using Attribute = Darklands.Core.Characters.Attribute;

namespace Darklands.Battles.Tests;

/// <summary>
/// The stories told on the maps of our own (docs/WORLDS.md "Stories"): scenes that know the map, a scene on arriving at a place, what a
/// story may not do, the mark in a saved game; and the first one, the keeper of the grove at Kernavė (stories/old-faith).
/// </summary>
public sealed partial class StoryTests
{
    private static readonly GameFiles? Files =
        Darklands.Platform.LocalPaths.Get("game", "DARKLANDS_DIR") is { } folder && GameFiles.IsGameFolder(folder) ? new GameFiles(folder) : null;

    private static readonly string Root = FindRoot();

    private static readonly WorldPack Lithuania = WorldPack.Read(Path.Combine(Root, "worlds", "lithuania"));

    private static readonly int Kernave = Lithuania.NumberOf("kernave")!.Value, Vilnius = Lithuania.NumberOf("vilnius")!.Value;

    private const string Rite = "old-faith:medeina", Wax = "old-faith:wax", Amber = "old-faith:amber";

    private const int Altar = 254;

    private static string FindRoot()
    {
        var at = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(at!.FullName, "stories")))
        {
            at = at.Parent;
        }
        return at.FullName;
    }

    private static IReadOnlyList<ModManifest> Stories => ModFolders.ReadStories(Path.Combine(Root, "stories"));

    // a mod of one card, with whatever else is given
    private static ModSet Load(string rest, bool asStory = false, List<string>? log = null, string page = """{ "text": "a", "next": 2 }""")
    {
        var mod = new ModManifest("x", "tale", $$"""{ {{rest}} "cards": [ { "number": 366, "savesAs": 2, "pages": [ {{page}} ] } ] }""", null);
        return ModSet.Load(asStory ? [] : [mod], line => log?.Add(line), worlds: [Lithuania], stories: asStory ? [mod] : null);
    }

    [Theory]
    [InlineData("world(lithuania)", "", 5, false)]
    [InlineData("world(lithuania)", "lithuania", 5, true)]
    [InlineData("world(home)", "", 5, true)]
    [InlineData("world(home)", "lithuania", 5, false)]
    [InlineData("at(lithuania:kernave)", "lithuania", -1, true)]
    [InlineData("at(lithuania:kernave)", "", -1, false)]
    [InlineData("at(lithuania:kernave)", "lithuania", 5, false)]
    [InlineData("not at(lithuania:vilnius) and at(place:5)", "lithuania", 5, true)]
    public void An_expression_knows_the_map(string text, string world, int place, bool holds)
    {
        var expression = CardExpression.Parse(text, condition: true, out var problem, worlds: [Lithuania]);
        Assert.True(problem is null, problem);
        var state = new GameState(new MscRandom(1)) { CurrentLocation = place < 0 ? Kernave : place };
        state.Worlds.Current = world;
        Assert.Equal(holds, expression!.Holds(new CardContext(state, null!, new Choices())));
    }

    [Theory]
    [InlineData("world(livonia)", "home, lithuania")]
    [InlineData("at(lithuania:kernav)", "no town or place with the id \"kernav\"")]
    [InlineData("reputation(lithuania:kernave) > 0", "no played mod adds the place")]
    public void A_map_or_a_place_that_is_not_there_is_refused(string text, string said)
    {
        Assert.Null(CardExpression.Parse(text, condition: true, out var problem, worlds: [Lithuania]));
        Assert.Contains(said, problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("\"at\": \"lithuania:kernav\", \"card\": 366", "needs an \\\"at\\\"")]
    [InlineData("\"at\": \"kernave\", \"card\": 366", "needs an \\\"at\\\"")]
    [InlineData("\"at\": \"lithuania:kernave\", \"card\": 254", "needs a \\\"card\\\"")]
    [InlineData("\"at\": \"lithuania:kernave\", \"card\": 366, \"when\": \"day\"", "knows at, card and if")]
    public void An_arrival_that_cannot_be_used_is_refused(string arrival, string said)
    {
        var log = new List<string>();
        Assert.Empty(Load($$""" "arrivals": [ { {{arrival}} } ], """, log: log).Played);
        Assert.Contains(log, l => l.Contains(said.Replace("\\", "", StringComparison.Ordinal), StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("\"joinParty\": \"Mantas\"", "needs \"for\"")]
    [InlineData("\"joinParty\": \"\", \"for\": { \"days\": 3 }", "needs a name of 1 to 24 plain letters")]
    [InlineData("\"joinParty\": \"Mantas\", \"shortName\": \"Mantas Mantas\", \"for\": { \"days\": 3 }", "one of 1 to 10")]
    [InlineData("\"joinParty\": \"Mantas\", \"for\": { \"days\": 366 }", "\"for\" must be")]
    [InlineData("\"leaveParty\": 1", "must be true")]
    public void A_companion_that_cannot_join_is_refused(string action, string said)
    {
        var log = new List<string>();
        Assert.Empty(Load("", log: log, page: $$"""{ "text": "a", "do": { {{action}} }, "next": 2 }""").Played);
        Assert.Contains(log, l => l.Contains(said, StringComparison.Ordinal));
    }

    [Fact]
    public void A_story_only_adds_and_a_mod_of_its_name_takes_its_place()
    {
        const string Overrides = """{ "cards": [ { "number": 2, "overrides": true, "pages": [ { "text": "a", "next": "original" } ] } ] }""";
        var bad = new ModManifest("x", "tale", Overrides, null);
        Assert.Empty(ModSet.Load([], worlds: [Lithuania], stories: [bad]).Played);
        Assert.Single(ModSet.Load([bad], worlds: [Lithuania]).Played);

        var story = Load(""" "arrivals": [ { "at": "lithuania:kernave", "card": 366 } ], """, asStory: true);
        Assert.Equal(["tale"], story.Stories);
        Assert.Equal((Kernave, 366), (Assert.Single(story.Arrivals).Place, story.Arrivals[0].Card));
        Assert.Empty(story.WithoutStories().Arrivals);

        var own = ModSet.Load([bad], worlds: [Lithuania], stories: [bad]);
        Assert.Empty(own.Stories);
        Assert.Single(own.Played);
    }

    // the stories as they ship are played whole, and only on their maps
    [Fact]
    public void Every_story_that_ships_is_played()
    {
        if (Files is null)
        {
            // without the game's data the records are not read: the cards' texts and conditions still are
            Assert.All(Stories, s => Assert.Empty(ModFolder.From(s, worlds: [Lithuania]).Problems));
            return;
        }
        var game = new Journey();
        Assert.True(Stories.Count == game.Mods.Played.Count, string.Join("\n", game.Mods.Log));
        Assert.True(game.Mods.Played.All(m => m.Warnings.Count == 0), string.Join("\n", game.Mods.Played.SelectMany(m => m.Warnings)));
    }

    // a card screen that takes the options it is told, by their number on the page
    private sealed class Choices(params int[] choices) : ICardScreen
    {
        private int _next;

        public int Taken => _next;

        public IReadOnlyList<OptionState> Offered { get; private set; } = [];

        public OptionHint? Hint { get; private set; }

        public void Show(string cardName, string picture)
        {
        }

        public void ShowPicture(string picture)
        {
        }

        public void Text(int block, TextFrame frame = TextFrame.OnPicture)
        {
        }

        public int Choose(int block, IReadOnlyList<OptionState> options, Func<int, OptionHint>? hint = null)
        {
            Offered = [.. options];
            var choice = choices[_next++];
            Assert.Equal(OptionState.Enabled, options[choice]);
            Hint = hint?.Invoke(choice);
            return choice;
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

    // a party on the eastern map, with the stories
    private sealed class Journey
    {
        public Journey(bool abroad = true)
        {
            var view = Files!.ForOneGame();
            Mods = ModSet.Load([], null, game: GameData.For(view), worlds: [Lithuania], stories: Stories);
            GameData.Use(view, Mods.Records);
            Files_ = view;
            State = NewGame.Quickstart(GameData.For(view).World, 7);
            State.Behaviour = OriginalBehaviour.Of(RulePreset.Fixed);
            if (abroad)
            {
                view.SetWorld(Lithuania.Id, Lithuania.Compile(view.Read));
                WorldRules.Cross(State, 0, Lithuania.Id, Lithuania.Number, 0, World, World.CreateLocations);
            }
            State.Data = World;
            Leader = State.Party.Slots[State.Party.LeaderIndex];
        }

        public GameFiles Files_ { get; }

        public ModSet Mods { get; }

        public GameState State { get; set; }

        public Character Leader { get; }

        public WorldData World => GameData.For(Files_).World;

        public int Code(string kind, string id) => GameData.For(Files_).NewRecordCode(kind, id)!.Value;

        public ModState Told => ModStates.Of(State, "old-faith");

        public int Standing => Told.Read("standing", null, ModStates.HourNumber(State.Date));

        public bool Knows => Saints.Knows(State, State.Party.LeaderIndex, Code("saint", Rite));

        public void Give(string item) => Assert.True(new CardAction.GiveItem(Code("item", item), 1, null, CardWho.Leader).Apply(new CardContext(State, World, new Choices())));

        public int Carried(string item) => Inventory.Count(State, State.Party.LeaderIndex, Code("item", item));

        // the story's card with these choices and every roll the same; where it led
        public int Play(int card, int roll, params int[] choices) => Play(card, roll, new Choices(choices));

        public int Play(int card, int roll, Choices screen)
        {
            var context = new CardContext(State, World, screen) { Rolls = (_, _) => roll };
            return Mods.Cards.Find(Mods.Cards.NumberOf("old-faith", card)!.Value)!.Run(context);
        }
    }

    // the options of the grove's page, by their number
    private const int Work = 1, Snares = 2, Learn = 3, Offer = 4, Stone = 5, Rambynas = 6, Leave = 7;

    [Fact]
    public void The_grove_receives_the_party_on_its_own_map_until_the_altar_is_cast_down()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        var grove = game.Mods.Cards.NumberOf("old-faith", 366)!.Value;
        Assert.Equal(("Kernave", Altar), (s.Locations[Kernave].Name, s.Locations[Kernave].ArrivalCard));

        Assert.Equal(Altar, WalkTo(Kernave));
        s.ArrivalScene = new ModArrivals(game.Mods.Arrivals, new CardContext(s, game.World, new Choices())).At;
        Assert.Equal(grove, WalkTo(Kernave));
        Assert.Equal(Altar, WalkTo(s.Locations.First(l => l.Name == "Kukaveitis").Index));

        // the same number on the game's own map is another place
        s.Worlds.Current = WorldTravel.Home;
        Assert.Equal(Altar, WalkTo(Kernave));
        s.Worlds.Current = Lithuania.Id;

        Assert.Equal(Altar, game.Play(366, 50, 0, Stone, 0));
        Assert.Equal((0, Altar), (game.Standing, WalkTo(Kernave)));

        int WalkTo(int place)
        {
            var map = new WorldMap(Darklands.Content.Formats.Maps.WorldMapData.Decode(game.Files_.Read("DARKLAND.MAP")), s.Locations);
            var travel = new OverlandTravel(s, map, _ => false);
            var at = s.Locations[place];
            s.MapPosition = new(at.X, at.Y - 1);
            travel.Begin();
            var (x, y) = ((at.X * WorldMap.TileWidth) + (at.Y % 2 == 1 ? 8 : 0), (at.Y * WorldMap.RowHeight) - 6);
            var step = travel.Step(x, y);
            Assert.Equal((StepOutcome.Arrived, place), (step.Outcome, s.CurrentLocation));
            return step.Card;
        }
    }

    [Fact]
    public void The_rite_is_learned_from_the_keeper_by_one_who_has_earned_it()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var (s, leader) = (game.State, game.Leader);
        s.CurrentLocation = Kernave;
        (leader[Skill.Woodwise], leader[Skill.SpeakCommon], leader[Attribute.Charisma]) = (40, 44, 28);

        // clean hands, a day's work, the snares: a stranger is told what to do, and then is none
        Assert.Equal(12, game.Play(366, 0, 0, Learn, Leave));
        Assert.Equal((3, false), (game.Standing, game.Knows));
        var day = ModStates.DayNumber(s.Date);
        Assert.Equal(12, game.Play(366, 0, Work, Snares, Leave));
        Assert.Equal((11, day + 1), (game.Standing, ModStates.DayNumber(s.Date)));
        // neither again now, and the offering is not spoken of
        var seen = new Choices(Leave);
        game.Play(366, 0, seen);
        Assert.DoesNotContain(OptionState.Enabled, new[] { seen.Offered[Work], seen.Offered[Snares], seen.Offered[Offer] });

        // one who sees planks is not taught; one who knows the wood is, by a good talk: (28 + 44) / 2
        leader[Skill.Woodwise] = 29;
        Assert.Equal(12, game.Play(366, 0, Learn, Leave));
        leader[Skill.Woodwise] = 30;
        Assert.Equal(12, game.Play(366, 37, Learn, 0, Leave));
        Assert.False(game.Knows);
        Assert.Equal(12, game.Play(366, 0, Learn, Leave));
        Core.Rules.TimePassage.AdvanceDays(s, 3);
        var talk = new Choices(Learn, 0, Leave);
        Assert.Equal(12, game.Play(366, 36, talk));
        Assert.Equal((true, 3), (game.Knows, talk.Taken));
        Assert.Single(s.Party.Slots, m => m.Saints.Contains(game.Code("saint", Rite)));
    }

    [Theory]
    [InlineData(Wax, 0, 48)]
    [InlineData(Amber, 1, 63)]
    public void An_offering_costs_the_gift_and_favor_and_may_be_heard(string gift, int option, int chance)
    {
        if (Files is null)
        {
            return;
        }
        foreach (var roll in new[] { chance, chance + 1 })
        {
            var game = Ready(gift);
            var (s, leader) = (game.State, game.Leader);
            var heard = roll == chance;
            var screen = new Choices(Offer, option, Leave);
            Assert.Equal(12, game.Play(366, roll, screen));
            Assert.Equal((0, 50, heard ? 17 : 16), (game.Carried(gift), leader[Attribute.DivineFavor], game.Standing));
            Assert.Equal(22, leader[Skill.Virtue]);
            // nobody is hurt: a roll over 25 to 50 gives the safe road, a higher one the quick one
            Assert.Equal(heard && roll <= 50, s.Events.Started(0x4F));
            Assert.Equal(heard && roll > 50, DayProtections.RunsOnTheParty(s, DayProtections.EustaceTravel));
            // not again this month
            game.Give(gift);
            Assert.Equal(12, game.Play(366, 0, Offer, Leave));
            Assert.Equal((1, 50), (game.Carried(gift), leader[Attribute.DivineFavor]));
            Core.Rules.TimePassage.AdvanceDays(s, 31);
            Assert.False(s.Events.Started(0x4F));
            Assert.False(DayProtections.RunsOnTheParty(s, DayProtections.EustaceTravel));
        }
    }

    [Fact]
    public void An_offering_heals_the_hurt_before_anything_else()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var (slot, hurt) in Enumerable.Range(0, 4).SelectMany(i => new[] { (i, Attribute.Endurance), (i, Attribute.Strength) }))
        {
            var game = Ready(Wax);
            var member = game.State.Party.Slot(slot);
            member.AttributeMaximums[(int)hurt] = 30;
            member[hurt] = 10;
            Assert.Equal(12, game.Play(366, 48, Offer, 0, Leave));
            Assert.Equal(hurt == Attribute.Endurance ? 30 : 20, member[hurt]);
            Assert.False(game.State.Events.Started(0x4F));
            Assert.False(DayProtections.RunsOnTheParty(game.State, DayProtections.EustaceTravel));
        }
    }

    [Fact]
    public void A_friar_may_see_the_offering_and_an_empty_heart_offers_nothing()
    {
        if (Files is null)
        {
            return;
        }
        // heard (0 of 48) and seen (0 of 25)
        var game = Ready(Wax);
        Assert.Equal(12, game.Play(366, 0, Offer, 0));
        Assert.Equal((17, 21), (game.Standing, game.Leader[Skill.Virtue]));

        var empty = Ready(Wax);
        empty.Leader[Attribute.DivineFavor] = 10;
        Assert.Equal(12, empty.Play(366, 0, Offer, Leave));
        Assert.Equal((1, 10), (empty.Carried(Wax), empty.Leader[Attribute.DivineFavor]));

        // and nobody reaches her by praying from afar
        (game.Leader[Skill.Virtue], game.Leader.AttributeMaximums[(int)Attribute.DivineFavor], game.Leader[Attribute.DivineFavor]) = (99, 99, 99);
        Assert.Equal(0, Saints.ChanceHigh(game.State, game.State.Party.LeaderIndex, game.Code("saint", Rite)));
    }

    // the example of the design: a hunter who knows the rite, at standing 16, with one gift
    private static Journey Ready(string gift)
    {
        var game = new Journey();
        var (s, leader) = (game.State, game.Leader);
        s.CurrentLocation = Kernave;
        (leader[Skill.Woodwise], leader[Skill.Virtue]) = (52, 22);
        (leader.AttributeMaximums[(int)Attribute.DivineFavor], leader[Attribute.DivineFavor]) = (99, 60);
        Saints.Learn(s, s.Party.LeaderIndex, game.Code("saint", Rite));
        game.Told.Write("met", null, 1, null);
        game.Told.Write("standing", null, 16, null);
        game.Give(gift);
        return game;
    }

    [Fact]
    public void Wax_and_amber_are_sold_in_the_market_of_Vilnius_only()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        s.CurrentLocation = Vilnius;
        s.Party.Purse = Core.Economy.Money.From(0, 11, 0);
        game.Play(367, 0, 0, 1, 2, 3);
        Assert.Equal((1, 1, 0L), (game.Carried(Wax), game.Carried(Amber), s.Party.Purse.TotalPfennigs));

        var lines = new ModAttachments(game.Mods.Attachments, new CardContext(s, game.World, new Choices()));
        Assert.Equal(3, lines.At(0x15)!.Count);
        s.CurrentLocation = Vilnius + 1;
        Assert.Null(lines.At(0x15));
        (s.CurrentLocation, s.Worlds.Current) = (Vilnius, WorldTravel.Home);
        Assert.Null(lines.At(0x15));
    }

    // the women of the grove, up to the evening the oak came down; the leg is looked at by a healer, or not
    private static Journey OakDown(bool castDown = false, params int[] leg)
    {
        var game = new Journey();
        var s = game.State;
        game.Told.Write("castDown", null, castDown ? 1 : 0, null);
        foreach (var member in s.Party.Slots)
        {
            member[Skill.Healing] = leg.Length > 0 ? 30 : 29;
        }
        s.CurrentLocation = Vilnius;
        Assert.Equal([367, 368, 381], Offered(game, 0x15));
        Assert.Empty(Offered(game, 0x1B));
        game.Play(368, 0, castDown ? [0] : [0, 0]);
        Assert.Equal(1, Value(game, "stage"));
        Assert.Equal([367, 381], Offered(game, 0x15));

        s.CurrentLocation = Lithuania.NumberOf("maisiagala")!.Value;
        Assert.Equal([369], Offered(game, 0x85));
        var oak = new Choices(leg.Length > 0 ? leg : [1]);
        game.Play(369, 0, oak);
        Assert.Equal((leg.Length > 0 ? leg.Length : 1, 2), (oak.Taken, Value(game, "stage")));
        Assert.Empty(Offered(game, 0x85));
        s.CurrentLocation = Vilnius;
        return game;
    }

    private static int Value(Journey game, string name) => game.Told.Read(name, null, ModStates.HourNumber(game.State.Date));

    // the story's lines on one of the game's menus, by their cards' numbers
    private static List<int> Offered(Journey game, int menu) =>
        [.. (new ModAttachments(game.Mods.Attachments, new CardContext(game.State, game.World, new Choices())).At(menu) ?? [])
            .Select(l => Enumerable.Range(366, 40).First(n => game.Mods.Cards.NumberOf("old-faith", n) == l.Card))];

    // the card the story brings by itself now, or none
    private static bool AxesDue(Journey game) => new ModEvents(game.Mods.Events, new CardContext(game.State, game.World, new Choices())).OnTheRoad() is not null;

    [Theory]
    [InlineData(new[] { 0, 0 }, 10, -5)]
    [InlineData(new[] { 0, 1 }, 0, 15)]
    [InlineData(new[] { 0, 2 }, 0, 0)]
    [InlineData(new int[0], 0, 0)]
    public void What_is_said_of_the_leg_weighs_at_the_hearing(int[] leg, int plea, int bargain)
    {
        if (Files is null)
        {
            return;
        }
        foreach (var (option, won, path, fate) in new[] { (0, true, 1, 1), (0, false, 1, 2), (1, true, 3, 3), (1, false, 1, 2) })
        {
            var game = OakDown(leg: leg);
            var s = game.State;
            foreach (var member in s.Party.Slots)
            {
                (member[Attribute.Charisma], member[Skill.SpeakCommon], member[Skill.Religion]) = (30, 50, 40);
            }
            Assert.Equal([371], Offered(game, 0x1B));
            var chance = option == 0 ? 40 + plea : 25 + bargain;
            var fame = s.Party.Fame;
            game.Play(371, won ? chance : chance + 1, option);
            Assert.Equal(fate == 2 ? 0 : 10, s.Party.Fame - fame);
            Assert.Equal((path, fate, 3), (Value(game, "path"), Value(game, "fate"), Value(game, "stage")));
            // it is settled: no hearing, no lodging, and no axes later
            Assert.Empty(Offered(game, 0x1B));
            Assert.Empty(Offered(game, 0x13));
            Core.Rules.TimePassage.AdvanceDays(s, 20);
            Assert.False(AxesDue(game));

            s.CurrentLocation = Kernave;
            game.Told.Write("met", null, 1, null);
            var before = game.Standing;
            if (fate == 2)
            {
                Assert.Equal(12, game.Play(366, 0, 1));
            }
            else
            {
                Assert.Equal(12, game.Play(366, 0, Leave));
                Assert.Equal(12, game.Play(366, 0, Leave));
                Assert.Equal(before + (fate == 1 ? 10 : 3), game.Standing);
            }
        }
    }

    [Fact]
    public void The_axemen_are_guarded_or_sent_home()
    {
        if (Files is null)
        {
            return;
        }
        foreach (var castDown in new[] { false, true })
        {
            var game = OakDown(castDown);
            var s = game.State;
            // after the altar was overturned only Jerome asks
            Assert.Equal(castDown ? [] : [371], Offered(game, 0x1B));
            Assert.Equal([370], Offered(game, 0x13));
            game.Play(370, 0, 0);
            Assert.Empty(Offered(game, 0x1B));
            s.CurrentLocation = Kernave;
            Assert.NotNull(new ModArrivals(game.Mods.Arrivals, new CardContext(s, game.World, new Choices())).At(Kernave));
            var purse = s.Party.Purse.TotalPfennigs;
            Assert.Equal(12, game.Play(366, 0, 0));
            Assert.Equal((2, 2, 0), (Value(game, "path"), Value(game, "fate"), game.Standing));
            Assert.Equal(12, game.Play(366, 0));
            s.CurrentLocation = Vilnius;
            Assert.Equal([370], Offered(game, 0x13));
            var virtue = game.Leader[Skill.Virtue];
            game.Play(370, 0);
            Assert.Equal(5 * 240, s.Party.Purse.TotalPfennigs - purse);
            Assert.True(game.Leader[Skill.Virtue] > virtue);
            // Jerome is gone, and a priest has asked for the party
            Assert.Equal([382], Offered(game, 0x13));
        }

        var turned = OakDown();
        turned.Play(370, 0, 0);
        turned.State.CurrentLocation = Kernave;
        // a first try fails, and the party goes back to the road; the second one is heard
        Assert.Equal(12, turned.Play(366, 99, 1, 2));
        Assert.Equal(12, turned.Play(366, 0, 1));
        Assert.Equal((1, 1), (Value(turned, "path"), Value(turned, "fate")));
    }

    [Fact]
    public void The_axes_reach_Kernave_in_fourteen_days_or_in_twice_that()
    {
        if (Files is null)
        {
            return;
        }
        // nothing is done
        var game = OakDown();
        Core.Rules.TimePassage.AdvanceDays(game.State, 13);
        Assert.False(AxesDue(game));
        Core.Rules.TimePassage.AdvanceDays(game.State, 1);
        Assert.True(AxesDue(game));
        game.Play(372, 0);
        Assert.Equal((2, 0), (Value(game, "fate"), Value(game, "path")));
        Assert.False(AxesDue(game));

        // the axes are hidden, and nobody knows by whom
        game = OakDown();
        game.Play(370, 0, 3);
        Assert.Equal((1, 0, 23), (Value(game, "hid"), Value(game, "plea"), game.State.Date.Hour));
        Core.Rules.TimePassage.AdvanceDays(game.State, 14);
        Assert.True(AxesDue(game));
        game.Play(372, 0);
        Assert.Equal(0, Value(game, "fate"));
        Assert.Equal([371], Offered(game, 0x1B));
        Core.Rules.TimePassage.AdvanceDays(game.State, 13);
        Assert.False(AxesDue(game));
        Core.Rules.TimePassage.AdvanceDays(game.State, 1);
        Assert.True(AxesDue(game));
        game.Play(372, 0);
        Assert.Equal((2, 1), (Value(game, "fate"), Value(game, "path")));

        // the party is found out: no more time, and less trust
        game = OakDown();
        game.Play(370, 99, 3);
        Assert.Equal((-20, -20), (Value(game, "plea"), Value(game, "bargain")));
        game.Play(370, 0);
        Core.Rules.TimePassage.AdvanceDays(game.State, 14);
        game.Play(372, 0);
        Assert.Equal(2, Value(game, "fate"));
    }

    private static readonly int Betygala = Lithuania.NumberOf("betygala")!.Value, RavensRest = Lithuania.NumberOf("ravens-rest")!.Value;

    // the quest of the hammer, begun at Betygala in January
    private static Journey Winter()
    {
        var game = new Journey();
        var s = game.State;
        s.Date = s.Date with { Month = 0, Day = 10 };
        s.Party.Purse = Core.Economy.Money.From(20, 0, 0);
        s.CurrentLocation = Betygala;
        Assert.Equal([374], Offered(game, 0x85));
        game.Play(374, 0, GoOn);
        return game;
    }

    // the options of the cold forge, by their number
    private const int AskTheWay = 0, OldHammer = 1, NewHammer = 2, OnlyIron = 3, GoOn = 4;

    private static string? Entry(Journey game) => ModStates.Of(game.State, "old-faith").Quests["sun"].Entry;

    private static int Members(Journey game) => game.State.Party.Slots.Count(m => m.OccupiesSlot);

    private static int? Arrival(Journey game, int place) => new ModArrivals(game.Mods.Arrivals, new CardContext(game.State, game.World, new Choices())).At(place);

    [Fact]
    public void The_hammer_is_asked_for_in_winter_only()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        foreach (var month in Enumerable.Range(0, 12))
        {
            s.Date = s.Date with { Month = (short)month };
            s.CurrentLocation = Lithuania.NumberOf("kaunas")!.Value;
            Assert.Equal(month is 0 or 11 ? [373] : [], Offered(game, 0x1A));
            s.CurrentLocation = Betygala;
            Assert.Equal(month is 0 or 11 ? [374] : [], Offered(game, 0x85));
        }
        Assert.Null(Arrival(game, RavensRest));
    }

    [Fact]
    public void Mantas_fills_the_fifth_place_and_goes_home_when_the_hammer_does()
    {
        if (Files is null)
        {
            return;
        }
        var game = Winter();
        var s = game.State;
        Assert.Equal(4, Members(game));
        game.Play(374, 0, AskTheWay, 0, GoOn);
        Assert.Equal((5, "Mantas"), (Members(game), s.Party.Slot(4).ShortName));
        Assert.Equal(1, s.HirelingCount);
        // he is asked once
        var again = new Choices(GoOn);
        game.Play(374, 0, again);
        Assert.Equal(OptionState.Hidden, again.Offered[AskTheWay]);

        // the castle is stormed: first left again, then won
        Assert.NotNull(Arrival(game, RavensRest));
        s.CurrentLocation = RavensRest;
        Assert.Equal(-2, game.Play(375, 0, 0));
        ModStates.Dungeon(s)!.Result = 2;
        Assert.Equal(12, game.Play(375, 0));
        Assert.Equal((0, "asked"), (Value(game, "hammer"), Entry(game)));
        game.Play(375, 0, 0);
        ModStates.Dungeon(s)!.Result = 0;
        Assert.Equal(12, game.Play(375, 0));
        Assert.Equal((1, 1, "have"), (Value(game, "hammer"), Value(game, "fallen"), Entry(game)));
        Assert.Equal(12, game.Play(375, 0));

        s.CurrentLocation = Betygala;
        game.Play(374, 0, OldHammer);
        Assert.Equal((4, 0, 6, "home"), (Members(game), s.HirelingCount, game.Standing, Entry(game)));
        Assert.Equal(1, Inventory.Count(s, s.Party.LeaderIndex, 10));
        Assert.False(s.Events.Started(EventKinds.MemberTerm) || s.Events.Started(EventKinds.MemberLeft));
        Assert.Empty(Offered(game, 0x85));

        // the castle is the game's own again after a month, and the sun comes back after two weeks
        Assert.False(AxesDue(game));
        Core.Rules.TimePassage.AdvanceDays(s, 14);
        Assert.True(AxesDue(game));
        game.Play(376, 0);
        Assert.False(AxesDue(game));
        Core.Rules.TimePassage.AdvanceDays(s, 17);
        Assert.Null(Arrival(game, RavensRest));
    }

    [Fact]
    public void A_party_of_five_has_no_place_for_Mantas()
    {
        if (Files is null)
        {
            return;
        }
        var game = Winter();
        PartyRules.AddMember(game.State, "Wolf Bauer", "Wolf", "F01", 100, 7);
        var screen = new Choices(AskTheWay, 0, GoOn);
        game.Play(374, 0, screen);
        Assert.Equal((5, 3, 0), (Members(game), screen.Taken, Value(game, "mantas")));
        // the game's own hireling is no companion of ours: he stays when the quest ends
        game.Play(374, 0, OnlyIron, 0);
        Assert.Equal((5, 3), (Members(game), Value(game, "sunEnd")));
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(1, 2)]
    public void The_hammer_can_be_bought(int option, int florins)
    {
        if (Files is null)
        {
            return;
        }
        var game = Winter();
        var s = game.State;
        s.CurrentLocation = RavensRest;
        Assert.Equal(147, game.Play(375, 0, 2));
        var before = s.Party.Purse.TotalPfennigs;
        Assert.Equal(12, game.Play(375, 0, 1, option));
        Assert.Equal((florins * 240L, 1), (before - s.Party.Purse.TotalPfennigs, Value(game, "hammer")));
        Assert.Null(Arrival(game, RavensRest));
    }

    [Fact]
    public void A_false_hammer_is_forged_in_Kaunas()
    {
        if (Files is null)
        {
            return;
        }
        var game = Winter();
        var s = game.State;
        s.CurrentLocation = Lithuania.NumberOf("kaunas")!.Value;
        game.Play(373, 99, 0);
        Assert.Equal(0, Value(game, "hammer"));
        game.Play(373, 0, 0);
        Assert.Equal((2, "forged", 18 * 240L), (Value(game, "hammer"), Entry(game), s.Party.Purse.TotalPfennigs));
        Assert.Empty(Offered(game, 0x1A));
        s.CurrentLocation = Betygala;
        game.Play(374, 0, NewHammer);
        Assert.Equal((2, 3, "false"), (Value(game, "sunEnd"), game.Standing, Entry(game)));
    }

    [Fact]
    public void The_sun_comes_back_by_herself_and_Mantas_goes_home()
    {
        if (Files is null)
        {
            return;
        }
        var game = Winter();
        game.Play(374, 0, AskTheWay, 0, GoOn);
        Core.Rules.TimePassage.AdvanceDays(game.State, 45);
        Assert.True(AxesDue(game));
        game.Play(376, 0);
        Assert.Equal((4, "late"), (Members(game), Entry(game)));
        Assert.Empty(Offered(game, 0x85));
        Assert.Null(Arrival(game, RavensRest));
    }

    // Raven's Rest as the story writes it, built and entered through the game's main loop by the party
    [Fact]
    public void Ravens_Rest_is_built_and_entered()
    {
        if (Files is null)
        {
            return;
        }
        var story = File.ReadAllText(Path.Combine(Root, "stories", "old-faith", "mod.json"));
        var from = story.IndexOf('{', story.IndexOf("\"dungeon\":", StringComparison.Ordinal)) + 1;
        var castle = story[from..story.IndexOf("\"won\":", from, StringComparison.Ordinal)].TrimEnd().TrimEnd(',').TrimEnd().TrimEnd('}');
        var mods = ModDungeonPlayTests.Mod(Files, ModDungeonPlayTests.Pages(castle), Stories.Single(s => s.Id == "eastern-figures"));
        var (visits, state, _) = ModDungeonPlayTests.Play(Files, mods, null, ModDungeonPlayTests.WalkOut);
        Assert.Equal((0x7D, 2), (Assert.Single(visits).Type, visits[0].Result));
        Assert.All(state.Party.Slots.Where(m => m.OccupiesSlot), m => Assert.Equal(CharacterStatus.Able, m.Status));
    }

    private static readonly int Hill = Lithuania.NumberOf("rambynas")!.Value, Ragnit = Lithuania.NumberOf("ragnit")!.Value;

    // the options of the hill, and those of the commander's table
    private const int WashWounds = 1, Villages = 2, Strike = 3, Dig = 4, Down = 5;

    private const int RouteBook = 0, Border = 1, NothingThere = 2;

    private static string? StoneEntry(Journey game) => ModStates.Of(game.State, "old-faith").Quests.GetValueOrDefault("stone")?.Entry;

    // the commander's offer is taken, by a party on this path; it stands at the foot of the hill
    private static Journey Hired(int path = 0)
    {
        var game = new Journey();
        var s = game.State;
        game.Told.Write("path", null, path, null);
        s.Party.Purse = Core.Economy.Money.From(20, 0, 0);
        s.CurrentLocation = Ragnit;
        s.Date = s.Date with { Hour = 10 };
        Assert.Equal([378], Offered(game, 0xF2));
        Assert.Null(StoneEntry(game));
        s.PreviousCard = 0xF2;
        Assert.Equal(0xF2, game.Play(378, 0, 0, 3));
        Assert.Equal(("deal", 1), (StoneEntry(game), Value(game, "deal")));
        s.CurrentLocation = Hill;
        return game;
    }

    [Fact]
    public void The_keeper_at_Kernave_sends_a_friend_to_Rambynas()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        game.Told.Write("met", null, 1, null);
        game.Told.Write("thanked", null, 1, null);
        game.Told.Write("fate", null, 1, null);
        s.CurrentLocation = Kernave;
        var screen = new Choices(Leave);
        game.Play(366, 0, screen);
        Assert.Equal(OptionState.Hidden, screen.Offered[Rambynas]);

        game.Told.Write("path", null, 1, null);
        Assert.Equal(12, game.Play(366, 0, Rambynas, Leave));
        Assert.Equal("keeper", StoneEntry(game));
        // the weaver knows of the party; the commander can be spoken to without taking his work
        s.CurrentLocation = Hill;
        Assert.Equal(12, game.Play(377, 0, Down));
        Assert.Equal(1, Value(game, "weaver"));
        s.CurrentLocation = Ragnit;
        game.Play(378, 0, 2, RouteBook, 0, Border, 0);
        Assert.Equal((3, 0, "border"), (Value(game, "stone"), Value(game, "deal"), StoneEntry(game)));

        // the grove that was cut down sends its friends too
        var other = new Journey();
        other.Told.Write("path", null, 1, null);
        other.Told.Write("fate", null, 2, null);
        other.State.CurrentLocation = Kernave;
        Assert.Equal(12, other.Play(366, 0, 0));
        Assert.Equal("keeper", StoneEntry(other));
    }

    [Theory]
    [InlineData(0, false, 10)]
    [InlineData(2, false, 15)]
    [InlineData(0, true, 10)]
    public void The_stone_is_broken_and_the_one_who_struck_it_carries_the_wound(int path, bool potions, int florins)
    {
        if (Files is null)
        {
            return;
        }
        var game = Hired(path);
        var s = game.State;
        var today = ModStates.DayNumber(s.Date);
        game.Told.Write("standing", null, 10, null);
        foreach (var member in s.Party.Slots)
        {
            (member[Attribute.Strength], member[Skill.Artifice]) = (20, 10);
        }
        var striker = s.Party.Slots[2];
        (striker.AttributeMaximums[(int)Attribute.Strength], striker[Attribute.Strength], striker[Skill.Artifice]) = (40, 40, 60);
        if (potions)
        {
            Inventory.AddMany(s, 1, 102, 2);
        }
        // a friend of the Church waits a day for the weaver
        game.Play(377, 0, path == 2 ? [0, 0, Strike, potions ? 0 : 1] : [0, Strike, potions ? 0 : 1]);
        Assert.Equal((1, 2, "broken"), (Value(game, "stone"), game.Standing, StoneEntry(game)));
        Assert.Equal((path == 2 ? 1 : 0) + (potions ? 0 : 3), ModStates.DayNumber(s.Date) - today);
        Assert.Equal(1, Inventory.Count(s, 2, game.Code("item", "old-faith:splinter")));
        Assert.Equal(0, Inventory.Count(s, 1, 102));
        Assert.True(striker[Attribute.Strength] <= 36);

        s.CurrentLocation = Ragnit;
        var before = s.Party.Purse.TotalPfennigs;
        game.Play(378, 0);
        game.Play(378, 0);
        Assert.Equal((florins * 240L, "wages"), (s.Party.Purse.TotalPfennigs - before, StoneEntry(game)));

        // the wound opens twice within the month and then no more; the men from Koenigsberg are not sent for
        for (var time = 1; time <= 2; time++)
        {
            Assert.False(AxesDue(game));
            Core.Rules.TimePassage.AdvanceDays(s, 12);
            Assert.True(AxesDue(game));
            striker[Attribute.Strength] = 40;
            var others = s.Party.Slots[0][Attribute.Strength];
            game.Play(380, 0);
            Assert.True(striker[Attribute.Strength] <= 36);
            Assert.Equal((others, time), (s.Party.Slots[0][Attribute.Strength], Value(game, "wounds")));
        }
        Core.Rules.TimePassage.AdvanceDays(s, 60);
        Assert.False(AxesDue(game));
        s.CurrentLocation = Hill;
        var slid = new Choices();
        Assert.Equal(12, game.Play(377, 0, slid));
        Assert.Equal(0, slid.Taken);
    }

    [Fact]
    public void Who_digs_under_the_stone_greets_the_woman_first()
    {
        if (Files is null)
        {
            return;
        }
        var game = Hired();
        var s = game.State;
        // heard; then the water, for one who takes no notice; then the coins
        Assert.Equal(12, game.Play(377, 99, 0, Dig, 0));
        Assert.Equal(12, game.Play(377, 0, Dig, Down));
        Core.Rules.TimePassage.AdvanceDays(s, 3);
        game.Play(377, 0, Dig, 0, 1);
        Assert.Equal((0, 0), (Value(game, "heardUs"), Value(game, "dug")));
        var before = s.Party.Purse.TotalPfennigs;
        game.Play(377, 0, Dig, 0, 0, 0, 1);
        Assert.Equal((1, 1, 96L, "dug", 5), (Value(game, "dug"), Value(game, "coins"), s.Party.Purse.TotalPfennigs - before, StoneEntry(game), s.Date.Hour));

        // told that there is nothing, the commander loses interest; the weaver wants the coins back first
        s.CurrentLocation = Ragnit;
        game.Play(378, 0, NothingThere);
        Assert.Equal((2, "empty"), (Value(game, "stone"), StoneEntry(game)));
        s.CurrentLocation = Hill;
        game.Play(377, 0, 0, Down);
        Assert.Equal((0, 6, before), (Value(game, "coins"), game.Standing, s.Party.Purse.TotalPfennigs));
        Assert.False(AxesDue(game));
    }

    [Theory]
    [InlineData(0, 95, 1)]
    [InlineData(3, 45, 1)]
    [InlineData(3, 45, 0)]
    public void The_border_is_easier_to_argue_for_those_who_struck_the_bargain(int path, int roll, int oak)
    {
        if (Files is null)
        {
            return;
        }
        var game = Hired(path);
        var s = game.State;
        s.CurrentLocation = Ragnit;
        foreach (var member in s.Party.Slots)
        {
            (member[Attribute.Charisma], member[Skill.SpeakCommon]) = (20, 20);
        }
        game.Play(378, 0, RouteBook, 0, 3);
        Assert.Equal(1, Value(game, "routes"));
        var won = path == 3 && oak == 1;
        game.Play(378, roll, Border, path == 3 ? oak : 0);
        Assert.Equal((won ? 3 : 0, won ? 0 : 1), (Value(game, "stone"), Value(game, "tired")));
    }

    [Theory]
    [InlineData(new[] { 0 }, 0, 4, "sat")]
    [InlineData(new[] { 0, Down }, 99, 0, "deal")]
    [InlineData(new[] { 1, 0 }, 0, 4, "sat")]
    [InlineData(new[] { 1, 2 }, 0, 5, "late")]
    public void The_villages_are_called_a_few_at_a_time_or_all_at_once(int[] choices, int roll, int stone, string entry)
    {
        if (Files is null)
        {
            return;
        }
        var game = Hired();
        Assert.Equal(12, game.Play(377, roll, [0, Villages, .. choices]));
        Assert.Equal((stone, entry), (Value(game, "stone"), StoneEntry(game)));
    }

    [Fact]
    public void The_water_on_the_stone_heals_once_a_month()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var (s, hurt) = (game.State, game.State.Party.Slots[1]);
        s.CurrentLocation = Hill;
        Assert.Equal(game.Mods.Cards.NumberOf("old-faith", 377), Arrival(game, Hill));
        // nobody is hurt: the water is not used up
        game.Play(377, 0, 0, WashWounds, Down);
        Assert.Equal(0, Value(game, "water"));
        for (var time = 0; time < 2; time++)
        {
            hurt[Attribute.Endurance] = 5;
            game.Play(377, 0, WashWounds, Down);
            Assert.Equal(time == 0 ? hurt.AttributeMaximums[(int)Attribute.Endurance] : 5, hurt[Attribute.Endurance]);
        }
        // without the quest nothing is done to the stone
        var screen = new Choices(Down);
        game.Play(377, 0, screen);
        Assert.Equal(3, screen.Offered.Count(o => o != OptionState.Hidden));
    }

    [Fact]
    public void Other_men_break_the_stone_in_twenty_one_days()
    {
        if (Files is null)
        {
            return;
        }
        var game = Hired();
        Core.Rules.TimePassage.AdvanceDays(game.State, 20);
        Assert.False(AxesDue(game));
        Core.Rules.TimePassage.AdvanceDays(game.State, 1);
        Assert.True(AxesDue(game));
        game.Play(379, 0);
        Assert.Equal((5, "late", false), (Value(game, "stone"), StoneEntry(game), AxesDue(game)));

        // the castle is finished: the commander asks nobody any more
        var late = new Journey();
        late.State.CurrentLocation = Ragnit;
        late.State.Date = late.State.Date with { Year = 1410, Hour = 10 };
        Assert.Empty(Offered(late, 0xF2));
    }

    private static readonly int Kukaveitis = Lithuania.NumberOf("kukaveitis")!.Value, Maisiagala = Lithuania.NumberOf("maisiagala")!.Value;

    private const string BlackSword = "old-faith:sword";

    private static string? AshesEntry(Journey game) => ModStates.Of(game.State, "old-faith").Quests.GetValueOrDefault("ashes")?.Entry;

    private static int Swords(Journey game) => Enumerable.Range(0, 5).Sum(m => game.State.Party.OccupiedSlot(m) is null ? 0 : Inventory.Count(game.State, m, game.Code("item", BlackSword)));

    // the sword is bought in Vilnius, the groom is won, and the diggers have been met: followed (0), talked to (1) or neither (none)
    private static Journey Diggers(int path = 0, int? way = 1)
    {
        var game = new Journey();
        var s = game.State;
        game.Told.Write("path", null, path, null);
        s.Party.Purse = Core.Economy.Money.From(20, 0, 0);
        s.Date = s.Date with { Hour = 10 };
        s.CurrentLocation = Vilnius;
        Assert.Contains(381, Offered(game, 0x15));
        s.PreviousCard = 0x15;
        Assert.Equal(0x15, game.Play(381, 0, 1));
        Assert.Equal(("market", 1, 18 * 240L), (AshesEntry(game), Swords(game), s.Party.Purse.TotalPfennigs));
        Assert.DoesNotContain(381, Offered(game, 0x15));
        s.CurrentLocation = Maisiagala;
        Assert.Contains(384, Offered(game, 0x85));
        game.Play(384, 0, path == 1 ? [] : [0]);
        Assert.Equal(1, Value(game, "groom"));
        s.CurrentLocation = Kukaveitis;
        Assert.Equal(game.Mods.Cards.NumberOf("old-faith", 385), Arrival(game, Kukaveitis));
        if (way is { } chosen)
        {
            Assert.Equal(12, game.Play(385, 0, 0, chosen));
            Assert.Equal((1, chosen, "door"), (Value(game, "led"), Value(game, "witness"), AshesEntry(game)));
            s.CurrentLocation = Vilnius;
            s.Date = s.Date with { Hour = 10 };
            Assert.Contains(386, Offered(game, 0x23));
            Assert.Equal([387], Offered(game, 0x1B));
        }
        return game;
    }

    [Theory]
    [InlineData(2, 382, 0x13, "priest")]
    [InlineData(3, 383, 0x1B, "clerk")]
    public void The_paths_have_their_own_ways_to_the_grove(int path, int card, int menu, string entry)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        var s = game.State;
        (s.CurrentLocation, s.Date) = (Vilnius, s.Date with { Hour = 10 });
        Assert.DoesNotContain(card, Offered(game, menu));
        game.Told.Write("path", null, path, null);
        // not before the women's quest is wound up: Jerome has paid, or the keeper has been seen again
        Assert.DoesNotContain(card, Offered(game, menu));
        game.Told.Write(path == 2 ? "paid" : "thanked", null, 1, null);
        Assert.Contains(card, Offered(game, menu));
        game.Play(card, 0, 0);
        Assert.Equal((entry, 1, 1), (AshesEntry(game), Value(game, "sword"), Swords(game)));
        Assert.DoesNotContain(card, Offered(game, menu));
        Assert.DoesNotContain(381, Offered(game, 0x15));
        // the groom does not speak of the Grand Duke to one who stood by the axes
        s.CurrentLocation = Maisiagala;
        var screen = new Choices(2);
        game.Play(384, 0, screen);
        Assert.Equal(path == 2 ? OptionState.Hidden : OptionState.Enabled, screen.Offered[1]);
    }

    [Fact]
    public void The_grove_is_the_games_own_altar_before_the_quest_and_the_groom_knows_the_nights()
    {
        if (Files is null)
        {
            return;
        }
        Assert.Null(Arrival(new Journey(), Kukaveitis));
        var game = Diggers(path: 1, way: null);
        Assert.Equal(Altar, game.Play(385, 0, 1));
        // without the groom they may not come
        game.Told.Write("groom", null, 0, null);
        Assert.Equal(12, game.Play(385, 99, 0));
        Assert.Equal((0, 5), (Value(game, "led"), game.State.Date.Hour));
        // heard, they stay away for three days
        game.Told.Write("groom", null, 1, null);
        game.Play(385, 99, 0, 0);
        Assert.Equal((0, 1), (Value(game, "led"), Value(game, "scared")));
    }

    [Theory]
    [InlineData(0, 0, 30, false)]
    [InlineData(0, 1, 30, true)]
    [InlineData(2, 0, 30, true)]
    public void Albrecht_is_exposed_sooner_with_a_word_to_go_with_the_sword(int path, int way, int roll, bool exposed)
    {
        if (Files is null)
        {
            return;
        }
        var game = Diggers(path, way);
        foreach (var member in game.State.Party.Slots)
        {
            (member[Attribute.Charisma], member[Skill.SpeakCommon]) = (20, 20);
        }
        game.Play(387, roll, 0, way == 1 || path == 2 ? 1 : 0);
        Assert.Equal((exposed ? 1 : 0, exposed ? 0 : 1, exposed ? 0 : 1), (Value(game, "ashes"), Swords(game), Value(game, "dukeTired")));
        Assert.Equal(exposed ? "exposed" : "door", AshesEntry(game));
        Core.Rules.TimePassage.AdvanceDays(game.State, 41);
        Assert.Equal(!exposed, AxesDue(game));
    }

    [Fact]
    public void Who_takes_a_share_is_visited_three_times()
    {
        if (Files is null)
        {
            return;
        }
        var game = Diggers();
        var s = game.State;
        var virtue = game.Leader[Skill.Virtue];
        var purse = s.Party.Purse.TotalPfennigs;
        game.Play(386, 0, 0);
        Assert.Equal((2, "share", 8 * 240L, 2), (Value(game, "ashes"), AshesEntry(game), s.Party.Purse.TotalPfennigs - purse, Swords(game)));
        Assert.Equal(Math.Max(0, virtue - 2), game.Leader[Skill.Virtue]);

        // sold or thrown away: he comes all the same
        for (var member = 0; member < 4; member++)
        {
            while (Inventory.Count(s, member, game.Code("item", BlackSword)) > 0)
            {
                Inventory.Take(s, member, game.Code("item", BlackSword));
            }
        }
        Assert.Equal(0, Swords(game));
        for (var night = 0; night < 3; night++)
        {
            Assert.False(AxesDue(game));
            Core.Rules.TimePassage.AdvanceDays(s, 7);
            Assert.True(AxesDue(game));
            foreach (var member in s.Party.Slots)
            {
                (member[Attribute.Strength], member[Attribute.Endurance]) = (20, 20);
            }
            var screen = new Choices(2);
            game.Play(388, 0, screen);
            Assert.Equal((night == 2 ? 16 : 20, night == 0 ? 20 : 14), (game.Leader[Attribute.Strength], game.Leader[Attribute.Endurance]));
            if (night == 2)
            {
                Assert.Equal([OptionState.Hidden, OptionState.Hidden, OptionState.Enabled], screen.Offered);
            }
        }
        Assert.Equal((0, 0), (Value(game, "keeps"), Value(game, "nights")));
        Core.Rules.TimePassage.AdvanceDays(s, 30);
        Assert.False(AxesDue(game));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_sword_given_back_ends_it(bool atTheGrove)
    {
        if (Files is null)
        {
            return;
        }
        var game = Diggers();
        var s = game.State;
        game.Play(386, 0, 0);
        Inventory.Take(s, s.Party.LeaderIndex, game.Code("item", BlackSword));
        if (atTheGrove)
        {
            s.CurrentLocation = Kukaveitis;
            Assert.Equal(12, game.Play(385, 0, 0));
        }
        else
        {
            game.Told.Write("nights", null, 2, null);
            game.Play(388, 0, 1);
        }
        Assert.Equal((0, 0, 0), (Value(game, "keeps"), Value(game, "nights"), Swords(game)));
        Core.Rules.TimePassage.AdvanceDays(s, 30);
        Assert.False(AxesDue(game));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void What_lay_in_the_cellar_goes_back_into_the_ground(int way)
    {
        if (Files is null)
        {
            return;
        }
        var game = Diggers();
        var s = game.State;
        Assert.Equal(way == 1 ? 0x15 : 10, game.Play(386, 0, way));
        Assert.Equal((1, "goods"), (Value(game, "goods"), AshesEntry(game)));
        // Albrecht's cellar is empty now, and the grove wants more than the sword
        var empty = new Choices();
        game.Play(386, 0, empty);
        Assert.Equal(0, empty.Taken);
        s.CurrentLocation = Maisiagala;
        var before = game.Standing;
        game.Play(384, 0, 0);
        Assert.Equal((3, before + 6, "buried", 0, 0), (Value(game, "ashes"), game.Standing, AshesEntry(game), Swords(game), Value(game, "keeps")));
        Core.Rules.TimePassage.AdvanceDays(s, 60);
        Assert.False(AxesDue(game));
        var after = new Choices();
        game.Play(384, 0, after);
        Assert.Equal(0, after.Taken);
    }

    [Theory]
    [InlineData(0, 45, 0)]
    [InlineData(3, 45, 1)]
    public void Vytautas_is_given_the_goods_and_may_pay_for_the_roof(int path, int roll, int roof)
    {
        if (Files is null)
        {
            return;
        }
        var game = Diggers(path);
        var s = game.State;
        game.Leader[Attribute.Charisma] = 15;
        game.Play(386, 0, 1);
        var purse = s.Party.Purse.TotalPfennigs;
        game.Play(387, roll, 1, path == 3 ? 0 : 1);
        Assert.Equal((4, roof, 5 * 240L, "given"), (Value(game, "ashes"), Value(game, "roof"), s.Party.Purse.TotalPfennigs - purse, AshesEntry(game)));
        Assert.Equal((0, 0), (Swords(game), Value(game, "keeps")));
        Assert.Empty(Offered(game, 0x1B));
        Assert.Contains(386, Offered(game, 0x23));
    }

    [Fact]
    public void Goods_that_are_kept_are_fetched_and_a_quest_left_alone_ends_in_forty_days()
    {
        if (Files is null)
        {
            return;
        }
        var kept = Diggers();
        kept.Play(386, 0, 1);
        kept.Told.Write("nights", null, 2, null);
        kept.Play(388, 0, 0);
        Assert.Equal((5, 0, "taken"), (Value(kept, "ashes"), Value(kept, "goods"), AshesEntry(kept)));

        var left = Diggers();
        Core.Rules.TimePassage.AdvanceDays(left.State, 40);
        Assert.True(AxesDue(left));
        left.Play(389, 0);
        Assert.Equal((5, 1, "late"), (Value(left, "ashes"), Value(left, "keeps"), AshesEntry(left)));
        Assert.False(AxesDue(left));
        Core.Rules.TimePassage.AdvanceDays(left.State, 7);
        Assert.True(AxesDue(left));
    }

    // a story marks a game only once the party has met it: before that the files are those of a game without stories
    [Fact]
    public void A_saved_game_knows_of_a_story_once_the_party_has_been_on_the_map()
    {
        if (Files is null)
        {
            return;
        }
        var folder = Directory.CreateTempSubdirectory("stories");
        try
        {
            var home = new Journey(abroad: false);
            var saves = Saves(home);
            saves.Save(home.State, "home", true, true);
            new SaveFolder(folder.FullName).Save(home.State, "home", true, true);
            Assert.Empty(folder.GetFiles("*.JSON"));
            Assert.Equal(File.ReadAllBytes(Path.Combine(folder.FullName, "DKSAVE0.SAV")), File.ReadAllBytes(Path.Combine(folder.FullName, "DKSAVE1.SAV")));

            var game = Ready(Wax);
            game.State.CurrentCard = game.Mods.Cards.NumberOf("old-faith", 366)!.Value;
            saves = Saves(game);
            var name = saves.Save(game.State, "abroad", true, true);
            var loaded = saves.Load(name, game.World);
            Assert.Empty(loaded.Mods.MissingMods);
            Assert.Equal(game.State.CurrentCard, loaded.State.CurrentCard);
            game.State = loaded.State;
            Assert.Equal((16, 1, true), (game.Standing, game.Carried(Wax), game.Knows));

            // without the stories' folder: the game's own altar, and the player is told
            var without = new SaveFolder(folder.FullName).Load(name, game.World);
            Assert.Equal(Altar, without.State.CurrentCard);
            Assert.Contains("old-faith", without.Mods.MissingMods.Select(m => m.Id));
        }
        finally
        {
            folder.Delete(recursive: true);
        }

        SaveFolder Saves(Journey game) => new(folder.FullName) { Mods = DarklandsGame.SaveModsOf(game.Mods, GameData.For(game.Files_)) };
    }
}
