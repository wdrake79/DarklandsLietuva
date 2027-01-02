using System.Text.Json;

namespace Darklands.Battles.Tests;

/// <content>What can be counted of docs/WRITING.md. These read the story files alone, so they also check something where the original's files are missing.</content>
public sealed partial class StoryTests
{
    private static string StoriesFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (Directory.Exists(Path.Combine(folder.FullName, "stories", "samogitia")))
            {
                return Path.Combine(folder.FullName, "stories");
            }
        }
        throw new DirectoryNotFoundException("stories");
    }

    public static TheoryData<string> StoryNames() => [.. Directory.GetDirectories(StoriesFolder()).Select(f => Path.GetFileName(f)!).Order()];

    [Theory]
    [MemberData(nameof(StoryNames))]
    public void Cards_keep_to_the_writing_guide(string story)
    {
        using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(StoriesFolder(), story, "mod.json")), new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        List<string> wrong = [];
        var (pages, loud) = (0, 0);
        if (!file.RootElement.TryGetProperty("cards", out var cards))
        {
            return; // the battle figures have no scene
        }
        foreach (var page in cards.EnumerateArray().SelectMany(c => c.GetProperty("pages").EnumerateArray()))
        {
            if (page.TryGetProperty("options", out var options))
            {
                wrong.AddRange(options.EnumerateArray().Select(o => o.GetProperty("text").GetString()!).Where(t => !t.StartsWith("...", StringComparison.Ordinal)));
            }
            if (!page.TryGetProperty("text", out var text))
            {
                continue;
            }
            pages++;
            loud += text.GetString()!.Contains('!', StringComparison.Ordinal) ? 1 : 0;
            if (text.GetString()!.Length > 440)
            {
                wrong.Add(text.GetString()!);
            }
        }
        Assert.Empty(wrong);
        // a whole story that shouts is as tiring as one that never does; a story of a few pages may be quieter
        Assert.True(pages < 30 || loud * 100 is var share && share >= pages * 10 && share <= pages * 55, $"{loud} of {pages} pages have an exclamation mark");
    }
}
