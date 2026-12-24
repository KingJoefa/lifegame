using LifeGame.Core;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LifeGame.Tests;

public class ContentTests
{
    static IReadOnlyList<string> ErrorsAfter(Action<JObject> change)
    {
        var json = JObject.Parse(Fixture.FixtureJson);
        change(json);
        return Assert.Throws<ContentException>(() => ContentLoader.Load(json.ToString()))!.Errors;
    }

    static void Set(JObject o, string path, JToken value) => o.SelectToken(path, true)!.Replace(value);

    [TestCase("schemaVersion", "2", "schemaVersion")]
    [TestCase("maxKept", "0", "maxKept")]
    [TestCase("maxKept", "2.5", "maxKept must be a whole number")]
    [TestCase("nextChapterId", "'Bad Id'", "nextChapterId")]
    [TestCase("nextChapterId", "'home'", "nextChapterId")]
    [TestCase("theme", "''", "theme")]
    [TestCase("moments", "[]", "no moments")]
    [TestCase("moments[0].id", "'Morning-Light'", "snake_case")]
    [TestCase("moments[0].id", "'home_fence'", "more than once")]
    [TestCase("moments[0].function", "'climax'", "function")]
    [TestCase("moments[0].exitX", "13", "exitX")]
    [TestCase("moments[0].playerStartX", "-1", "playerStartX")]
    [TestCase("moments[0].memories[0].id", "'home_window'", "more than once")]
    [TestCase("moments[0].memories[0].verb", "'throw'", "verb 'throw'")]
    [TestCase("moments[0].memories[0].kind", "'approach'", "kind must be 'examine'")]
    [TestCase("moments[0].memories[0].packX", "2.6", "packX must be 2.5")]
    [TestCase("moments[0].memories[0].x", "11.5", "reachable")]
    [TestCase("moments[0].memories[0].x", "5.5", "shared")]
    [TestCase("moments[0].memories[0].x", "NaN", "finite")]
    [TestCase("moments[0].memories[0].radius", "0", "radius")]
    [TestCase("moments[0].memories[0].keptEcho", "' '", "keptEcho")]
    [TestCase("moments[0].memories[0].releasedEcho", "null", "releasedEcho must be a string")]
    [TestCase("moments[0].memories[0].effects", "{'charm':5}", "unknown stat")]
    [TestCase("moments[0].memories[0].effects", "{'health':21}", "between -20 and 20")]
    [TestCase("moments[0].memories[0].effects", "{'health':-21}", "between -20 and 20")]
    [TestCase("moments[0].memories[1].drawMetres", "0", "drawMetres must be positive")]
    [TestCase("moments[0].memories[1].drawMetres", "'far'", "drawMetres must be a finite number")]
    [TestCase("packing.doorX", "12", "before the door")]
    [TestCase("epilogue.stations[0].memoryIds", "['home_table','home_parent']", "exactly one station")]
    [TestCase("epilogue.stations[0].memoryIds[0]", "'home_fence'", "home_fence must appear")]
    [TestCase("epilogue.stations[0].memoryIds[0]", "'nobody'", "unknown memory")]
    [TestCase("epilogue.stations[0].x", "15", "inside the room")]
    [TestCase("epilogue.stations", "[]", "no stations")]
    [TestCase("choice.id", "'other'", "choice.id")]
    public void Each_contract_violation_is_named(string path, string value, string expected) =>
        Assert.That(ErrorsAfter(o => Set(o, path, JToken.Parse(value))), Has.Some.Contains(expected));

    [Test]
    public void Draw_distance_is_required_for_draws_and_forbidden_otherwise()
    {
        Assert.That(ErrorsAfter(o => ((JObject)o.SelectToken("moments[0].memories[1]")!).Remove("drawMetres")),
            Has.Some.Contains("home_window.drawMetres must be positive"));
        Assert.That(ErrorsAfter(o => o.SelectToken("moments[0].memories[0]")!["drawMetres"] = 1),
            Has.Some.Contains("home_bed.drawMetres is only for a draw"));
    }

