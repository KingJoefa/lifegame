using LifeGame.Core;
using NUnit.Framework;

namespace LifeGame.Tests;

public class VerbTests
{
    static VerbInput Press(float dt = 0.1f) => new(true, true, 0, true, dt);
    static VerbInput Hold(float x = 0, float dt = 0.1f) => new(false, true, x, x == 0, dt);
    static VerbInput Free(float dt = 0.1f, bool still = true) => new(false, false, 0, still, dt);

    [Test]
    public void Hold_pauses_on_release_and_leaving_and_completes_once()
    {
        var v = new HoldVerb(1f);
        Assert.That(v.Tick(Press(0.5f)), Is.False);
        Assert.That(v.Tick(Free(10f)), Is.False);
        v.Leave();
        Assert.That(v.Progress, Is.EqualTo(0.5f), "ten seconds away loses nothing");
        Assert.That(v.Tick(Press(0.5f)), Is.True);
        Assert.That(v.Tick(Hold(dt: 5f)), Is.False, "still holding must not complete again");
        Assert.That(v.Progress, Is.EqualTo(1f));
        Assert.That(v.Tick(Press(0.5f)), Is.False, "a new press replays from the start");
        Assert.That(v.Tick(Hold(dt: 0.5f)), Is.True);
    }

    [Test]
    public void Hold_ignores_a_button_already_down_on_arrival()
    {
        var v = new HoldVerb(1f);
        Assert.That(v.Tick(Hold(dt: 5f)), Is.False);
        Assert.That(v.Progress, Is.Zero);
    }

    [Test]
    public void Draw_follows_the_player_only_while_held()
    {
        var v = new DrawVerb(1f);
        v.Tick(Press());
        v.Tick(Hold(0.4f));
        Assert.That(v.Progress, Is.EqualTo(0.4f).Within(1e-4));
        v.Tick(new VerbInput(false, false, 0.8f, false, 0.1f)); // let go, walk on
        Assert.That(v.Progress, Is.EqualTo(0.4f).Within(1e-4), "stays where it was left");
        v.Tick(new VerbInput(true, true, 0.1f, true, 0.1f)); // grab again elsewhere
        Assert.That(v.Progress, Is.EqualTo(0.4f).Within(1e-4), "no jump on grabbing");
        v.Tick(Hold(-5f));
        Assert.That(v.Progress, Is.Zero, "cannot go below the start");
        Assert.That(v.Tick(Hold(-4f)), Is.True);
    }

    [Test]
    public void Stay_needs_no_button_and_moving_only_pauses()
    {
        var v = new StayVerb(1f);
        v.Tick(Free(0.6f));
        v.Tick(Free(9f, still: false));
        v.Leave();
        Assert.That(v.Progress, Is.EqualTo(0.6f).Within(1e-4));
        Assert.That(v.Tick(Free(0.4f)), Is.True);
        Assert.That(v.Tick(Free(9f)), Is.False, "once per visit");
        v.Leave();
        Assert.That(v.Tick(Free(1f)), Is.True, "again on a later visit");
        Assert.That(v.Prompt, Is.Empty);
    }

    static (MemoryStorage, MomentPlay, Bot) Morning()
    {
        var storage = new MemoryStorage();
        var s = Fixture.Session(storage);
        s.StartNewLife();
        var play = new MomentPlay(s);
        return (storage, play, new Bot(play));
    }

    [Test]
    public void Half_done_hold_survives_walking_away_in_a_scene()
    {
        var (_, play, bot) = Morning();
        bot.WalkTo(2.5f);
        for (var i = 0; i < 45; i++) bot.Step(0, true);
        var half = play.Target.Verb.Progress;
        bot.WalkTo(5.5f);
        bot.WalkTo(2.5f);
        Assert.That(half, Is.EqualTo(0.5f).Within(0.02));
        Assert.That(play.Target.Verb.Progress, Is.EqualTo(half));
    }

    [Test]
    public void Draw_is_half_speed_and_can_be_dropped_and_regrabbed_outside_the_radius()
    {
        var (_, play, bot) = Morning();
        bot.WalkTo(6.4f); // near the right edge of the curtain, 4.5 to 6.5
        var start = play.PlayerX;
        bot.Step(0, true);
        for (var i = 0; i < 60; i++) bot.Step(1, true);
        Assert.That(play.PlayerX - start, Is.InRange(0.5f, 0.65f));
        Assert.That(play.PlayerX, Is.GreaterThan(6.5f));
        var progress = play.Target.Verb.Progress;
        for (var i = 0; i < 60; i++) bot.Step(0, false);
        Assert.That(play.Target?.Id, Is.EqualTo("home_window"));
        bot.Use();
        Assert.That(progress, Is.InRange(0.3f, 0.5f));
        Assert.That(bot.Lines, Has.Count.EqualTo(1));
    }

    [Test]
    public void Each_draw_uses_its_own_distance()
    {
        var home = Fixture.Home();
        foreach (var (id, metres) in new[] { ("home_window", 1.4f), ("home_fence", 2.5f) })
        {
            var v = Verbs.Create(home.FindMemory(id));
            v.Tick(Press());
            Assert.That(v.Tick(Hold(metres - 0.01f)), Is.False);
            Assert.That(v.Tick(Hold(metres)), Is.True);
        }
    }

    [Test]
    public void Found_objects_look_finished_after_reloading()
    {
        var (storage, play, bot) = Morning();
        var bed = play.Spots[0];
        Assert.That(play.ShownProgress(bed), Is.Zero);
        bot.UseAt(2.5f);
        Assert.That(play.ShownProgress(bed), Is.EqualTo(1f));

        var s = Fixture.Session(storage);
        s.Continue();
        play = new MomentPlay(s);
        Assert.That(play.ShownProgress(play.Spots[0]), Is.EqualTo(1f));
        Assert.That(play.ShownProgress(play.Spots[1]), Is.Zero);
        bot = new Bot(play);
        bot.WalkTo(2.5f);
        bot.Step(0, true);
        Assert.That(play.ShownProgress(play.Spots[0]), Is.LessThan(0.1f), "handled again, it plays again");
    }

    [Test]
    public void Text_never_times_out_and_closes_on_walking_away_or_pressing()
    {
        var (_, play, bot) = Morning();
        bot.UseAt(2.5f);
        for (var i = 0; i < 6000; i++) bot.Step(0, false);
        Assert.That(play.Line, Is.Not.Empty);
        bot.WalkTo(4f);
        Assert.That(play.Line, Is.Empty);
        bot.UseAt(2.5f);
        Assert.That(play.Line, Is.Not.Empty, "handled again, shown again");
        bot.Step(0, true);
        Assert.That(play.Line, Is.Empty);
    }
}
