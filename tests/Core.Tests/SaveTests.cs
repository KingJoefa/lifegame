using LifeGame.Core;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LifeGame.Tests;

public class SaveTests
{
    /// <summary>Quits and reopens the game, checking that nothing changed.</summary>
    static GameSession Reload(GameSession s, MemoryStorage storage)
    {
        var again = Fixture.Session(storage);
        Assert.That(again.CanContinue, Is.True);
        Assert.That(again.Continue(), Is.True);
        Assert.That(Fixture.Describe(again), Is.EqualTo(Fixture.Describe(s)));
        return again;
    }

    [Test]
    public void Reloading_after_every_step_changes_nothing()
    {
        var storage = new MemoryStorage();
        var s = Fixture.Session(storage);
        s.StartNewLife();
        s = Reload(s, storage);
        while (s.Phase == GamePhase.Moment)
        {
            foreach (var m in s.Moment.Memories.ToList())
            {
                s.Find(m.Id);
                s = Reload(s, storage);
                Assert.That(s.Find(m.Id), Is.False, "effects are not applied again after loading");
            }
            s.LeaveMoment();
            s = Reload(s, storage);
        }
        Assert.That(Stats.Keys.Select(k => s.Stats[k]), Is.EqualTo(new[] { 100, 0, 60, 75, 70, 55 }));

        s.Pack("home_table");
        s = Reload(s, storage);
        s.PutBack("home_table");
        s = Reload(s, storage);
        s.Pack("home_fence");
        s.LeaveHouse();
        s = Reload(s, storage);
        foreach (var st in Fixture.Home().Epilogue.Stations)
        {
            if (s.NextToUnpack(st.Id) is { } m) s.Unpack(m.Id);
            s = Reload(s, storage);
            s.FinishStation(st.Id);
            s = Reload(s, storage);
        }
        s.LeaveRoom();
        s = Reload(s, storage);
        s.FinishLastShot();
        s = Reload(s, storage);
        s.PackAgain();
        Reload(s, storage);
    }

    [Test]
    public void Continue_after_finishing_resumes_the_ending_never_the_choice()
    {
        var storage = new MemoryStorage();
        var s = Fixture.AtPacking(storage);
        s.Pack("home_bed");
        Fixture.LiveInRoom(s);
        Assert.That(Reload(s, storage).Phase, Is.EqualTo(GamePhase.LastShot));
        s.FinishLastShot();
        s = Reload(s, storage);
        Assert.That(s.Phase, Is.EqualTo(GamePhase.EndCard));
        Assert.Throws<InvalidOperationException>(() => s.PutBack("home_bed"));
        Assert.That(s.Runs, Has.Count.EqualTo(1));
    }

    [Test]
    public void Reloading_on_the_last_line_still_reaches_the_ending()
    {
        var storage = new MemoryStorage();
        var s = Fixture.AtPacking(storage);
        s.LeaveHouse();
        var room = new NewRoomPlay(s);
        new Bot(room).UseAt(11f);
        Assert.That(room.Line, Is.Not.Empty);
        Assert.That(s.Phase, Is.EqualTo(GamePhase.NewRoom), "waits for the player to read it");
        s = Reload(s, storage);
        new Bot(new NewRoomPlay(s)).Step(0, false);
        Assert.That(s.Phase, Is.EqualTo(GamePhase.LastShot));
    }

    [Test]
    public void Every_chapters_choice_is_kept()
    {
        var storage = new MemoryStorage();
        var chapters = Fixture.TwoChapters();
        var s = new GameSession(chapters, new SaveService(storage));
        s.StartNewLife();
        Fixture.FindAndLeave(s, Fixture.AllIds);
        s.Pack("home_bed");
        Fixture.LiveInRoom(s);
        s.FinishLastShot();
        s.StartNextChapter();
        Assert.That(s.Packed, Is.Empty);
        Fixture.FindAndLeave(s, new[] { "college_home_fence" });
        s.Pack("college_home_fence");
        Fixture.LiveInRoom(s);

        var again = new GameSession(chapters, new SaveService(storage));
        Assert.That(again.Continue(), Is.True);
        Assert.That(again.Runs.Select(r => (r.ChapterId, r.Packed.Single())),
            Is.EqualTo(new[] { ("home", "home_bed"), ("college", "college_home_fence") }));
    }