    [Test]
    public void All_problems_are_reported_together() =>
        Assert.That(ErrorsAfter(o => { o.Remove("epilogue"); o.Remove("theme"); }), Has.Count.GreaterThan(2));

    [TestCase("")]
    [TestCase("{")]
    [TestCase("[]")]
    [TestCase("{\"id\":\"a\",\"id\":\"b\"}")]
    [TestCase("{} trailing")]
    public void Bad_json_is_a_content_error(string json) =>
        Assert.Throws<ContentException>(() => ContentLoader.Load(json));

    [Test]
    public void Chapters_cannot_share_ids()
    {
        Assert.That(ContentValidator.ValidateAll(new[] { Fixture.Home(), Fixture.Home() }), Is.Not.Empty);
        Assert.That(ContentValidator.ValidateAll(Fixture.TwoChapters()), Is.Empty);
    }

    [TestCase(2.55f, true)]
    [TestCase(2.45f, true)]
    [TestCase(2.56f, false)]
    public void Anchors_agree_within_five_centimetres(float anchor, bool ok) =>
        Assert.That(ContentValidator.AnchorAgrees(2.5f, anchor), Is.EqualTo(ok));

    [Test]
    public void Real_home_chapter_matches_the_contract_tables()
    {
        if (!File.Exists(Fixture.RealPath)) Assert.Ignore("home.json is not written yet");
        var c = ContentLoader.Load(File.ReadAllText(Fixture.RealPath));
        Assert.That(c.Id, Is.EqualTo("home"));
        Assert.That(c.MaxKept, Is.EqualTo(3));
        Assert.That(c.Moments.Select(m => (m.Id, m.LengthMetres, m.PlayerStartX, m.ExitX)), Is.EqualTo(new[]
        {
            ("morning_light", 12f, 1f, 11f), ("kitchen_warmth", 14f, 1f, 13f), ("backyard_discovery", 16f, 1f, 15f),
        }));
        Assert.That(c.AllMemories.Select(m => (m.Id, m.X)), Is.EqualTo(new[]
        {
            ("home_bed", 2.5f), ("home_window", 5.5f), ("home_toybox", 8.5f),
            ("home_table", 4f), ("home_parent", 7.5f), ("home_drawings", 11f),
            ("home_garden", 4f), ("home_fence", 9f), ("home_treehouse", 13f),
        }));
        Assert.That(c.AllMemories.Where(m => m.DrawMetres != null).Select(m => (m.Id, m.DrawMetres)),
            Is.EqualTo(new (string, float?)[] { ("home_window", 1.4f), ("home_fence", 2.5f) }));
        Assert.That((c.Packing.LengthMetres, c.Packing.PlayerStartX, c.Packing.DoorX), Is.EqualTo((16f, 1f, 15f)));
        Assert.That((c.Epilogue.LengthMetres, c.Epilogue.PlayerStartX), Is.EqualTo((14f, 1f)));
        Assert.That(c.Epilogue.Stations.Select(s => (s.Id, s.X)),
            Is.EqualTo(new[] { ("counter", 4f), ("ledge", 7.5f), ("bed", 11f) }));
    }

    [Test]
    public void Real_home_chapter_can_be_played_to_the_end()
    {
        if (!File.Exists(Fixture.RealPath)) Assert.Ignore("home.json is not written yet");
        var c = ContentLoader.Load(File.ReadAllText(Fixture.RealPath));
        var s = new GameSession(new[] { c }, new SaveService(new MemoryStorage()));
        s.StartNewLife();
        Bot.PlayThrough(s, Fixture.AllIds, Fixture.AllIds.Take(3).ToArray());
        Assert.That(s.Phase, Is.EqualTo(GamePhase.EndCard));
    }
}
