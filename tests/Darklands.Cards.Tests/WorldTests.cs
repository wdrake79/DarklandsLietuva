using System.Buffers.Binary;
using Darklands.Cards.Scripts;
using Darklands.Content;
using Darklands.Content.Formats.Maps;
using Darklands.Content.Worlds;
using Darklands.Core;
using Darklands.Core.Events;
using Darklands.Core.Rules;
using Darklands.Core.World;
using Darklands.Core.Worlds;
using Darklands.Persistence;
using Darklands.Simulation;
using Darklands.Simulation.Overland;

namespace Darklands.Cards.Tests;

/// <summary>
/// The maps of our own (docs/WORLDS.md): what a pack may say, the map around Königsberg as it stands in tests/worlds/prussia, the voyage there
/// and back with what stays and what comes along, the saved game, and that the game's own rules find no empty slot of the smaller map.
/// </summary>
public sealed class WorldTests
{
    private const int Danzig = 39, Koenigsberg = 0;

    private static readonly GameFiles? Files =
        Darklands.Platform.LocalPaths.Get("game", "DARKLANDS_DIR") is { } folder && GameFiles.IsGameFolder(folder) ? new GameFiles(folder) : null;

    private static readonly string Folder = FindFolder();

    private static readonly WorldPack Prussia = WorldPack.Read(Folder);

