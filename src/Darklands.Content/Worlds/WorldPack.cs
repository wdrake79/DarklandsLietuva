using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using Darklands.Content.Formats.World;
using Darklands.Core;
using Darklands.Core.World;
using Darklands.Core.Worlds;

namespace Darklands.Content.Worlds;

/// <summary>
/// A map of our own (docs/WORLDS.md): a folder with <c>world.json</c> (its cities, places and sea passages) and a text file with its
/// terrain. It holds nothing of the original game: what a city or a place does is taken from one of the player's own copy that it is
/// <c>like</c>, when the map is compiled into the four files the engine reads (<see cref="Compile"/>).
/// </summary>
// Not in the original: Darklands Lietuva's maps.
public sealed class WorldPack
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true, UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
    };

    /// <summary>The names of a city's record in the file's order, from byte 0x6E (the third is nowhere shown).</summary>
    private static readonly string[] CityNames =
        ["leader", "ruler", "", "square", "townHall", "fortress", "cathedral", "church", "market", "mint", "slum", "barracks", "pawnshop", "monastery", "inn", "university"];

    /// <summary>The letters of the terrain file.</summary>
    private static readonly Dictionary<char, byte> Letters = new()
    {
        ['~'] = Terrain.Ocean, ['='] = Terrain.MajorRiver, ['-'] = Terrain.MinorRiver, ['%'] = Terrain.Marsh, ['m'] = Terrain.TidalMarsh,
        ['_'] = Terrain.Plains, ['g'] = Terrain.Geest, ['l'] = Terrain.LightGeest, ['.'] = 8, [';'] = 9, [','] = 10, [':'] = 11,
        ['s'] = 12, ['S'] = 13, ['t'] = 14, ['T'] = 15, ['w'] = 16, ['W'] = 17, ['r'] = 18, ['R'] = 19, ['c'] = 20, ['C'] = 21,
        ['a'] = 22, ['A'] = 23, ['+'] = Terrain.Road, ['f'] = Terrain.Ford, ['H'] = Terrain.Bridge, ['*'] = Terrain.City,
    };

    /// <summary>The kinds of place that are not cities, by their word, with their icon (the original's numbers).</summary>
    public static readonly IReadOnlyDictionary<string, int> PlaceKinds = new Dictionary<string, int>
    {
        ["castle"] = 1, ["robber-castle"] = 2, ["monastery"] = 3, ["devils-stone"] = 4, ["cave"] = 5, ["mine"] = 6, ["village"] = 8, ["tomb"] = 13,
        ["dragon-lair"] = 15, ["spring"] = 16, ["lake"] = 17, ["shrine"] = 18, ["hermit-cave"] = 19, ["pagan-altar"] = 20, ["sabbat-site"] = 21,
    };

    // a kind of place the game's own quests look for: a map without one would have them pick no place at all
    private static readonly string[] NeededKinds = [.. PlaceKinds.Keys];

    private readonly WorldFile _file;
    private readonly string[] _rows;

    private WorldPack(WorldFile file, string[] rows)
    {
        _file = file;
        _rows = rows;
    }

    /// <summary>The pack's id, which saved games name.</summary>
    public string Id => _file.Id;

    /// <summary>The pack's number, 1 to <see cref="WorldRules.MostWorlds"/>, which saved games hold: it never changes.</summary>
    public int Number => _file.Number;

    public string Name => _file.Name;

    public int Width => _rows[0].Length;

    public int Height => _rows.Length;

    /// <summary>The passages that leave the game's own map for this one.</summary>
    public IReadOnlyList<Crossing> FromHome => [.. _file.Crossings.Select(c => new Crossing(c.HomeCity, Id, CityNumber(c.City), CityOf(c.City).Name))];

    /// <summary>The passages that leave this map for the game's own; the names of the ports are <paramref name="home"/>'s.</summary>
    public IReadOnlyList<Crossing> ToHome(Func<int, string> home)
    {
        ArgumentNullException.ThrowIfNull(home);
        return [.. _file.Crossings.Select(c => new Crossing(CityNumber(c.City), WorldTravel.Home, c.HomeCity, home(c.HomeCity)))];
    }

    /// <summary>Reads the packs of <paramref name="folder"/>, one in each of its folders; none when it does not exist. A bad one is left out, <paramref name="log"/> says why.</summary>
    public static IReadOnlyList<WorldPack> ReadAll(string folder, Action<string>? log = null)
    {
        var packs = new List<WorldPack>();
        if (!Directory.Exists(folder))
        {
            return packs;
        }
        foreach (var one in Directory.EnumerateDirectories(folder).Where(d => File.Exists(Path.Combine(d, "world.json"))).Order(StringComparer.Ordinal))
        {
            try
            {
                var pack = Read(one);
                if (packs.Any(p => p.Id == pack.Id || p.Number == pack.Number))
                {
                    throw new InvalidDataException($"another map has the id \"{pack.Id}\" or the number {pack.Number}");
                }
                packs.Add(pack);
            }
            catch (Exception e) when (e is InvalidDataException or JsonException or IOException or UnauthorizedAccessException)
            {
                log?.Invoke($"map {Path.GetFileName(one)}: {e.Message}; left out");
            }
        }
        return packs;
    }

    /// <summary>Reads one pack and checks it.</summary>
    /// <exception cref="InvalidDataException">The pack cannot be played; the message says what is wrong.</exception>
    public static WorldPack Read(string folder)
    {
        var file = JsonSerializer.Deserialize<WorldFile>(File.ReadAllText(Path.Combine(folder, "world.json")), Json)
            ?? throw new InvalidDataException("world.json is empty");
        return Create(file, File.ReadAllText(Path.Combine(folder, Path.GetFileName(file.Map))));
    }

    /// <summary>A pack from the text of its two files.</summary>
    public static WorldPack Parse(string json, string map) =>
        Create(JsonSerializer.Deserialize<WorldFile>(json, Json) ?? throw new InvalidDataException("world.json is empty"), map);

    /// <summary>
    /// This pack's terrain as <paramref name="map"/>, a DARKLAND.MAP saved by a map editor, draws it: the text of its terrain file. The
    /// result is checked as a pack is, so no town or place of the pack can have been painted over.
    /// </summary>
    public string Repainted(byte[] map)
    {
        var drawn = Formats.Maps.WorldMapData.Decode(map);
        if ((drawn.Width, drawn.Height) != (Width, Height))
        {
            throw new InvalidDataException($"the map is {drawn.Width} by {drawn.Height}, not {Width} by {Height} as the pack's");
        }
        var letters = Letters.ToDictionary(l => (int)l.Value, l => l.Key);
        var text = new StringBuilder();
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                text.Append(letters.TryGetValue(drawn.ReadTile(x, y), out var letter) ? letter
                    : throw new InvalidDataException($"column {x}, row {y} has terrain {drawn.ReadTile(x, y)}, which no map of ours has"));
            }
            text.Append('\n');
        }
        _ = Create(_file, text.ToString());
        return text.ToString();
    }

    private static WorldPack Create(WorldFile file, string map)
    {
        string[] rows = [.. map.Split('\n').Select(r => r.TrimEnd('\r')).Where(r => r.Length > 0)];
        var pack = new WorldPack(file, rows);
        pack.Check();
        return pack;
    }

    private void Check()
    {
        static InvalidDataException Bad(string problem) => new(problem);
        if (Id.Length == 0 || Id.Any(c => !char.IsAsciiLetterLower(c) && !char.IsAsciiDigit(c) && c != '-'))
        {
            throw Bad($"the id \"{Id}\" must be small letters, digits and hyphens");
        }
        if (Number is < 1 or > WorldRules.MostWorlds)
        {
            throw Bad($"the number {Number} must be 1 to {WorldRules.MostWorlds}");
        }
        // the map screen shows 19 columns and 50 rows, and reads a row and a column beyond them
        if (_rows.Length < 60 || _rows[0].Length < 24)
        {
            throw Bad("the terrain must have at least 24 columns and 60 rows");
        }
        for (var y = 0; y < _rows.Length; y++)
        {
            if (_rows[y].Length != Width)
            {
                throw Bad($"terrain row {y} has {_rows[y].Length} columns, not {Width}");
            }
            if (_rows[y].FirstOrDefault(c => !Letters.ContainsKey(c)) is var odd and not '\0')
            {
                throw Bad($"terrain row {y} has the unknown letter '{odd}'");
            }
        }
        if (_file.Cities.Count is < 2 or > Location.CityCount)
        {
            throw Bad($"a map has 2 to {Location.CityCount} cities");
        }
        if (_file.Places.Count > Location.GameCount - Location.CityCount)
        {
            throw Bad($"a map has at most {Location.GameCount - Location.CityCount} places besides its cities");
        }
        if (_file.Cities.GroupBy(c => c.Id).FirstOrDefault(g => g.Count() > 1) is { } twice)
        {
            throw Bad($"two cities have the id \"{twice.Key}\"");
        }
        foreach (var city in _file.Cities)
        {
            if (city.Like is < 0 or >= Location.CityCount)
            {
                throw Bad($"{city.Name}: \"like\" is the number of a city of the game, 0 to {Location.CityCount - 1}");
            }
            CheckName(city.Name, 20);
            CheckSquare(city.Name, city.X, city.Y);
            if (Letter(city.X, city.Y) != '*')
            {
                throw Bad($"{city.Name}: the terrain at column {city.X}, row {city.Y} is no city ('*')");
            }
            if (city.Exit is not [var ex, var ey])
            {
                throw Bad($"{city.Name}: \"exit\" is the column and row outside its gate");
            }
            CheckSquare($"{city.Name}'s exit", ex, ey);
            if (!Dry(ex, ey) || Letter(ex, ey) == '*')
            {
                throw Bad($"{city.Name}: its exit at column {ex}, row {ey} is not open land");
            }
            foreach (var name in city.Names.Where(n => !CityNames.Contains(n.Key) || n.Key.Length == 0))
            {
                throw Bad($"{city.Name}: there is no city name \"{name.Key}\"");
            }
            foreach (var name in city.Names.Values.Append(city.FullName ?? city.Name))
            {
                CheckName(name, 32);
            }
            CheckName(city.Description, DarklandDescriptionsDecoder.DescriptionRecordSize);
            foreach (var port in city.Docks)
            {
                CityOf(port);
            }
            if (city.Docks.Count + _file.Crossings.Count(c => c.City == city.Id) > 4)
            {
                throw Bad($"{city.Name}: the docks have four lines for its ports and passages together");
            }
        }
        if (_file.Places.Select(p => p.Id).OfType<string>().Concat(_file.Cities.Select(c => c.Id)).GroupBy(i => i).FirstOrDefault(g => g.Count() > 1) is { } same)
        {
            throw Bad($"two places have the id \"{same.Key}\"");
        }
        foreach (var place in _file.Places)
        {
            if (place.Id is { } given && !Records.NewItems.IsPlainName(given))
            {
                throw Bad($"{place.Name}: the id \"{given}\" must be small letters, digits and hyphens");
            }
            if (!PlaceKinds.ContainsKey(place.Kind))
            {
                throw Bad($"{place.Name}: there is no kind of place \"{place.Kind}\"");
            }
            CheckName(place.Name, 20);
            CheckSquare(place.Name, place.X, place.Y);
            if (!Dry(place.X, place.Y))
            {
                throw Bad($"{place.Name}: column {place.X}, row {place.Y} is water");
            }
        }
        if (NeededKinds.FirstOrDefault(k => _file.Places.All(p => p.Kind != k)) is { } missing)
        {
            throw Bad($"the game's quests need at least one place of the kind \"{missing}\"");
        }
        if (_file.Crossings.Count == 0)
        {
            throw Bad("no passage leads to the map");
        }
        foreach (var crossing in _file.Crossings)
        {
            CityOf(crossing.City);
            if (crossing.HomeCity is < 0 or >= Location.CityCount)
            {
                throw Bad($"a passage's \"homeCity\" is the number of a city of the game, 0 to {Location.CityCount - 1}");
            }
        }

        // room for the zero that ends it, and letters the game's fonts have
        static void CheckName(string name, int room)
        {
            var bytes = GameTextCodec.Encode(name);
            if (name.Length == 0 || bytes.Length >= room || name.Any(c => c != '?' && GameTextCodec.ToByte(c) is GameTextCodec.Unshowable or >= 0x80))
            {
                throw Bad($"\"{name}\" must be 1 to {room - 1} letters the game's font has");
            }
        }

        void CheckSquare(string name, int x, int y)
        {
            if (x < 2 || y < 2 || x >= Width - 2 || y >= Height - 2)
            {
                throw Bad($"{name}: column {x}, row {y} is outside the map or at its very edge");
            }
        }
    }

    private char Letter(int x, int y) => _rows[y][x];

    private bool Dry(int x, int y) => !Terrain.IsDeepWater(Letters[Letter(x, y)]);

    private CityEntry CityOf(string id) => _file.Cities.FirstOrDefault(c => c.Id == id) ?? throw new InvalidDataException($"there is no city \"{id}\"");

    /// <summary>The number the engine has for a city or a place of this map, by its id; null when nothing here has it.</summary>
    public int? NumberOf(string id)
    {
        var city = _file.Cities.FindIndex(c => c.Id == id);
        var place = city >= 0 ? -1 : _file.Places.FindIndex(p => p.Id == id);
        return city >= 0 ? city : place >= 0 ? Location.CityCount + place : null;
    }

    /// <summary>The id of the town or place of that number, empty when it has none.</summary>
    public string IdOf(int number) => (number < Location.CityCount ? _file.Cities.ElementAtOrDefault(number)?.Id : _file.Places.ElementAtOrDefault(number - Location.CityCount)?.Id) ?? "";

    private int CityNumber(string id) => _file.Cities.IndexOf(CityOf(id));

    /// <summary>
    /// The map as the four files the engine reads (DARKLAND.MAP, .LOC, .CTY and .DSC), with the player's own copy of the game,
    /// <paramref name="game"/>, giving each city and place the record it is like. Kept in memory only.
    /// </summary>
    public IReadOnlyDictionary<string, byte[]> Compile(Func<string, byte[]> game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["DARKLAND.MAP"] = MapFile(),
            ["DARKLAND.LOC"] = PlaceFile(game("DARKLAND.LOC")),
            ["DARKLAND.CTY"] = CityFile(game("DARKLAND.CTY")),
            ["DARKLAND.DSC"] = DescriptionFile(),
        };
    }

    // width and height (big-endian words), a row's offset each (little-endian), the rows as runs of a 3-bit count and a 5-bit terrain
    private byte[] MapFile()
    {
        var offsets = new byte[4 + 4 * Height];
        BinaryPrimitives.WriteUInt16BigEndian(offsets, (ushort)Width);
        BinaryPrimitives.WriteUInt16BigEndian(offsets.AsSpan(2), (ushort)Height);
        var runs = new List<byte>();
        for (var y = 0; y < Height; y++)
        {
            BinaryPrimitives.WriteUInt32LittleEndian(offsets.AsSpan(4 + 4 * y), (uint)(offsets.Length + runs.Count));
            for (var x = 0; x < Width;)
            {
                var length = 1;
                while (length < 7 && x + length < Width && Letter(x + length, y) == Letter(x, y))
                {
                    length++;
                }
                runs.Add((byte)(length << 5 | Letters[Letter(x, y)]));
                x += length;
            }
        }
        return [.. offsets, .. runs];
    }

    private const int PlaceSize = 0x3A, CitySize = DarklandCitiesDecoder.CityRecordSize;

    private byte[] PlaceFile(byte[] game)
    {
        var file = new byte[2 + PlaceSize * Location.GameCount];
        BinaryPrimitives.WriteUInt16LittleEndian(file, Location.GameCount);
        Span<byte> Record(int i) => file.AsSpan(2 + PlaceSize * i, PlaceSize);
        for (var i = 0; i < Location.GameCount; i++)
        {
            // an empty slot: no search finds it, and its arrival card is the closed one
            var empty = Record(i);
            BinaryPrimitives.WriteUInt16LittleEndian(empty, Location.EmptySlotIcon);
            BinaryPrimitives.WriteUInt16LittleEndian(empty[0x0C..], ClosedCard);
            BinaryPrimitives.WriteUInt16LittleEndian(empty[0x0E..], ClosedCard);
            empty[0x14] = Location.DestroyedFlag;
            BinaryPrimitives.WriteInt16LittleEndian(empty[0x18..], -1);
        }
        for (var i = 0; i < _file.Cities.Count; i++)
        {
            var city = _file.Cities[i];
            Lay(Record(i), city.Like, city.Name, city.X, city.Y, city.Size);
        }
        for (var i = 0; i < _file.Places.Count; i++)
        {
            var place = _file.Places[i];
            // the first ordinary one of its kind: the game's first village is South Nürn, the only one that opens at the Devil's Bridge
            var like = Enumerable.Range(Location.CityCount, Location.GameCount - Location.CityCount)
                .Where(k => BinaryPrimitives.ReadUInt16LittleEndian(game.AsSpan(2 + PlaceSize * k)) == PlaceKinds[place.Kind])
                .GroupBy(k => BinaryPrimitives.ReadUInt16LittleEndian(game.AsSpan(2 + PlaceSize * k + 0x0C))).MaxBy(g => g.Count())!.First();
            Lay(Record(Location.CityCount + i), like, place.Name, place.X, place.Y, place.Size);
        }
        return file;

        void Lay(Span<byte> record, int like, string name, int x, int y, int? size)
        {
            game.AsSpan(2 + PlaceSize * like, PlaceSize).CopyTo(record);
            BinaryPrimitives.WriteUInt16LittleEndian(record[0x04..], (ushort)x);
            BinaryPrimitives.WriteUInt16LittleEndian(record[0x06..], (ushort)y);
            if (size is { } given)
            {
                record[0x11] = (byte)given;
            }
            PutText(record.Slice(0x26, 20), name);
        }
    }

    /// <summary>The arrival card of a place that cannot be entered.</summary>
    private const int ClosedCard = 0x62;

    private byte[] CityFile(byte[] game)
    {
        var file = new byte[1 + CitySize * Location.CityCount];
        file[0] = Location.CityCount;
        for (var i = 0; i < Location.CityCount; i++)
        {
            // the empty slots repeat the first city, so that a reader of any record finds a whole one
            var number = i < _file.Cities.Count ? i : 0;
            var city = _file.Cities[number];
            var record = file.AsSpan(1 + CitySize * i, CitySize);
            game.AsSpan(1 + CitySize * city.Like, CitySize).CopyTo(record);
            PutText(record[..32], city.Name);
            PutText(record.Slice(32, 32), city.FullName ?? city.Name);
            void Word(Span<byte> r, int at, int value) => BinaryPrimitives.WriteInt16LittleEndian(r[at..], (short)value);
            if (city.Size is { } size)
            {
                Word(record, 0x40, size);
            }
            Word(record, 0x42, city.X);
            Word(record, 0x44, city.Y);
            Word(record, 0x46, city.Exit[0]);
            Word(record, 0x48, city.Exit[1]);
            for (var k = 0; k < 4; k++)
            {
                Word(record, 0x4A + 2 * k, k < city.Docks.Count ? CityNumber(city.Docks[k]) : -1);
            }
            Word(record, 0x56, number + 1);
            if (city.ChangesHands)
            {
                // both kinds 0: whoever holds it, its leader or its ruler, is a lord called by name
                Word(record, 0x58, 0);
                Word(record, 0x5A, 0);
            }
            for (var k = 0; k < CityNames.Length; k++)
            {
                var at = record.Slice(0x6E + 32 * k, 32);
                if (city.Names.TryGetValue(CityNames[k], out var name))
                {
                    PutText(at, name);
                }
                // what the city it is like has and the pack does not name, goes by a plain word: never by the other city's name
                else if (k != 2 && at[0] is not 0 and not (byte)' ')
                {
                    PutText(at, PlainNames[k]);
                }
            }
        }
        return file;
    }

    private static readonly string[] PlainNames =
        ["the city council", "the lord", "", "the square", "the town hall", "the castle", "the cathedral", "the parish church", "the market", "the mint",
            "the poor quarter", "the barracks", "the pawnshop", "the monastery", "the inn", "the university"];

    private byte[] DescriptionFile()
    {
        const int Size = DarklandDescriptionsDecoder.DescriptionRecordSize;
        var file = new byte[1 + Size * Location.CityCount];
        file[0] = Location.CityCount;
        for (var i = 0; i < _file.Cities.Count; i++)
        {
            PutText(file.AsSpan(1 + Size * i, Size), _file.Cities[i].Description);
        }
        return file;
    }

    private static void PutText(Span<byte> at, string text)
    {
        at.Clear();
        GameTextCodec.Encode(text).CopyTo(at);
    }

    /// <summary>world.json.</summary>
    private sealed record WorldFile(string Id, int Number, string Name, string Map, List<CityEntry> Cities, List<PlaceEntry> Places, List<CrossingEntry> Crossings)
    {
        /// <summary>A note for whoever edits the file.</summary>
        public string? About { get; init; }
    }

    /// <summary>A city: the game's city it is like, by number, gives its shops, buildings and prices.</summary>
    private sealed record CityEntry(string Id, string Name, int Like, int X, int Y, int[] Exit, string Description)
    {
        public string? FullName { get; init; }
        public int? Size { get; init; }

        /// <summary>A story may give the city to its <c>ruler</c> for a time (docs/MODS.md "City states", <c>otherLord</c>).</summary>
        public bool ChangesHands { get; init; }

        public List<string> Docks { get; init; } = [];
        public Dictionary<string, string> Names { get; init; } = [];
    }

    private sealed record PlaceEntry(string Name, string Kind, int X, int Y)
    {
        /// <summary>The name the stories have for it (docs/WORLDS.md "Stories"); most places need none.</summary>
        public string? Id { get; init; }
        public int? Size { get; init; }
    }

    /// <summary>A sea passage, both ways, between a city of the pack and a city of the game's own map, by number.</summary>
    private sealed record CrossingEntry(string City, int HomeCity);
}
