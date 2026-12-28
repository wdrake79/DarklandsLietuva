using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Darklands.Core;
using Darklands.Core.World;
using Darklands.Core.Worlds;

namespace Darklands.Persistence;

/// <summary>
/// The second file of a saved game whose party is, or has been, on another map (docs/WORLDS.md): <c>DKSAVE3.WORLDS.JSON</c> beside
/// <c>DKSAVE3.SAV</c>. The .SAV stays in the original format and holds the map the party is on; this file names that map and holds the
/// places, events and stores of the others, in the .SAV's own records. A game that never left the game's own map has no such file.
/// </summary>
// Not in the original: Darklands Lietuva's maps.
public static class WorldSaves
{
    private const int Format = 1;

    public static string CompanionOf(string fileName) => Path.GetFileNameWithoutExtension(fileName).ToUpperInvariant() + ".WORLDS.JSON";

    /// <summary>The file's text for the game <paramref name="state"/> just written as <paramref name="sav"/>.</summary>
    public static string Write(GameState state, byte[] sav)
    {
        ArgumentNullException.ThrowIfNull(state);
        var away = new JsonObject();
        foreach (var (id, world) in state.Worlds.Away.OrderBy(w => w.Key, StringComparer.Ordinal))
        {
            away[id] = new JsonObject
            {
                ["places"] = Pack(world.Places.Take(Location.GameCount).Select(LocationRecords.Write)),
                ["events"] = Pack(world.Events.Select(EventRecords.Write)),
                ["stores"] = Convert.ToBase64String(world.Stores),
            };
        }
        return new JsonObject
        {
            ["format"] = Format, ["sha256"] = Convert.ToHexString(SHA256.HashData(sav)), ["current"] = state.Worlds.Current, ["away"] = away,
        }.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>What the file says of the game saved as <paramref name="sav"/>; null when it is not that game's or cannot be read.</summary>
    public static WorldTravel? Read(string json, byte[] sav)
    {
        try
        {
            if (JsonNode.Parse(json) is not JsonObject file || (int?)file["format"] != Format
                || (string?)file["sha256"] != Convert.ToHexString(SHA256.HashData(sav)) || (string?)file["current"] is not { } current
                || file["away"] is not JsonObject away)
            {
                return null;
            }
            var worlds = new WorldTravel { Current = current };
            foreach (var (id, node) in away)
            {
                var world = new AwayWorld { Stores = Bytes(node, "stores") };
                var places = Unpack(Bytes(node, "places"), LocationRecords.Size);
                if (places.Count != Location.GameCount || id == current || world.Stores.Length == 0)
                {
                    return null;
                }
                world.Places.AddRange(places.Select((r, i) => LocationRecords.Read(i, r)));
                world.Events.AddRange(Unpack(Bytes(node, "events"), EventRecords.Size).Select(r => EventRecords.Read(r)));
                worlds.Away[id] = world;
            }
            return worlds;
        }
        catch (Exception e) when (e is JsonException or FormatException or InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>
    /// True when the .SAV alone shows that its places are those of a map of our own: such a table has empty slots
    /// (<see cref="Location.EmptySlotIcon"/>), the game's own never.
    /// </summary>
    public static bool IsOfAnotherMap(byte[] sav) =>
        SaveFile.Parse(sav, fixedLocationTable: true).Locations.Any(r => BinaryPrimitives.ReadUInt16LittleEndian(r) == Location.EmptySlotIcon);

    private static string Pack(IEnumerable<byte[]> records) => Convert.ToBase64String([.. records.SelectMany(r => r)]);

    private static byte[] Bytes(JsonNode? world, string name) => Convert.FromBase64String((string?)world?[name] ?? "");

    private static List<byte[]> Unpack(byte[] bytes, int size) =>
        bytes.Length % size == 0 ? [.. bytes.Chunk(size)] : throw new FormatException("records cut short");
}
