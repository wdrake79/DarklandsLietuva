// Makes the test saves of the testers' download (docs/TESTERS.md), all with one strong test party, from the tester's own copy of Darklands.
// The saves themselves can't be passed on: a saved game holds the original's whole list of places. This program holds none of it.
//   Make-test-saves [game folder] [saves folder]
// Without them it takes gameFolder and savesFolder of walpurgis.settings.json beside it, then looks where the game itself looks.
// To change the party, change StrongParty. To add a saved game, add a line to saves.
using Darklands.Content;
using Darklands.Content.Worlds;
using Darklands.Core;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Items;
using Darklands.Core.Rules;
using Darklands.Core.Time;
using Darklands.Core.World;
using Darklands.Core.Worlds;
using Darklands.Persistence;
using Darklands.Platform;
using Darklands.Presentation;
using Darklands.Simulation;
using Darklands.Simulation.Mods;
using Attribute = Darklands.Core.Characters.Attribute;

var problem = 1;
try
{
    problem = Run();
}
catch (Exception e)
{
    Console.WriteLine();
    Console.WriteLine("The saved games could not be made. Please send us these lines:");
    Console.WriteLine(e);
}
if (!Console.IsInputRedirected)
{
    Console.WriteLine();
    Console.Write("Press Enter to close this window.");
    Console.ReadLine();
}
return problem;

int Run()
{
    var here = AppContext.BaseDirectory;
    Console.WriteLine("Darklands Lietuva: making the test saves from your own copy of Darklands.");
    Console.WriteLine();
    if (!Directory.Exists(Path.Combine(here, "worlds", "lithuania")) || !Directory.Exists(Path.Combine(here, "stories")))
    {
        Console.WriteLine("This program must stay in the folder it came in, beside Walpurgis.exe and the folders worlds and stories.");
        Console.WriteLine("If you started it from inside the ZIP file, extract the whole ZIP first.");
        return 1;
    }
    var settings = SettingsFile.Load(Path.Combine(here, "walpurgis.settings.json")).Settings;
    var gameFolder = FindGame(args.Length > 0 ? args[0] : settings.GameFolder);
    if (gameFolder is null)
    {
        return 1;
    }
    var output = args.Length > 1 ? args[1] : settings.SavesFolder ?? Path.Combine(here, "SAVES");
    Console.WriteLine("Your Darklands: " + gameFolder);
    Console.WriteLine("Saved games go to: " + output);
    Console.WriteLine();

    var home = new GameFiles(gameFolder);
    var pack = WorldPack.Read(Path.Combine(here, "worlds", "lithuania"));
    var stories = ModFolders.ReadStories(Path.Combine(here, "stories"));

    // number, name in the list, town (null: on the map at column, row), day, month, year, hour
    (int Number, string Name, string? Town, int X, int Y, int Day, int Month, int Year, int Hour)[] saves =
    [
        (60, "Amber Road", "", 0, 0, 1, 6, 1400, 9),
        (81, "Bone Comes Home", "koenigsberg", 0, 0, 1, 6, 1400, 9),
        (61, "Vilnius: 3 quests", "vilnius", 0, 0, 1, 6, 1400, 9),
        (62, "Seventh Spear", null, 20, 299, 1, 6, 1400, 9),
        (63, "Medeina's Grove", null, 132, 281, 1, 6, 1400, 9),
        (64, "Rambynas Stone", null, 63, 278, 1, 6, 1400, 9),
        (65, "Stolen Sun", "kaunas", 0, 0, 5, 12, 1400, 9),
        (66, "Rising of 1401", "raseiniai", 0, 0, 12, 3, 1401, 9),
        (67, "Last Fire 1", null, 80, 177, 20, 3, 1401, 9),
        (83, "Mercurius", "smolensk", 0, 0, 2, 9, 1401, 9),
        (68, "Fire at Memel", "memel", 0, 0, 13, 5, 1402, 9),
        (82, "Lot of Captive", "varniai", 0, 0, 1, 6, 1402, 9),
        (84, "Song of Swans", null, 112, 368, 10, 5, 1409, 9),
        (69, "Rising of 1409", "raseiniai", 0, 0, 25, 5, 1409, 9),
        (80, "Battle of 1410", null, 19, 478, 12, 7, 1410, 9),
        (70, "Last Fire 3", null, 99, 236, 2, 11, 1413, 9),
        (71, "Sixty Names 1", "raseiniai", 0, 0, 1, 5, 1418, 9),
        (72, "Sixty Names 2", "varniai", 0, 0, 23, 6, 1418, 15),
        (73, "Sixty Names 3", "raseiniai", 0, 0, 31, 8, 1418, 15),
        (74, "Explore: Krakow", "krakow", 0, 0, 1, 6, 1400, 9),
        (75, "Explore: Lwow", "lwow", 0, 0, 1, 6, 1400, 9),
        (76, "Explore: Kiev", "kiev", 0, 0, 1, 6, 1400, 9),
        (77, "Explore: Smolensk", "smolensk", 0, 0, 1, 6, 1400, 9),
        (78, "Explore: Polotsk", "polotsk", 0, 0, 1, 6, 1400, 9),
        (79, "Explore: Warsaw", "warsaw", 0, 0, 1, 6, 1400, 9),
    ];

    Directory.CreateDirectory(output);
    var made = 0;
    // the stories' loading says a line for each card; the game writes them to its log, here nobody needs them
    List<string> modLog = [];
    // the last first: the game lists the newest at the top, so the list comes out in the order above
    foreach (var save in saves.Reverse())
    {
        if (Directory.GetFiles(output, $"DKSAVE{save.Number}.*").Length > 0)
        {
            Console.WriteLine($"  {save.Name}: there already, left as it is");
            continue;
        }
        var view = home.ForOneGame();
        var mods = ModSet.Load([], modLog.Add, game: GameData.For(view), worlds: [pack], stories: stories);
        GameData.Use(view, mods.Records);
        var state = StartInDanzig(GameData.For(view).World);
        state.Behaviour = OriginalBehaviour.Of(RulePreset.Fixed); // the rules the save records; without this line it records "Faithful"
        StrongParty(state);
        state.Date = new GameDate((short)save.Hour, (short)save.Day, (short)(save.Month - 1), (short)save.Year);
        if (save.Town != "")
        {
            view.SetWorld(pack.Id, pack.Compile(view.Read));
            var world = GameData.For(view).World;
            var town = pack.NumberOf(save.Town ?? "vilnius")!.Value;
            WorldRules.Cross(state, 0, pack.Id, pack.Number, town, world, world.CreateLocations);
            // the town's main street
            (state.CurrentCard, state.PreviousCard, state.SavedCard, state.SavedCard2) = (6, 6, 6, 6);
            if (save.Town is null)
            {
                state.CurrentLocation = GameState.Wilderness;
                // the map stands the party one row south of the point it leaves from
                state.MapPosition = new MapPosition(save.X, save.Y - 1);
                state.CurrentCard = CardDispatcher.OverlandMap;
            }
        }
        // a new map has no witches' sabbat date before the first of the next month (the talking rabbit's "January 0")
        Quests.StartSabbat(state);
        // the folder numbers a save itself: made alone in a folder of its own, then moved under our number
        var one = Path.Combine(output, "making-test-saves");
        var folder = new SaveFolder(one) { Mods = DarklandsGame.SaveModsOf(mods, GameData.For(view)), RecordRules = true };
        folder.Save(state, save.Name, music: true, soundEffects: true);
        foreach (var file in Directory.GetFiles(one))
        {
            File.Move(file, Path.Combine(output, Path.GetFileName(file).ToUpperInvariant().Replace("DKSAVE0", $"DKSAVE{save.Number}", StringComparison.Ordinal)));
        }
        Directory.Delete(one);
        Console.WriteLine($"  {save.Name}");
        made++;
    }
    Console.WriteLine();
    Console.WriteLine(made == 0 ? "Nothing to do: they are all there." : $"Done: {made} saved games. Start Walpurgis, press Play, and choose \"The Story Continues\".");
    return 0;
}

