using System;
using System.Collections.Generic;
using System.Linq;

namespace LifeGame.Core
{
    public enum GamePhase { Title, Moment, Packing, NewRoom, LastShot, EndCard }

    /// <summary>Where an object is. It is always in exactly one place.</summary>
    public enum Place
    {
        /// <summary>Under a dust sheet: never packable, never listed.</summary>
        Unfound,
        House,
        Box,
        NewRoom,
    }

    /// <summary>
    /// The whole game as a state machine:
    /// Title -> Moment (repeated) -> Packing -> NewRoom -> LastShot -> EndCard.
    /// Saves itself after every change, so callers cannot forget to.
    /// </summary>
    public sealed class GameSession
    {
        public const int MaxRuns = 200;

        private readonly Dictionary<string, ChapterContent> _chapters;
        private readonly string _firstChapterId;
        private readonly SaveService _saves;

        private int _momentIndex;
        private Stats _stats = new Stats();
        private List<string> _found = new List<string>();
        private List<string> _packed = new List<string>();
        private Dictionary<string, string> _lastPutBack = new Dictionary<string, string>();
        private List<string> _unpacked = new List<string>();
        private List<string> _stationsDone = new List<string>();
        private List<FinishedRun> _runs = new List<FinishedRun>();

        public GamePhase Phase { get; private set; } = GamePhase.Title;
        public ChapterContent Chapter { get; private set; }
        public Stats Stats => _stats;
        /// <summary>Everything found in this life, in the order found.</summary>
        public IReadOnlyList<string> Found => _found.AsReadOnly();
        /// <summary>What the player chose to carry out of this chapter, whether or not it is unpacked yet.</summary>
        public IReadOnlyList<string> Packed => _packed.AsReadOnly();
        /// <summary>Moment ID to the last object put back from it, if that object is still in the house.</summary>
        public IReadOnlyDictionary<string, string> LastPutBack => new Dictionary<string, string>(_lastPutBack);
        public IReadOnlyList<string> StationsDone => _stationsDone.AsReadOnly();
        /// <summary>Every finished run on this device, oldest first, across chapters and lives.</summary>
        public IReadOnlyList<FinishedRun> Runs => _runs.AsReadOnly();

        /// <summary>What was found on disk when the title was last shown.</summary>
        public SaveStatus SaveStatus { get; private set; }
        /// <summary>False when the last change could not be saved. Play continues regardless.</summary>
        public bool LastSaveSucceeded { get; private set; } = true;
        public bool CanContinue => Phase == GamePhase.Title && SaveStatus == SaveStatus.Ready;

        /// <param name="chapters">In play order. The first one starts a new life.</param>
        public GameSession(IReadOnlyList<ChapterContent> chapters, SaveService saves)
        {
            var errors = ContentValidator.ValidateAll(chapters);
            if (chapters.Count == 0) errors.Add("there are no chapters");
            if (errors.Count > 0) throw new ContentException(errors);
            _chapters = chapters.ToDictionary(c => c.Id);
            _firstChapterId = chapters[0].Id;
            _saves = saves;
            CheckSave();
        }

        public MomentContent Moment => Phase == GamePhase.Moment ? Chapter.Moments[_momentIndex] : null;

        /// <summary>Found objects of this chapter in JSON order.</summary>
        public IReadOnlyList<MemoryContent> FoundHere =>
            Chapter.AllMemories.Where(m => _found.Contains(m.Id)).ToList();

        public ChapterContent NextChapter =>
            Chapter != null && _chapters.TryGetValue(Chapter.NextChapterId, out var next) ? next : null;

        public Place PlaceOf(string memoryId)
        {
            if (!_found.Contains(memoryId)) return Place.Unfound;
            if (!_packed.Contains(memoryId)) return Place.House;
            return _unpacked.Contains(memoryId) ? Place.NewRoom : Place.Box;
        }

        // ---- Title and end card

        /// <summary>Begin or Start over. Finished runs are kept; the life in progress is not.</summary>
        public void StartNewLife()
        {
            Require(GamePhase.Title, GamePhase.EndCard);
            if (Phase == GamePhase.Title && _saves.Load(out var old) == SaveStatus.Ready && Fits(old))
                _runs = old.Runs.ToList();
            _stats = new Stats();
            _found = new List<string>();
            EnterChapter(_chapters[_firstChapterId]);
        }

