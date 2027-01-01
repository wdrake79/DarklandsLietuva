using Darklands.Cards;
using Darklands.Core;
using Darklands.Core.Battles;
using Darklands.Core.Characters;
using Darklands.Core.Economy;
using Darklands.Core.Rules;
using Darklands.Simulation;
using Darklands.Simulation.Mods;

namespace Darklands.Battles.Tests;

/// <content>The Armour of Mercurius, Smolensk 1401 to 1404 (stories/mercurius, cards 366 to 378).</content>
public sealed partial class StoryTests
{
    private const string Saint = "mercurius", Iron = "mercurius:armour";
    private const int ChurchDistrict = 0x13;

    private static int Walks(Journey game, string state) => ModStates.Of(game.State, Saint).Read(state, null, ModStates.HourNumber(game.State.Date));

    private static void Walk(Journey game, params (string State, int Value)[] values)
    {
        foreach (var (state, value) in values)
        {
            ModStates.Of(game.State, Saint).Write(state, null, value, null);
        }
    }

    private static (string? Entry, QuestStatus? Status) Armour(Journey game) =>
        ModStates.Of(game.State, Saint).Quests.GetValueOrDefault("armour") is { } quest ? (quest.Entry, quest.Status) : (null, null);

    private static int? WalkEvent(Journey game, bool road)
    {
        var events = new ModEvents(game.Mods.Events.Where(e => e.Mod == Saint).ToList(), new CardContext(game.State, game.World, new Choices()));
        return (road ? events.OnTheRoad() : events.AtMenu(0x06)) is { } card ? Enumerable.Range(366, 20).First(n => game.Mods.Cards.NumberOf(Saint, n) == card) : null;
    }

    private static int? Of(Journey game, int card) => game.Mods.Cards.NumberOf(Saint, card);

    // the game has been played with the story since before the revolt: a day that was past when the story was first there does not come
    private static void HeardOfNothing(Journey game)
    {
        Be(game, "vilnius", 5, 1, 12, 1401);
        Assert.Null(WalkEvent(game, road: false));
    }

    // the party has heard of the saint on the wall, and stands there at midnight
    private static Journey OnTheWall(int year = 1402, int month = 5)
    {
        var game = new Journey();
        HeardOfNothing(game);
        Be(game, "smolensk", month, 10, 12, year);
        Assert.Equal(366, WalkEvent(game, road: false));
        Assert.Equal(0, Play(game, Saint, 366, 0));
        Assert.Equal(("walks", QuestStatus.Active), Armour(game));
        Assert.Equal(Of(game, 368), Play(game, Saint, 367, 0, 3));
        Assert.Equal(0, game.State.Date.Hour);
        return game;
    }

    [Theory]
    [InlineData(1401, 8, 31, null, 0)]
    [InlineData(1401, 9, 1, 366, 1)]
    [InlineData(1404, 6, 25, 366, 1)]
    [InlineData(1404, 6, 26, null, 1)]
    [InlineData(1409, 7, 1, null, 1)]
    public void Smolensk_holds_out_from_1401_to_1404(int year, int month, int day, int? told, int lines)
    {
        if (Files is null)
        {
            return;
        }
        var game = new Journey();
        HeardOfNothing(game);
        Be(game, "smolensk", month, day, 12, year);
        Assert.Equal((told, lines), (WalkEvent(game, road: false), Lines(game, Saint, ChurchDistrict).Count));
        Be(game, "vilnius", month, day, 12, year);
        Assert.Null(WalkEvent(game, road: false));
        Assert.Empty(Lines(game, Saint, ChurchDistrict));
    }