// the game's folder: the one named, else where the game itself looks, else the one the player types or drags into the window
static string? FindGame(string? named)
{
    if (GameFolderSearch.GameFolderIn(named, GameFiles.IsGameFolder) is { } given)
    {
        return given;
    }
    if (GameFolderSearch.Find(GameFolderSearch.Candidates(AppContext.BaseDirectory), GameFiles.IsGameFolder) is { } found)
    {
        return found.Folder;
    }
    Console.WriteLine("Your copy of Darklands was not found by itself.");
    while (!Console.IsInputRedirected)
    {
        Console.WriteLine("Drag its folder (the one with DARKLAND.EXE) into this window and press Enter, or just press Enter to stop:");
        var typed = Console.ReadLine()?.Trim().Trim('"');
        if (string.IsNullOrEmpty(typed))
        {
            return null;
        }
        if (GameFolderSearch.GameFolderIn(typed, GameFiles.IsGameFolder) is { } there)
        {
            return there;
        }
        Console.WriteLine("There is no DARKLAND.EXE in " + typed);
    }
    return null;
}

// a new game, moved to the church in Danzig, where The Amber Road begins
static GameState StartInDanzig(WorldData world)
{
    const int Danzig = 39;
    const int Church = 0x34;
    var state = NewGame.Quickstart(world, seed: 1);
    state.Data = world;
    state.CurrentLocation = Danzig;
    state.City = world.LoadCity(Danzig);
    state.MapPosition = new MapPosition(state.Locations[Danzig].X, state.Locations[Danzig].Y);
    (state.CurrentCard, state.PreviousCard, state.SavedCard, state.SavedCard2) = (Church, Church, Church, Church);
    return state;
}

