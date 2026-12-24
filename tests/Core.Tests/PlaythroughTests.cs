using LifeGame.Core;
using NUnit.Framework;

namespace LifeGame.Tests;

/// <summary>Whole runs using only left, right and one button.</summary>
public class PlaythroughTests
{
    static GameSession NewLife()
    {
        var s = Fixture.Session(new MemoryStorage());
        s.StartNewLife();
        return s;
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Nine_found_three_packed(bool toggle)
    {
        var s = NewLife();
        var pack = new[] { "home_window", "home_parent", "home_treehouse" };
        var lines = Bot.PlayThrough(s, Fixture.AllIds, pack, toggle);
        Assert.That(s.Phase, Is.EqualTo(GamePhase.EndCard));
        Assert.That(s.Found, Is.EqualTo(Fixture.AllIds));
        var home = Fixture.Home();
        Assert.That(lines, Is.EqualTo(home.AllMemories.Select(m => m.Text).Concat(new[]
        {
            home.FindMemory("home_parent").KeptEcho, home.FindMemory("home_table").ReleasedEcho,
            home.FindMemory("home_treehouse").KeptEcho, home.FindMemory("home_garden").ReleasedEcho,
            home.FindMemory("home_window").KeptEcho, home.FindMemory("home_bed").ReleasedEcho,
        })));
    }

    [Test]
    public void Nothing_found()
    {
        var s = NewLife();
        var lines = Bot.PlayThrough(s, Array.Empty<string>(), Array.Empty<string>());
        Assert.That(lines, Is.Empty);
        Assert.That(s.Phase, Is.EqualTo(GamePhase.EndCard));
        Assert.That(s.Found, Is.Empty);
    }

    [Test]
    public void Nine_found_nothing_packed()
    {
        var s = NewLife();
        var lines = Bot.PlayThrough(s, Fixture.AllIds, Array.Empty<string>());
        Assert.That(lines.Skip(9), Is.EqualTo(new[] { "home_table", "home_garden", "home_bed" }
            .Select(id => s.Chapter.FindMemory(id).ReleasedEcho)));
    }

    [Test]
    public void A_fourth_object_does_not_fit()
    {
        var s = Fixture.AtPacking(new MemoryStorage());
        var play = new PackingPlay(s);
        var bot = new Bot(play);
        Assert.That(play.Instruction, Is.Not.Empty);
        foreach (var x in new[] { 2.5f, 3.8f, 5.1f, 6.4f }) bot.UseAt(x);
        Assert.That(play.Instruction, Is.Empty);
        Assert.That(s.Packed, Has.Count.EqualTo(3));
        Assert.That(play.Line, Is.EqualTo(PackingPlay.FullLine));
        bot.UseAt(3.8f);
        bot.UseAt(6.4f);
        Assert.That(s.Packed, Is.EqualTo(new[] { "home_bed", "home_toybox", "home_table" }));
        bot.WalkTo(15f);
        Assert.That(play.Target.Label, Is.EqualTo("Leave with: Blanket, Tin Bus, Fourth Plate"));
    }

    static IEnumerable<string[]> Packings()
    {
        var ids = Fixture.AllIds;
        for (var mask = 0; mask < 1 << ids.Length; mask++)
        {
            var pick = ids.Where((_, i) => (mask >> i & 1) == 1).ToArray();
            if (pick.Length <= 3) yield return pick;
        }
    }

    [Test]
    public void All_130_packings_put_each_object_in_one_place_and_reach_the_end()
    {
        var s = Fixture.AtPacking(new MemoryStorage());
        var rooms = new HashSet<string>();
        var count = 0;
        foreach (var pack in Packings())
        {
            var lines = Bot.PackAndLive(s, pack);
            count++;
            foreach (var m in s.Chapter.AllMemories)
            {
                var kept = pack.Contains(m.Id);
                Assert.That(s.PlaceOf(m.Id), Is.EqualTo(kept ? Place.NewRoom : Place.House));
                Assert.That(lines.Count(l => l == m.KeptEcho), Is.EqualTo(kept ? 1 : 0), m.Id);
            }
            foreach (var st in s.Chapter.Epilogue.Stations)
            {
                // Nothing was put back in these runs, so the rule is: first left behind.
                var expected = s.Chapter.AllMemories.FirstOrDefault(m => st.MemoryIds.Contains(m.Id) && !pack.Contains(m.Id));
                var shown = s.Chapter.AllMemories.Where(m => st.MemoryIds.Contains(m.Id) && lines.Contains(m.ReleasedEcho));
                Assert.That(shown, Is.EqualTo(expected == null ? Array.Empty<MemoryContent>() : new[] { expected }));
            }
            rooms.Add(string.Join("|", lines));
            Assert.That(s.Runs.Last().Packed, Is.EquivalentTo(pack));
            s.PackAgain();
        }
        Assert.That(count, Is.EqualTo(130));
        Assert.That(rooms, Has.Count.EqualTo(130), "no two packings give the same room");
    }
}