    [Fact]
    public void Every_choice_on_the_wall_leads_on_and_every_text_is_reached()
    {
        if (Files is null)
        {
            return;
        }
        void All(int card, (string Town, int Month, int Hour, int Year) when, int[] leads, params Action<Journey>[] ways)
        {
            HashSet<int> seen = [];
            foreach (var way in ways)
            {
                seen.UnionWith(Every(card, g =>
                {
                    Be(g, when.Town, when.Month, 10, when.Hour, when.Year);
                    way(g);
                }, (g, next) => Assert.True(leads.Contains(next) || leads.Any(l => l > 365 && Of(g, l) == next), $"card {card} leads to {next}"), fights: card is 369 or 371, story: Saint));
            }
            Assert.True(Texts(card, Saint) == seen.Count, $"card {card}: {seen.Count} of {Texts(card, Saint)}: {string.Join(" ", seen.Order())}");
        }
        Action<Journey> With(params (string, int)[] values) => g => Walk(g, values);

        var (day, night, late) = (("smolensk", 5, 12, 1402), ("smolensk", 5, 0, 1402), ("smolensk", 8, 12, 1404));
        var winter = ("smolensk", 3, 12, 1404);
        All(366, day, [0], _ => { });
        All(367, winter, [ChurchDistrict, 368], _ => { }, With(("way", 1)), With(("way", 1), ("icon", 1)), With(("way", 3)), With(("way", 5), ("dead", 1)));
        All(368, ("smolensk", 3, 0, 1404), [ChurchDistrict, 369, 370, 371, 374], _ => { });
        All(369, day, [ChurchDistrict], _ => { });
        All(370, night, [ChurchDistrict], _ => { });
        All(371, night, [ChurchDistrict], _ => { });
        All(372, late, [ChurchDistrict], With(("way", 1)), With(("way", 2)), With(("way", 5), ("dead", 1)));
        All(373, day, [ChurchDistrict], _ => { });
        All(374, night, [TheMap, ChurchDistrict], _ => { });
        All(375, late, [ChurchDistrict], _ => { });
        All(376, ("vilnius", 5, 12, 1402), [0], _ => { }, g => g.Give(Iron), g =>
        {
            Be(g, "vilnius", 8, 10, 12, 1404);
            g.Give(Iron);
        });
        All(377, late, [0], _ => { }, With(("way", 1)));
        All(378, ("vilnius", 8, 12, 1406), [0], _ => { });
        // the steward does not want it any more
        var over = OnTheWall();
        Be(over, "vilnius", 8, 1, 12, 1404);
        over.Give(Iron);
        var purse = over.State.Party.Purse.TotalPfennigs;
        Play(over, Saint, 376, 0);
        Assert.Equal((0, purse, ("lost", QuestStatus.Failed)), (over.Carried(Iron), over.State.Party.Purse.TotalPfennigs, Armour(over)));
    }

    [Fact]
    public void A_party_walks_in_the_sextons_place_and_learns_the_saint()
    {
        if (Files is null)
        {
            return;
        }
        var game = OnTheWall();
        var fame = game.State.Party.Fame;
        Assert.Equal(Of(game, 371), Play(game, Saint, 368, 0, 3));
        // the first who is asked speaks as the saint, and the men flee
        Assert.Equal(ChurchDistrict, Play(game, Saint, 371, 0, 1));
        Assert.Equal((10, 4, "place", 7), (game.State.Party.Fame - fame, Walks(game, "way"), Armour(game).Entry, (int)game.State.Date.Hour));

        // the friend's bench, and the priest who hesitates
        Be(game, "smolensk", 5, 12, 12, 1402);
        Assert.Equal(2, Lines(game, Saint, ChurchDistrict).Count);
        var saint = game.Code("saint", "mercurius:mercurius");
        Assert.False(Saints.Knows(game.State, game.State.Party.LeaderIndex, saint));
        Assert.Equal(ChurchDistrict, Play(game, Saint, 373, 0, 0));
        Assert.True(Saints.Knows(game.State, game.State.Party.LeaderIndex, saint));
        Assert.Single(Lines(game, Saint, ChurchDistrict));

        // the gates are opened, and he asks
        Be(game, "vilnius", 6, 26, 12, 1404);
        Assert.Equal(377, WalkEvent(game, road: true));
        Play(game, Saint, 377, 0);
        Assert.Equal("open", Armour(game).Entry);
        Be(game, "smolensk", 7, 10, 12, 1404);
        Assert.Single(Lines(game, Saint, ChurchDistrict));
        Assert.Equal(ChurchDistrict, Play(game, Saint, 372, 0, 0));
        Assert.Equal(("asked", QuestStatus.Done), Armour(game));
        Assert.Empty(Lines(game, Saint, ChurchDistrict));
    }