// Four people of 25 to 27, better than the character generator makes them: every weapon and piece of armour of quality 45.
static void StrongParty(GameState s)
{
    var figures = s.Party.Slots.Take(4).ToList();
    const int Quality = 45;
    // attributes: Endurance, Strength, Agility, Perception, Intelligence, Charisma, Divine Favor
    // skills: edged, impact, flail, polearm, thrown, bow, missile; alchemy, religion, virtue; common, Latin, read; healing, artifice, stealth, streetwise, riding, woodwise
    Make(0, "Ruta of Danzig", "Ruta", 26, [55, 50, 50, 45, 45, 50, 99],
        [80, 40, 40, 50, 60, 75, 40, 20, 50, 60, 80, 50, 50, 40, 50, 60, 65, 70, 60],
        weapon: 3, missile: 27, shield: 55);
    Make(1, "Martin the Smith", "Martin", 27, [60, 60, 45, 45, 35, 40, 99],
        [80, 80, 50, 60, 60, 40, 75, 15, 40, 55, 55, 20, 30, 45, 70, 55, 55, 60, 75],
        weapon: 2, missile: 30, shield: null);
    Make(2, "Jonas the Alchemist", "Jonas", 25, [50, 45, 50, 45, 60, 40, 99],
        [50, 75, 40, 40, 80, 40, 75, 80, 45, 55, 55, 60, 75, 60, 75, 55, 60, 50, 50],
        weapon: 13, missile: 30, shield: 55);
    Make(3, "Brother Albert", "Albert", 27, [55, 50, 45, 45, 50, 50, 99],
        [40, 75, 80, 40, 40, 40, 75, 25, 80, 85, 65, 75, 75, 80, 45, 55, 45, 50, 50],
        weapon: 17, missile: 30, shield: 55);

    // potions of quality 45; 102 Thunderbolt can also break the stone at Rambynas, 64 lockpicks open the castle at Königsberg
    Give(2, 45, (95, 4), (96, 6), (100, 4), (102, 6), (103, 4), (104, 3), (106, 3), (107, 4), (109, 4), (115, 6));
    Give(0, 45, (115, 3), (109, 1), (102, 2));
    Give(1, 45, (115, 3), (109, 1), (102, 2));
    Give(3, 45, (115, 3), (109, 1), (102, 2));
    Give(0, 35, (64, 2), (59, 2), (63, 1), (61, 1), (57, 6), (13, 1));
    Give(1, 35, (13, 1), (12, 1));
    s.Party.Slots[2].Formulas.UnionWith([0, 3, 15, 21, 24, 36, 42, 60]);
    // healing, travel, battle, speech, stealth: names in the saints list of DARKLAND.LST
    s.Party.Slots[3].Saints.UnionWith([3, 9, 13, 16, 22, 23, 26, 27, 35, 41, 45, 46, 47, 50, 54, 55, 73, 80, 88, 93, 96, 103, 104, 108, 110, 111, 117, 123, 125, 128, 129]);
    s.Party.Slots[0].Saints.UnionWith([22, 55, 96]);
    s.Party.Slots[1].Saints.UnionWith([22, 47]);
    s.Party.Purse = Money.From(60, 10, 0);
    s.Party.Fame = Math.Max(s.Party.Fame, 40);
    s.Party.LeaderIndex = 0;
    s.Roster.Reset(s.Party);
    for (var i = 0; i < 4; i++)
    {
        Inventory.EquipmentWeight(s, i);
    }

    void Give(int who, int quality, params (int Code, int Count)[] items)
    {
        foreach (var (code, count) in items)
        {
            Inventory.AddStack(s, who, new ItemStack(code, s.Item(code).Type, quality, count, 0));
        }
    }

    void Make(int who, string name, string shortName, int age, int[] attributes, int[] skills, int weapon, int missile, int? shield)
    {
        var m = figures[who];
        (m.Name, m.ShortName, m.Age, m.Status) = (name, shortName, age, CharacterStatus.Able);
        attributes.CopyTo(m.Attributes, 0);
        attributes.CopyTo(m.AttributeMaximums, 0);
        skills.CopyTo(m.Skills, 0);
        m.Pack.Clear();
        EquippedItem On(int code)
        {
            Inventory.AddStack(s, who, new ItemStack(code, s.Item(code).Type, Quality, 1, 0));
            return new(s.Item(code).Type, Quality);
        }
        // plate armour, body and limbs
        (m.VitalArmor, m.LimbArmor) = (On(44), On(53));
        (m.Weapon, m.MissileWeapon) = (On(weapon), On(missile));
        m.Shield = shield is { } code ? On(code) : EquippedItem.None;
        Give(who, 45, (missile is 26 or 27 or 28 ? 33 : 34, 40));
        // a fast horse each
        Give(who, 40, (68, 1));
    }
}
