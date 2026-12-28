using Darklands.Content.Worlds;

/// <summary>
/// Takes a map of ours (docs/WORLDS.md) to an editor of the original's files, such as DARK, and brings the painted terrain back.
/// </summary>
internal static class WorldEditing
{
    // what a map editor reads besides the four files of the map: the pictures of the terrain
    private static readonly string[] Pictures = ["MAPICONS.PIC", "MAPICON2.PIC"];

    /// <summary>Runs one of the two commands; null when the arguments are neither.</summary>
    public static int? Run(string[] args)
    {
        try
        {
            switch (args)
            {
                case ["worlds-export", var pack, var game, var output]:
                    Export(pack, game, output);
                    return 0;
                case ["worlds-import", var pack, var map]:
                    Import(pack, map);
                    return 0;
                case ["worlds-export" or "worlds-import", ..]:
                    Console.Error.WriteLine("worlds-export <pack folder> <game folder> <output folder>, or worlds-import <pack folder> <DARKLAND.MAP>");
                    return 2;
                default:
                    return null;
            }
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
    }

    // the files hold records and pictures of the player's own copy: for that player's machine only
    private static void Export(string pack, string game, string output)
    {
        if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
        {
            throw new IOException($"{output} is not empty: an export never writes over other files");
        }
        var files = new Darklands.Content.GameFiles(game);
        var map = WorldPack.Read(pack);
        Directory.CreateDirectory(Path.Combine(output, "PICS"));
        foreach (var (name, contents) in map.Compile(files.Read))
        {
            File.WriteAllBytes(Path.Combine(output, name), contents);
        }
        foreach (var picture in Pictures)
        {
            File.WriteAllBytes(Path.Combine(output, "PICS", picture), files.Read("PICS/" + picture));
        }
        Console.WriteLine($"{map.Name}, {map.Width} by {map.Height}: {output}");
    }

    private static void Import(string pack, string map)
    {
        var terrain = Path.Combine(pack, "map.txt");
        var before = File.ReadAllText(terrain);
        var after = WorldPack.Read(pack).Repainted(File.ReadAllBytes(map));
        File.WriteAllText(terrain, after);
        Console.WriteLine($"{before.Replace("\r", "", StringComparison.Ordinal).Zip(after).Count(p => p.First != p.Second)} squares changed: {terrain}");
    }
}