        /// <summary>
        /// Resumes exactly the saved phase. A finished chapter resumes at its ending; only an
        /// explicit PackAgain reopens the choice.
        /// </summary>
        public bool Continue()
        {
            Require(GamePhase.Title);
            CheckSave(); // the file may have changed since the title appeared
            if (SaveStatus != SaveStatus.Ready || _saves.Load(out var data) != SaveStatus.Ready) return false;

            Chapter = _chapters[data.ChapterId];
            _momentIndex = Math.Max(0, Chapter.Moments.FindIndex(m => m.Id == data.MomentId));
            _stats = new Stats(data.Stats);
            _found = data.Found.ToList();
            _packed = data.Packed.ToList();
            _lastPutBack = data.LastPutBack.ToDictionary(p => p.Key, p => p.Value);
            _unpacked = data.Unpacked.ToList();
            _stationsDone = data.StationsDone.ToList();
            _runs = data.Runs.ToList();
            Phase = data.Phase;
            LastSaveSucceeded = true;
            return true;
        }

        /// <summary>Allowed from anywhere. Progress is already saved.</summary>
        public void ReturnToTitle()
        {
            Phase = GamePhase.Title;
            Chapter = null;
            CheckSave();
        }

        /// <summary>Back to the packing room with the same found objects and an empty box.</summary>
        public void PackAgain()
        {
            Require(GamePhase.EndCard);
            ClearBox();
            Phase = GamePhase.Packing;
            Save();
        }

        public void StartNextChapter()
        {
            Require(GamePhase.EndCard);
            EnterChapter(NextChapter ?? throw new InvalidOperationException("there is no next chapter"));
        }

        // ---- Moment

        /// <summary>
        /// Finds a memory in the current moment. Returns true only the first time;
        /// handling it again is allowed but never repeats its effects.
        /// </summary>
        public bool Find(string memoryId)
        {
            Require(GamePhase.Moment);
            var memory = Moment.Memories.FirstOrDefault(m => m.Id == memoryId)
                ?? throw new ArgumentException("'" + memoryId + "' is not in moment '" + Moment.Id + "'");
            if (_found.Contains(memoryId)) return false;
            _found.Add(memoryId);
            _stats.Apply(memory.Effects);
            Save();
            return true;
        }

        /// <summary>One-way: there is no method to go back.</summary>
        public void LeaveMoment()
        {
            Require(GamePhase.Moment);
            if (_momentIndex + 1 < Chapter.Moments.Count) _momentIndex++;
            else Phase = GamePhase.Packing;
            Save();
        }

        // ---- Packing

        /// <summary>Returns false, changing nothing, when the box is full.</summary>
        public bool Pack(string memoryId)
        {
            Require(GamePhase.Packing);
            RequirePlace(memoryId, Place.House);
            if (_packed.Count >= Chapter.MaxKept) return false;
            _packed.Add(memoryId);
            var moment = Chapter.MomentOf(memoryId).Id;
            if (_lastPutBack.TryGetValue(moment, out var last) && last == memoryId) _lastPutBack.Remove(moment);
            Save();
            return true;
        }

        public void PutBack(string memoryId)
        {
            Require(GamePhase.Packing);
            RequirePlace(memoryId, Place.Box);
            _packed.Remove(memoryId);
            _lastPutBack[Chapter.MomentOf(memoryId).Id] = memoryId;
            Save();
        }

        /// <summary>Always allowed, including with an empty box.</summary>
        public void LeaveHouse()
        {
            Require(GamePhase.Packing);
            Phase = GamePhase.NewRoom;
            Save();
        }

        // ---- New room

        /// <summary>The next object to unpack at a station in JSON order, or null.</summary>
        public MemoryContent NextToUnpack(string stationId)
        {
            var ids = Station(stationId).MemoryIds;
            return Chapter.AllMemories.FirstOrDefault(m => ids.Contains(m.Id) && PlaceOf(m.Id) == Place.Box);
        }

        public void Unpack(string memoryId)
        {
            Require(GamePhase.NewRoom);
            RequirePlace(memoryId, Place.Box);
            _unpacked.Add(memoryId);
            Save();
        }

        /// <summary>
        /// The object whose absence a station answers: the last one put back, otherwise the first
        /// left behind in JSON order, otherwise null.
        /// </summary>
        public MemoryContent ReleasedAt(string stationId)
        {
            var ids = Station(stationId).MemoryIds;
            var left = Chapter.AllMemories.Where(m => ids.Contains(m.Id) && PlaceOf(m.Id) == Place.House).ToList();
            return left.FirstOrDefault(m => _lastPutBack.ContainsValue(m.Id)) ?? left.FirstOrDefault();
        }

        /// <summary>The everyday action, done once per station.</summary>
        public void FinishStation(string stationId)
        {
            Require(GamePhase.NewRoom);
            if (NextToUnpack(stationId) != null) throw new InvalidOperationException("unpack first");
            if (_stationsDone.Contains(stationId)) throw new InvalidOperationException("already done");
            _stationsDone.Add(stationId);
            Save();
        }

