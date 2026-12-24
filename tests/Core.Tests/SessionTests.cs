using LifeGame.Core;
using NUnit.Framework;

namespace LifeGame.Tests;

public class SessionTests
{
    [Test]
    public void Effects_apply_once_and_clamp()
    {
        var s = Fixture.Session(new MemoryStorage());
        s.StartNewLife();
        Assert.That(s.Find("home_toybox"), Is.True);
        Assert.That(s.Stats["curiosity"], Is.EqualTo(60));
        Assert.That(s.Find("home_toybox"), Is.False);
        Assert.That(s.Stats["curiosity"], Is.EqualTo(60));
        s.Find("home_bed");
        Assert.That(s.Stats["health"], Is.EqualTo(100));
    }

    [Test]
    public void Moments_are_one_way()
    {
        var s = Fixture.Session(new MemoryStorage());
        s.StartNewLife();
        s.LeaveMoment();
        Assert.That(s.Moment.Id, Is.EqualTo("kitchen_warmth"));
        Assert.Throws<ArgumentException>(() => s.Find("home_bed"));
    }

    [Test]
    public void Box_refuses_a_fourth_and_put_back_restores_the_state()
    {
        var s = Fixture.AtPacking(new MemoryStorage());
        foreach (var id in Fixture.AllIds.Take(3)) Assert.That(s.Pack(id), Is.True);
        Assert.That(s.Pack("home_fence"), Is.False);
        Assert.That(s.PlaceOf("home_fence"), Is.EqualTo(Place.House));
        foreach (var id in Fixture.AllIds.Take(3)) s.PutBack(id);
        Assert.That(Fixture.AllIds.Select(s.PlaceOf), Is.All.EqualTo(Place.House));
    }

    [Test]
    public void Unfound_memories_are_never_packable_or_listed()
    {
        var s = Fixture.AtPacking(new MemoryStorage(), new[] { "home_table" });
        Assert.Throws<InvalidOperationException>(() => s.Pack("home_bed"));
        Assert.That(s.FoundHere.Select(m => m.Id), Is.EqualTo(new[] { "home_table" }));
        Assert.That(new PackingPlay(s).Spots.Select(x => x.Id), Is.EqualTo(new[] { "home_table", PackingPlay.DoorId }));
        Fixture.LiveInRoom(s);
        Assert.That(s.Runs.Single().LeftBehind, Is.EqualTo(new[] { "home_table" }));
        Assert.That(s.ReleasedAt("bed"), Is.Null, "no echo for something never found");
    }

    [Test]
    public void Released_echo_is_the_last_put_back_else_first_left_in_order()
    {
        var s = Fixture.AtPacking(new MemoryStorage());
        Assert.That(s.ReleasedAt("counter").Id, Is.EqualTo("home_table"));
        s.Pack("home_drawings");
        s.PutBack("home_drawings");
        s.Pack("home_parent");
        s.PutBack("home_parent");
        Assert.That(s.ReleasedAt("counter").Id, Is.EqualTo("home_parent"), "the last one put back");
        s.Pack("home_parent");
        Assert.That(s.ReleasedAt("counter").Id, Is.EqualTo("home_table"), "packed after all, so it is not released");
        s.Pack("home_table");
        s.Pack("home_drawings");
        Assert.That(s.ReleasedAt("counter"), Is.Null);
        Assert.That(s.ReleasedAt("ledge").Id, Is.EqualTo("home_garden"));
    }

    [Test]
    public void Pack_again_keeps_found_clears_the_box_and_leaves_stats_alone()
    {
        var s = Fixture.AtPacking(new MemoryStorage());
        s.Pack("home_bed");
        s.Pack("home_fence");
        s.PutBack("home_fence");
        Fixture.LiveInRoom(s);
        s.FinishLastShot();
        var stats = s.Stats.ToDictionary();
        s.PackAgain();
        Assert.That(s.Phase, Is.EqualTo(GamePhase.Packing));
        Assert.That(s.Found, Is.EquivalentTo(Fixture.AllIds));
        Assert.That(s.Packed, Is.Empty);
        Assert.That(s.LastPutBack, Is.Empty);
        Assert.That(s.Stats.ToDictionary(), Is.EqualTo(stats));
        s.Pack("home_table");
        Fixture.LiveInRoom(s);
        Assert.That(s.Runs.Select(r => string.Join(",", r.Packed)), Is.EqualTo(new[] { "home_bed", "home_table" }),
            "the first run is not rewritten");
    }

    [Test]
    public void Start_over_clears_the_life_but_keeps_finished_runs()
    {
        var storage = new MemoryStorage();
        var s = Fixture.AtPacking(storage);
        Fixture.LiveInRoom(s);
        s.FinishLastShot();
        s.StartNewLife();
        Assert.That(s.Found, Is.Empty);
        Assert.That(s.Stats["curiosity"], Is.EqualTo(50));
        Assert.That(s.Runs, Has.Count.EqualTo(1));
        var later = Fixture.Session(storage);
        later.StartNewLife(); // from the title, over an existing save
        Assert.That(later.Runs, Has.Count.EqualTo(1));
    }

    [Test]
    public void Wrong_phase_calls_are_refused()
    {
        var s = Fixture.AtPacking(new MemoryStorage());
        Assert.Throws<InvalidOperationException>(() => s.Find("home_bed"));
        Assert.Throws<InvalidOperationException>(s.LeaveMoment);
        Assert.Throws<InvalidOperationException>(s.PackAgain);
        s.Pack("home_table");
        s.LeaveHouse();
        Assert.Throws<InvalidOperationException>(() => s.PutBack("home_table"));
        Assert.Throws<InvalidOperationException>(() => s.FinishStation("counter"), "unpack first");
        Assert.Throws<InvalidOperationException>(s.LeaveRoom);
    }
}
