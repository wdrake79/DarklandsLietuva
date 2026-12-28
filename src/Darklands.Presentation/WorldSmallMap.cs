using Darklands.Content.Formats.Maps;
using Darklands.Core;
using Darklands.Core.World;
using Darklands.Presentation.Graphics;

namespace Darklands.Presentation;

/// <summary>
/// The small map of the party information screen on a map of our own (docs/WORLDS.md): the screen's picture holds the game's own map,
/// so this one is drawn over it from the terrain, with a dot for each town, in colours the picture already has.
/// </summary>
// Not in the original: Darklands Lituvia's maps.
public static class WorldSmallMap
{
    /// <summary>The inside of the picture's frame around the small map.</summary>
    public const int Left = 197, Top = 76, Width = 120, Height = 120;

    /// <summary>How far the party marker's own centre lies from its corner.</summary>
    public const int MarkerCenter = 4;

    /// <summary>Where a square of a map of <paramref name="columns"/> by <paramref name="rows"/> squares is on the small map.</summary>
    public static (int X, int Y) Spot(int x, int y, int columns, int rows) =>
        ((int)((long)Width * x / columns) + Left, (int)((long)Height * y / rows) + Top);

    public static void Draw(Canvas canvas, WorldMapData map, IEnumerable<Location> places)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(places);
        var sea = Nearest(canvas, 0x00, 0x00, 0x60);
        var land = Nearest(canvas, 0xC8, 0xB0, 0x80);
        var woods = Nearest(canvas, 0x70, 0x80, 0x48);
        var river = Nearest(canvas, 0x20, 0x20, 0xD8);
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var terrain = map.ReadTile(x * map.Width / Width, y * map.Height / Height);
                canvas.Fill(Left + x, Top + y, 1, 1, terrain switch
                {
                    Terrain.Ocean => sea,
                    Terrain.MajorRiver => river,
                    _ => Terrain.IsWoods(terrain) ? woods : land,
                });
            }
        }
        foreach (var town in places.Where(p => p.Icon == 0))
        {
            var (x, y) = Spot(town.X, town.Y, map.Width, map.Height);
            canvas.Fill(x - 1, y - 1, 2, 2, SmallMapDots.DotColor);
        }
    }

    private static byte Nearest(Canvas canvas, int red, int green, int blue)
    {
        var (best, least) = (0, long.MaxValue);
        for (var i = 0; i < 256; i++)
        {
            var c = canvas.Color(i);
            long dr = (int)(c >> 16 & 0xFF) - red, dg = (int)(c >> 8 & 0xFF) - green, db = (int)(c & 0xFF) - blue;
            var far = dr * dr + dg * dg + db * db;
            if (far < least)
            {
                (best, least) = (i, far);
            }
        }
        return (byte)best;
    }
}