        /// <summary>The last station has been done, so the room can end.</summary>
        public bool RoomFinished => Phase == GamePhase.NewRoom && _stationsDone.Contains(Chapter.Epilogue.Stations.Last().Id);

        public void LeaveRoom()
        {
            Require(GamePhase.NewRoom);
            if (!RoomFinished) throw new InvalidOperationException("the last station is not done");
            _runs.Add(new FinishedRun(Chapter.Id, FoundHere.Select(m => m.Id), _packed, _lastPutBack));
            if (_runs.Count > MaxRuns) _runs.RemoveAt(0);
            Phase = GamePhase.LastShot;
            Save();
        }

        public void FinishLastShot()
        {
            Require(GamePhase.LastShot);
            Phase = GamePhase.EndCard;
            Save();
        }

        // ---- Internals

        private StationContent Station(string id) =>
            Chapter.Epilogue.Stations.FirstOrDefault(s => s.Id == id)
            ?? throw new ArgumentException("no station '" + id + "'");

        private void EnterChapter(ChapterContent chapter)
        {
            Chapter = chapter;
            _momentIndex = 0;
            ClearBox();
            Phase = GamePhase.Moment;
            Save();
        }

        private void ClearBox()
        {
            _packed = new List<string>();
            _lastPutBack = new Dictionary<string, string>();
            _unpacked = new List<string>();
            _stationsDone = new List<string>();
        }

        private void Require(params GamePhase[] phases)
        {
            if (!phases.Contains(Phase))
                throw new InvalidOperationException("needs phase " + string.Join(" or ", phases) + " but is in " + Phase);
        }

        private void RequirePlace(string memoryId, Place place)
        {
            if (Chapter.FindMemory(memoryId) == null || PlaceOf(memoryId) != place)
                throw new InvalidOperationException("'" + memoryId + "' is not in " + place);
        }

        private void Save()
        {
            LastSaveSucceeded = _saves.Save(new SaveData
            {
                Phase = Phase,
                ChapterId = Chapter.Id,
                MomentId = Moment?.Id ?? "",
                Stats = _stats.ToDictionary(),
                Found = _found,
                Packed = _packed,
                LastPutBack = _lastPutBack,
                Unpacked = _unpacked,
                StationsDone = _stationsDone,
                Runs = _runs,
            });
        }

        private void CheckSave()
        {
            SaveStatus = _saves.Load(out var data);
            if (SaveStatus == SaveStatus.Ready && !Fits(data)) SaveStatus = SaveStatus.Corrupt;
            // Copied now because a file that parses but does not fit would look healthy to SaveService.
            if (SaveStatus == SaveStatus.Corrupt && !_saves.SetAside()) SaveStatus = SaveStatus.Unavailable;
        }

        /// <summary>A save is untrusted input. True only if this state could have been reached by playing.</summary>
        private bool Fits(SaveData d)
        {
            if (!_chapters.TryGetValue(d.ChapterId, out var c)) return false;
            if (d.Phase == GamePhase.Moment && c.Moments.All(m => m.Id != d.MomentId)) return false;
            if (!d.Found.All(id => _chapters.Values.Any(x => x.FindMemory(id) != null))) return false;
            if (!d.Packed.All(id => d.Found.Contains(id) && c.FindMemory(id) != null)) return false;
            if (d.Packed.Count > c.MaxKept || !d.Unpacked.All(d.Packed.Contains)) return false;
            if (!d.LastPutBack.All(p => c.MomentOf(p.Value)?.Id == p.Key
                && d.Found.Contains(p.Value) && !d.Packed.Contains(p.Value))) return false;

            var stations = c.Epilogue.Stations;
            if (!d.StationsDone.All(id => stations.Any(s => s.Id == id && !s.MemoryIds.Any(
                m => d.Packed.Contains(m) && !d.Unpacked.Contains(m))))) return false;

            var started = d.Packed.Count + d.LastPutBack.Count > 0;
            var inRoom = d.Unpacked.Count + d.StationsDone.Count > 0;
            var ended = d.StationsDone.Contains(stations.Last().Id);
            switch (d.Phase)
            {
                case GamePhase.Moment: if (started || inRoom) return false; break;
                case GamePhase.Packing: if (inRoom) return false; break;
                case GamePhase.LastShot:
                case GamePhase.EndCard: if (!ended) return false; break;
            }
            return d.Runs.All(r => _chapters.TryGetValue(r.ChapterId, out var rc)
                && r.Found.All(id => rc.FindMemory(id) != null)
                && r.Packed.Count <= rc.MaxKept && r.Packed.All(r.Found.Contains)
                && r.LastPutBack.Values.All(r.Found.Contains));
        }
    }
}
