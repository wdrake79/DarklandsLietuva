using Darklands.Core.Economy;
using Darklands.Core.Rules;

namespace Darklands.Battles.Tests;

/// <content>The everyday weapons of the eastern map and their sellers (stories/eastern-arms).</content>
public sealed partial class StoryTests
{
    private const string Arms = "eastern-arms";

    private const int ArmsMakers = 0x17;

    // seller, line on the page, what it sells, its price in groschen, a town that has it
    [Theory]
    [InlineData(366, 0, "item:24", 1, "raseiniai")]
    [InlineData(366, 1, "throwing-club", 1, "varniai")]
    [InlineData(367, 0, "long-knife", 8, "vilnius")]
    [InlineData(368, 0, "russian-bow", 52, "polotsk")]
    [InlineData(368, 1, "feathered-mace", 32, "kiev")]
    [InlineData(369, 0, "sabre", 22, "lwow")]
    [InlineData(370, 0, "prussian-shield", 9, "koenigsberg")]
    public void A_seller_in_the_east_sells_the_weapons_of_the_country(int card, int line, string item, int groschen, string town)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        game.State.CurrentLocation = Town(town);
        // the line stands in the arms makers' streets by day, and not at night
        SetDate(game, 1411, 7, 15);
        Assert.NotEmpty(Lines(game, Arms, ArmsMakers));
        SetDate(game, 1411, 7, 15, hour: 23);
        Assert.Empty(Lines(game, Arms, ArmsMakers));
        SetDate(game, 1411, 7, 15);
        var code = item == "item:24" ? 24 : game.Code("item", $"{Arms}:{item}");
        game.State.Party.Purse = Money.From(10, 0, 0);
        var before = game.State.Party.Purse.TotalPfennigs;
        var had = Inventory.Count(game.State, game.State.Party.LeaderIndex, code);

        // buy it, and leave
        var leave = card is 366 or 367 or 368 ? 3 : 2;
        Play(game, Arms, card, 0, line, leave);

        Assert.Equal(before - (groschen * 12), game.State.Party.Purse.TotalPfennigs);
        Assert.Equal(had + 1, Inventory.Count(game.State, game.State.Party.LeaderIndex, code));
        // never sold on at a profit, whatever the town
        for (var place = 0; place < 92; place++)
        {
            game.State.CurrentLocation = place;
            Assert.True(Trading.SellPrice(game.State, code, game.State.Item(code).Quality) < groschen * 12, $"{item} brings a profit in town {place}");
        }
    }

    // the narrow sword is of a type used from about 1410
    [Theory]
    [InlineData(1409, 3)]
    [InlineData(1410, 4)]
    public void The_thrusting_sword_is_sold_from_1410(int year, int lines)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        game.State.CurrentLocation = Vilnius;
        SetDate(game, year, 7, 15);
        game.State.Party.Purse = Money.From(10, 0, 0);
        var screen = new Choices(lines - 1);
        game.Mods.Cards.Find(game.Mods.Cards.NumberOf(Arms, 367)!.Value)!.Run(Context(game, screen, 0));
        Assert.Equal(lines, screen.Offered.Count);
    }

    // the sellers stand in the east only: the same city number is another town on the game's own map
    [Fact]
    public void No_seller_of_the_east_stands_in_a_town_of_the_games_map()
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey(abroad: false);
        foreach (var town in Enumerable.Range(0, 92))
        {
            game.State.CurrentLocation = town;
            Assert.Empty(Lines(game, Arms, ArmsMakers));
        }
    }
}
