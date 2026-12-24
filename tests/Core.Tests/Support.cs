using System.Runtime.CompilerServices;
using LifeGame.Core;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LifeGame.Tests;

/// <summary>Storage in memory. Set Broken to simulate a failing disk.</summary>
sealed class MemoryStorage : ISaveStorage
{
    public readonly Dictionary<string, string> Files = new();
    public bool ReadsFail, WritesFail;

    public string Read(string name) =>
        ReadsFail ? throw new IOException("read") : Files.GetValueOrDefault(name)!;

    public void Write(string name, string text)
    {
        if (WritesFail) throw new IOException("write");
        Files[name] = text;
    }

    public string Life { get => Files[SaveService.Slot]; set => Files[SaveService.Slot] = value; }
}

static class Fixture
{
    public static readonly string Root = FindRoot();
    public static string FixtureJson => File.ReadAllText(Path.Combine(Root, "tests/fixtures/home.json"));
    public static string RealPath => Path.Combine(Root, "UnityProject/Assets/LifeGame/Resources/Content/home.json");

    public static ChapterContent Home() => ContentLoader.Load(FixtureJson);
    public static GameSession Session(MemoryStorage storage) => new(new[] { Home() }, new SaveService(storage));

    static string FindRoot([CallerFilePath] string here = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "../.."));

    /// <summary>A second chapter made by renaming every ID in the fixture.</summary>
    public static ChapterContent[] TwoChapters()
    {
        var first = JObject.Parse(FixtureJson);
        first["nextChapterId"] = "college";
        var ids = first.SelectTokens("$..id").Select(t => (string)t!).Distinct().ToHashSet();
        var second = JObject.Parse(FixtureJson);
        foreach (var v in second.Descendants().OfType<JValue>().Where(v => v.Value is string s && ids.Contains(s)).ToList())
            v.Value = (string)v! == "home" ? "college" : "college_" + (string)v!;
        return new[] { ContentLoader.Load(first.ToString()), ContentLoader.Load(second.ToString()) };
    }

    public static readonly string[] AllIds = Home().AllMemories.Select(m => m.Id).ToArray();

    /// <summary>To the packing room without walking.</summary>
    public static GameSession AtPacking(MemoryStorage storage, IEnumerable<string>? find = null)
    {
        var s = Session(storage);
        s.StartNewLife();
        FindAndLeave(s, find ?? AllIds);
        return s;
    }

    public static void FindAndLeave(GameSession s, IEnumerable<string> find)
    {
        while (s.Phase == GamePhase.Moment)
        {
            foreach (var m in s.Moment.Memories.Where(m => find.Contains(m.Id))) s.Find(m.Id);
            s.LeaveMoment();
        }
    }

    public static void LiveInRoom(GameSession s)
    {
        s.LeaveHouse();
        foreach (var st in s.Chapter.Epilogue.Stations)
        {
            while (s.NextToUnpack(st.Id) is { } m) s.Unpack(m.Id);
            s.FinishStation(st.Id);
        }
        s.LeaveRoom();
    }

    /// <summary>Everything that must survive a save and reload.</summary>
    public static string Describe(GameSession s) => string.Join("\n",
        s.Phase, s.Chapter?.Id, s.Moment?.Id,
        string.Join(",", Stats.Keys.Select(k => k + s.Stats[k])),
        string.Join(",", s.Found), string.Join(",", s.Packed),
        string.Join(",", s.LastPutBack.OrderBy(p => p.Key)),
        string.Join(",", AllIds.Select(s.PlaceOf)), string.Join(",", s.StationsDone),
        string.Join("|", s.Runs.Select(r => r.ChapterId + ":" + string.Join(",", r.Found) + ":"
            + string.Join(",", r.Packed) + ":" + string.Join(",", r.LastPutBack))));
}

/// <summary>Plays using only what a person has: left, right and one button.</summary>
sealed class Bot
{
    const float Dt = 1f / 60f;
    public readonly List<string> Lines = new();
    readonly ScenePlay _play;
    readonly bool _toggle;
    bool _held;

    public Bot(ScenePlay play, bool toggle = false)
    {
        _play = play;
        _toggle = toggle;
        play.HoldIsToggle = toggle;
    }

    public void Step(float axis, bool held)
    {
        var before = _play.Line;
        _play.Tick(axis, held && !_held, held, Dt);
        _held = held;
        if (_play.Line != before && _play.Line != "") Lines.Add(_play.Line);
    }

    public void WalkTo(float x)
    {
        for (var i = 0; i < 5000 && !_play.Finished && Math.Abs(_play.PlayerX - x) > 0.05f; i++)
            Step(Math.Sign(x - _play.PlayerX), false);
        for (var i = 0; i < 30 && !_play.Finished; i++) Step(0, false);
    }

    /// <summary>Works the current target until its verb completes once.</summary>
    public void Use()
    {
        var verb = _play.Target?.Verb ?? throw new InvalidOperationException("nothing in range at " + _play.PlayerX);
        if (verb is StayVerb)
        {
            for (var i = 0; i < 600 && _play.Line == ""; i++) Step(0, false);
            return;
        }
        var axis = verb.MovesWithPlayer ? 1 : 0;
        Step(0, true);
        for (var i = 0; i < 600 && verb.Engaged && !_play.Finished; i++) Step(axis, !_toggle);
        Assert.That(verb.Progress, Is.EqualTo(1f), "verb finished");
        Step(0, false);
    }

    public void UseAt(float x) { WalkTo(x); Use(); }

    /// <summary>Title to end card. Returns each scene's lines.</summary>
    public static List<string> PlayThrough(GameSession s, string[] find, string[] pack, bool toggle = false)
    {
        var lines = new List<string>();
        while (s.Phase == GamePhase.Moment)
        {
            var moment = s.Moment;
            var bot = new Bot(new MomentPlay(s), toggle);
            foreach (var m in moment.Memories.Where(m => find.Contains(m.Id))) bot.UseAt(m.X);
            bot.WalkTo(moment.ExitX + 1);
            lines.AddRange(bot.Lines);
        }
        lines.AddRange(PackAndLive(s, pack, toggle));
        return lines;
    }

    public static List<string> PackAndLive(GameSession s, string[] pack, bool toggle = false)
    {
        Assert.That(s.Phase, Is.EqualTo(GamePhase.Packing));
        var packing = new Bot(new PackingPlay(s), toggle);
        foreach (var m in s.FoundHere.Where(m => pack.Contains(m.Id))) packing.UseAt(m.PackX);
        packing.UseAt(s.Chapter.Packing.DoorX);
        Assert.That(s.Phase, Is.EqualTo(GamePhase.NewRoom));

        var room = new Bot(new NewRoomPlay(s), toggle);
        foreach (var st in s.Chapter.Epilogue.Stations)
        {
            room.WalkTo(st.X);
            while (room._play.Target != null && !room._play.Finished) room.Use();
        }
        for (var i = 0; i < 5 && !room._play.Finished; i++) { room.Step(0, true); room.Step(0, false); }
        Assert.That(s.Phase, Is.EqualTo(GamePhase.LastShot));
        s.FinishLastShot();
        return room.Lines;
    }
}