    [Fact]
    public void His_secret_can_be_kept_or_told()
    {
        if (Files is null)
        {
            return;
        }
        var game = OnTheWall();
        var virtue = game.Leader[Skill.Virtue] = 30;
        Assert.Equal(ChurchDistrict, Play(game, Saint, 368, 0, 0));
        Assert.Equal((virtue + 1, 1, "kept", 6), (game.Leader[Skill.Virtue], Walks(game, "way"), Armour(game).Entry, game.State.Date.Hour));

        game = OnTheWall();
        var fame = game.State.Party.Fame;
        virtue = game.Leader[Skill.Virtue] = 30;
        Assert.Equal(Of(game, 370), Play(game, Saint, 368, 0, 2));
        Assert.Equal(ChurchDistrict, Play(game, Saint, 370, 0));
        Assert.Equal((virtue + 2, 10, 3), (game.Leader[Skill.Virtue], game.State.Party.Fame - fame, Walks(game, "way")));

        // the dice are against him
        game = OnTheWall();
        Assert.Equal(ChurchDistrict, Play(game, Saint, 368, 99, 2));
        Assert.Equal((5, 1, "fell"), (Walks(game, "way"), Walks(game, "dead"), Armour(game).Entry));

        // told, and left to the crowd
        game = OnTheWall();
        virtue = game.Leader[Skill.Virtue] = 30;
        Assert.Equal(Of(game, 369), Play(game, Saint, 368, 0, 1));
        Assert.Equal(ChurchDistrict, Play(game, Saint, 369, 0, 1));
        Assert.Equal((virtue - 2, 2, 1), (game.Leader[Skill.Virtue], Walks(game, "way"), Walks(game, "dead")));
    }

    [Fact]
    public void Who_steals_the_armour_is_paid_and_is_not_forgiven_for_years()
    {
        if (Files is null)
        {
            return;
        }
        var game = OnTheWall();
        var virtue = game.Leader[Skill.Virtue] = 30;
        var favor = game.Leader[Darklands.Core.Characters.Attribute.DivineFavor] = 60;
        Assert.Equal(Of(game, 374), Play(game, Saint, 368, 0, 4));
        Assert.Equal(TheMap, Play(game, Saint, 374, 0, 0));
        Assert.Equal((virtue - 2, favor - 25, 1, "stolen"), (game.Leader[Skill.Virtue], game.Leader[Darklands.Core.Characters.Attribute.DivineFavor], game.Carried(Iron), Armour(game).Entry));
        Be(game, "smolensk", 6, 1, 12, 1402);
        bool Banned() => ModCityStates.Of(game.State, game.Mods.CityStates, game.World.CreateLocations(), game.World.CreateLocations())!.At(Town("smolensk")).Any(x => x.Id == "unforgiven");
        Assert.Empty(Lines(game, Saint, ChurchDistrict));
        Assert.True(Banned());

        Be(game, "vilnius", 6, 20, 12, 1402);
        Assert.Single(Lines(game, Saint, 0x1B));
        var purse = game.State.Party.Purse.TotalPfennigs;
        Assert.Equal(0, Play(game, Saint, 376, 0));
        Assert.Equal((purse + 4800, 0, ("sold", QuestStatus.Done)), (game.State.Party.Purse.TotalPfennigs, game.Carried(Iron), Armour(game)));
        Assert.Empty(Lines(game, Saint, 0x1B));

        Be(game, "vilnius", 7, 1, 12, 1406);
        Assert.Equal(378, WalkEvent(game, road: true));
        Play(game, Saint, 378, 0);
        Be(game, "smolensk", 7, 20, 12, 1406);
        Assert.False(Banned());
    }
}