    [TestCase("")]
    [TestCase("not json")]
    [TestCase("{}")]
    [TestCase("{\"version\":1}")]
    [TestCase("{\"version\":0}")]
    [TestCase("{\"version\":\"1\"}")]
    [TestCase("[1]")]
    public void Unreadable_save_is_set_aside_and_a_new_life_can_start(string text)
    {
        var storage = new MemoryStorage { Life = text };
        var s = Fixture.Session(storage);
        Assert.That(s.SaveStatus, Is.EqualTo(SaveStatus.Corrupt));
        Assert.That(s.CanContinue, Is.False);
        Assert.That(s.Continue(), Is.False);
        s.StartNewLife();
        Assert.That(s.LastSaveSucceeded, Is.True);
        Assert.That(storage.Files[SaveService.CorruptSlot], Is.EqualTo(text));
        Reload(s, storage);
    }

    [TestCase("phase", "'Title'")]
    [TestCase("phase", "'5'")]
    [TestCase("phase", "'EndCard'")]
    [TestCase("phase", "'NewRoom'", true)]
    [TestCase("chapterId", "'mars'")]
    [TestCase("stats.health", "101")]
    [TestCase("stats.health", "null")]
    [TestCase("found", "['home_bed','home_bed']")]
    [TestCase("found", "['nothing']")]
    [TestCase("packed", "['home_bed','home_window','home_toybox','home_table']")]
    [TestCase("packed", "[7]")]
    [TestCase("lastPutBack", "{'kitchen_warmth':'home_bed'}")]
    [TestCase("lastPutBack", "{'morning_light':'home_window'}")]
    [TestCase("unpacked", "['home_fence']")]
    [TestCase("stationsDone", "['bed']")]
    [TestCase("runs", "[{'chapterId':'home','found':[],'packed':['home_bed'],'lastPutBack':{}}]")]
    [TestCase("runs", "[null]")]
    public void Impossible_state_is_rejected(string path, string value, bool valid = false)
    {
        var storage = new MemoryStorage();
        Fixture.AtPacking(storage).Pack("home_window");
        var json = JObject.Parse(storage.Life);
        json.SelectToken(path, true)!.Replace(JToken.Parse(value));
        storage.Life = json.ToString();
        var s = Fixture.Session(storage);
        Assert.That(s.SaveStatus, Is.EqualTo(valid ? SaveStatus.Ready : SaveStatus.Corrupt));
        if (!valid) Assert.That(storage.Files[SaveService.CorruptSlot], Is.EqualTo(storage.Life));
    }

    [Test]
    public void Newer_save_is_never_overwritten()
    {
        const string future = "{\"version\":2,\"anything\":true}";
        var storage = new MemoryStorage { Life = future };
        var s = Fixture.Session(storage);
        Assert.That(s.SaveStatus, Is.EqualTo(SaveStatus.Newer));
        Assert.That(s.CanContinue, Is.False);
        s.StartNewLife();
        s.Find("home_bed");
        Assert.That(s.LastSaveSucceeded, Is.False, "play goes on unsaved");
        Assert.That(storage.Files, Has.Count.EqualTo(1));
        Assert.That(storage.Life, Is.EqualTo(future));
    }

    [Test]
    public void Newer_save_appearing_mid_game_is_not_overwritten()
    {
        var storage = new MemoryStorage();
        var s = Fixture.Session(storage);
        s.StartNewLife();
        storage.Life = "{\"version\":9}";
        s.Find("home_bed");
        Assert.That(storage.Life, Is.EqualTo("{\"version\":9}"));
    }

    [Test]
    public void Failing_storage_never_stops_the_game()
    {
        var storage = new MemoryStorage { WritesFail = true };
        var s = Fixture.AtPacking(storage);
        Assert.That(s.LastSaveSucceeded, Is.False);
        storage.WritesFail = false;
        storage.ReadsFail = true;
        s.Pack("home_bed");
        Assert.That(storage.Files, Is.Empty, "unknown contents are not overwritten");
        storage.ReadsFail = false;
        s.LeaveHouse();
        Assert.That(s.LastSaveSucceeded, Is.True);
    }
}