    private static string FindFolder()
    {
        var at = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(at!.FullName, "tests", "worlds", "prussia")))
        {
            at = at.Parent;
        }
        return Path.Combine(at.FullName, "tests", "worlds", "prussia");
    }

    // files with the shape of the game's and nothing of theirs: each kind of place once, every town and place alike
    private static byte[] MadeUp(string name)
    {
        if (name == "DARKLAND.CTY")
        {
            return [92, .. new byte[92 * 0x26E]];
        }
        var file = new byte[2 + 414 * 0x3A];
        BinaryPrimitives.WriteUInt16LittleEndian(file, 414);
        int[] icons = [.. WorldPack.PlaceKinds.Values];
        for (var i = 92; i < 414; i++)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(file.AsSpan(2 + i * 0x3A), (ushort)icons[(i - 92) % icons.Length]);
        }
        return file;
    }

    // the maps players sail to
    private static string Shipped(string id) => Path.Combine(Folder, "..", "..", "..", "worlds", id);

    private static WorldMapData Map(Func<string, byte[]> game) => WorldMapData.Decode(Prussia.Compile(game)["DARKLAND.MAP"]);

    [Fact]
    public void The_terrain_comes_out_of_the_map_file_as_drawn()
    {
        var map = Map(MadeUp);
        Assert.Equal((Prussia.Width, Prussia.Height), (map.Width, map.Height));
        var rows = File.ReadAllLines(Path.Combine(Folder, "map.txt"));
        Assert.Equal(rows.Sum(r => r.Count(c => c == '~')), Count(Terrain.Ocean));
        Assert.Equal(rows.Sum(r => r.Count(c => c == '=')), Count(Terrain.MajorRiver));
        Assert.Equal(rows.Sum(r => r.Count(c => c == '*')), Count(Terrain.City));

        int Count(int terrain) => Enumerable.Range(0, map.Height).Sum(y => Enumerable.Range(0, map.Width).Count(x => map.ReadTile(x, y) == terrain));
    }

    // the party walks from square to square across a corner, and neither the sea nor a major river lets it pass
    [Theory]
    [InlineData("prussia")]
    [InlineData("lithuania")]
    public void Every_place_can_be_walked_to_from_Koenigsberg(string id)
    {
        var pack = id == "prussia" ? Prussia : WorldPack.Read(Shipped(id));
        var files = pack.Compile(MadeUp);
        var map = WorldMapData.Decode(files["DARKLAND.MAP"]);
        (int X, int Y) Exit(int city)
        {
            var record = files["DARKLAND.CTY"].AsSpan(1 + city * 0x26E);
            return (BinaryPrimitives.ReadUInt16LittleEndian(record[0x46..]), BinaryPrimitives.ReadUInt16LittleEndian(record[0x48..]));
        }
        var seen = new HashSet<(int, int)> { Exit(Koenigsberg) };
        var open = new Queue<(int X, int Y)>(seen);
        while (open.TryDequeue(out var at))
        {
            var shift = at.Y % 2;
            foreach (var (x, y) in new[] { (at.X - 1 + shift, at.Y - 1), (at.X + shift, at.Y - 1), (at.X - 1 + shift, at.Y + 1), (at.X + shift, at.Y + 1) })
            {
                if (x >= 0 && y >= 0 && x < map.Width && y < map.Height && !Terrain.IsDeepWater(map.ReadTile(x, y)) && map.ReadTile(x, y) != Terrain.City && seen.Add((x, y)))
                {
                    open.Enqueue((x, y));
                }
            }
        }
        for (var city = 0; city < Location.CityCount; city++)
        {
            Assert.Contains(Exit(city), seen);
        }
        for (var i = Location.CityCount; i < Location.GameCount; i++)
        {
            var place = LocationRecords.Read(i, files["DARKLAND.LOC"].AsSpan(2 + i * 0x3A, 0x3A));
            Assert.True(place.IsEmptySlot || seen.Contains((place.X, place.Y)), $"{place.Name} at {place.X},{place.Y}");
        }
    }

    // a later map finds a saved place again by its id, so none may be without one (two alike, the pack's own check refuses)
    [Fact]
    public void Every_town_and_place_of_the_eastern_map_has_an_id()
    {
        var pack = WorldPack.Read(Shipped("lithuania"));
        var places = pack.Compile(MadeUp)["DARKLAND.LOC"];
        for (var i = 0; i < Location.GameCount; i++)
        {
            var place = LocationRecords.Read(i, places.AsSpan(2 + i * 0x3A, 0x3A));
            Assert.True(place.IsEmptySlot || pack.IdOf(i).Length > 0, place.Name);
        }
    }

    // a map goes out to an editor of the original's files and comes back
    [Fact]
    public void A_map_painted_by_hand_comes_back_as_its_terrain_file()
    {
        var before = File.ReadAllText(Path.Combine(Folder, "map.txt"));
        var saved = Prussia.Compile(MadeUp)["DARKLAND.MAP"];
        Assert.Equal(before, Prussia.Repainted(saved));

        // every kind of terrain has a letter: a row of each in the sea corner
        var rows = before.TrimEnd('\n').Split('\n');
        rows[0] = "~=-%m_gl.;,:sStTwWrRcCaA+fH".PadRight(Prussia.Width, '~');
        var json = File.ReadAllText(Path.Combine(Folder, "world.json"));
        var painted = string.Join('\n', rows) + "\n";
        Assert.Equal(painted, Prussia.Repainted(WorldPack.Parse(json, painted).Compile(MadeUp)["DARKLAND.MAP"]));

        // a town painted over is refused, and so is a map of another size
        var town = rows.Select(r => r.Replace('*', '.'));
        var flooded = saved.ToArray();
        flooded[3]--;
        Assert.Throws<InvalidDataException>(() => Prussia.Repainted(flooded));
        Assert.Contains("city", Assert.Throws<InvalidDataException>(() => WorldPack.Parse(json, string.Join('\n', town))).Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("\"number\": 1", "\"number\": 0", "number")]
    [InlineData("\"like\": 39", "\"like\": 92", "like")]
    [InlineData("\"kind\": \"dragon-lair\"", "\"kind\": \"cave\"", "dragon-lair")]
    [InlineData("\"kind\": \"mine\"", "\"kind\": \"harbour\"", "harbour")]
    [InlineData("\"homeCity\": 39", "\"homeCity\": 100", "homeCity")]
    [InlineData("\"docks\": [\"memel\"", "\"docks\": [\"riga\"", "riga")]
    [InlineData("\"leader\": \"Bishop of Ermland\"", "\"leader\": \"Vyskupas Žemaitijos\"", "font")]
    public void A_pack_that_cannot_be_played_says_why(string text, string instead, string said)
    {
        var json = File.ReadAllText(Path.Combine(Folder, "world.json"));
        var map = File.ReadAllText(Path.Combine(Folder, "map.txt"));
        Assert.Contains(text, json, StringComparison.Ordinal);
        var problem = Assert.Throws<InvalidDataException>(() => WorldPack.Parse(json.Replace(text, instead, StringComparison.Ordinal), map));
        Assert.Contains(said, problem.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Passages_take_the_lines_the_port_leaves_free()
    {
        var one = new Crossing(39, "a", 0, "A");
        var two = new Crossing(39, "b", 0, "B");
        var worlds = new WorldTravel { Crossings = [one, new(40, "a", 1, "C"), two] };
        Assert.Null(worlds.AtDocks(39, [40, -1, 9, -1], 0));
        Assert.Same(one, worlds.AtDocks(39, [40, -1, 9, -1], 1));
        Assert.Same(two, worlds.AtDocks(39, [40, -1, 9, -1], 3));
        Assert.Null(worlds.AtDocks(39, [-1, -1, -1, -1], 2));
        Assert.Null(worlds.AtDocks(5, [-1, -1, -1, -1], 0));
    }

    // a game in Danzig, and the two maps' data; the view keeps the shared folder as it is
    private sealed class Voyage
    {
        public Voyage(uint seed = 7)
        {
            _view = Files!.ForOneGame();
            Home = GameData.For(_view).World;
            State = NewGame.Quickstart(Home, seed);
            (State.Data, State.CurrentLocation, State.Behaviour) = (Home, Danzig, OriginalBehaviour.Of(RulePreset.Fixed));
            State.Worlds.Crossings = Prussia.FromHome;
        }

        private readonly GameFiles _view;

        public WorldData Home { get; }

        public GameState State { get; }

        public WorldData World => GameData.For(_view).World;

        public void Sail()
        {
            var out_ = State.Worlds.Current == WorldTravel.Home;
            _view.SetWorld(WorldTravel.Home, new Dictionary<string, byte[]>());
            if (out_)
            {
                _view.SetWorld(Prussia.Id, Prussia.Compile(_view.Read));
                WorldRules.Cross(State, 0, Prussia.Id, Prussia.Number, Koenigsberg, World, World.CreateLocations);
            }
            else
            {
                WorldRules.Cross(State, Prussia.Number, WorldTravel.Home, 0, Danzig, World, World.CreateLocations);
            }
        }
    }

    [Fact]
    public void Each_map_keeps_its_own_and_the_party_its_own()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Voyage();
        var s = game.State;
        s.Locations[Danzig].Reputation = 33;
        s.Events.Create(-2, 45, 0x5F, EventKinds.Quest, 1, 0, 0, EventLog.OneYear, 0, 10);
        s.Events.Create(-2, Danzig, 0, EventKinds.MemberTerm, 2, 30, 0, EventLog.OneYear, 0, 0);
        var hired = s.Party.Slots[2];
        var left = hired.Copy();
        (left.Status, left.RosterLocation) = (Core.Characters.CharacterStatus.Empty, Koenigsberg);
        s.Roster.Characters.Add(left);
        s.Party.Purse = Core.Economy.Money.From(120, 0, 0);

        game.Sail();
        Assert.Equal(("Königsberg", 0), (s.Here!.Name, s.Here.Reputation));
        Assert.Equal("Königsberg", game.World.Cities.Find(s.CurrentLocation)!.ShortName);
        Assert.Equal([EventKinds.MemberTerm], s.Events.All().Select(e => e.Event.Kind));
        Assert.Equal(120, s.Party.Purse.Florins);
        // who was left at place 0 of the game's own map, Groningen, does not sit in Königsberg's inn
        Assert.NotEqual(s.CurrentLocation, left.RosterLocation);
        s.Here.Reputation = -20;
        s.Events.Create(-2, 100, 0x5F, EventKinds.Quest, 1, 0, 0, EventLog.OneYear, 0, 11);

        game.Sail();
        Assert.Equal(("Danzig", 33), (s.Here!.Name, s.Here.Reputation));
        Assert.Equal(45, Assert.Single(s.Events.All(), e => e.Event.Kind == EventKinds.Quest).Event.Location);
        Assert.Single(s.Events.All(), e => e.Event.Kind == EventKinds.MemberTerm);
        Assert.Equal(0, left.RosterLocation);

        game.Sail();
        Assert.Equal(-20, s.Here!.Reputation);
        Assert.Equal(100, Assert.Single(s.Events.All(), e => e.Event.Kind == EventKinds.Quest).Event.Location);
    }

    [Fact]
    public void The_docks_at_Danzig_sell_the_passage_and_only_with_a_map()
    {
        if (Files is null)
        {
            return;
        }
        Assert.Equal((Koenigsberg, Prussia.Id), Taken(true) is { } taken ? (taken.ToCity, taken.ToWorld) : default);
        Assert.Null(Taken(false));

        static Crossing? Taken(bool offered)
        {
            for (short day = 0; day < 4; day++)
            {
                var game = new Voyage();
                var s = game.State;
                s.Worlds.Crossings = offered ? s.Worlds.Crossings : [];
                (s.Date, s.CurrentCard, s.PreviousCard) = (s.Date with { Day = day, Hour = 10 }, Docks.CardNumber, 6);
                s.Party.Purse = Core.Economy.Money.From(50, 0, 0);
                // line 3, the one Danzig leaves free; on a day without it (or without the passage at all) another
                var context = new CardContext(s, game.World, new ScriptedScreen(3)) { PersonalNames = CardHarness.PersonalNames };
                new Docks().Run(context);
                if (s.Worlds.Taken is { } crossing)
                {
                    return crossing;
                }
            }
            return null;
        }
    }

    [Fact]
    public void A_game_saved_abroad_loads_with_both_maps_and_not_without_its_file()
    {
        if (Files is null)
        {
            return;
        }
        var folder = Directory.CreateTempSubdirectory("worlds");
        try
        {
            var game = new Voyage();
            var s = game.State;
            s.Locations[Danzig].Reputation = 33;
            s.Events.Create(-2, 45, 0x5F, EventKinds.Quest, 1, 0, 0, EventLog.OneYear, 0, 10);
            var saves = new SaveFolder(folder.FullName);
            var home = saves.Save(s, "home", true, true);
            Assert.Equal(WorldTravel.Home, saves.WorldOf(home));
            Assert.Empty(folder.GetFiles("*.JSON"));

            game.Sail();
            var name = saves.Save(s, "abroad", true, true);
            Assert.Equal(Prussia.Id, saves.WorldOf(name));
            var loaded = saves.Load(name, game.World).State;
            Assert.Equal(Prussia.Id, loaded.Worlds.Current);
            Assert.Equal("Königsberg", loaded.Here!.Name);
            var away = Assert.Single(loaded.Worlds.Away);
            Assert.Equal((WorldTravel.Home, 33, 45), (away.Key, away.Value.Places[Danzig].Reputation, away.Value.Events.Single(e => e.Kind == EventKinds.Quest).Location));
            Assert.Equal(s.Worlds.Away[WorldTravel.Home].Places.Select(LocationRecords.Write), away.Value.Places.Select(LocationRecords.Write));
            Assert.Equal(s.Worlds.Away[WorldTravel.Home].Stores, away.Value.Stores);

            var companion = Assert.Single(folder.GetFiles("*.WORLDS.JSON"));
            var text = File.ReadAllText(companion.FullName);
            File.Delete(companion.FullName);
            Assert.Null(saves.WorldOf(name));
            // a file left from an earlier save of that name is not this game's
            File.WriteAllText(companion.FullName, text.Replace("\"sha256\": \"", "\"sha256\": \"00", StringComparison.Ordinal));
            Assert.Null(saves.WorldOf(name));
            Assert.True(saves.Delete(name, null));
            Assert.Empty(folder.GetFiles("*.WORLDS.JSON"));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    // the game's quests, searches and months on the small map: whatever they choose is a place that is there
    [Fact]
    public void The_games_own_quests_and_months_find_only_places_that_are_there()
    {
        if (Files is null)
        {
            return;
        }
        for (uint seed = 1; seed <= 12; seed++)
        {
            var game = new Voyage(seed);
            game.Sail();
            var s = game.State;
            var map = new WorldMap(WorldMapData.Decode(game.World.WorldMapFile()!), s.Locations);
            Assert.Equal(s.Locations.Count(p => !p.IsCity && !p.IsEmptySlot && p.Icon != 15 && p.ArrivalCard != 0x62), map.IconList.Count);
            for (var city = 0; city < 4; city++)
            {
                (s.CurrentLocation, s.MapPosition) = (city, s.Locations[city].Position);
                foreach (var icon in WorldPack.PlaceKinds.Values.Append(0))
                {
                    var (x, y) = (s.Locations[city].X, s.Locations[city].Y);
                    Assert.Equal(icon, s.Locations[LocationRules.NearestOfType(s, x, y, icon)].Icon);
                    Assert.Equal(icon, s.Locations[LocationRules.FarOfType(s, x, y, icon)].Icon);
                    Assert.True(icon == 0 || s.Locations[LocationRules.RandomOfType(s, icon)].Icon == icon);
                }
                Assert.InRange(LocationRules.NearestCity(s, s.Locations[city].X, s.Locations[city].Y), 0, 3);
            }
            s.CurrentLocation = GameState.Wilderness;
            Assert.InRange(LocationRules.NearestCity(s, 0, 0), 0, 3);
            for (var month = 0; month < 24; month++)
            {
                TimePassage.Advance(s, 30 * 24);
                Assert.All(s.Events.All(), e => Assert.True(e.Event.Location is < 0 or >= Location.GameCount || !s.Locations[e.Event.Location].IsEmptySlot,
                    $"seed {seed}, month {month}: event {e.Event.Kind} at slot {e.Event.Location}"));
            }
        }
    }
}
