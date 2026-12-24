using System;
using System.Collections.Generic;
using System.Linq;

namespace LifeGame.Core
{
    /// <summary>One place in a scene where the player can do something.</summary>
    public sealed class Spot
    {
        public string Id { get; }
        public float X { get; }
        public float Radius { get; }
        public IVerb Verb { get; internal set; }
        /// <summary>Name shown with the prompt.</summary>
        public string Label { get; internal set; }
        /// <summary>Where the object can be grabbed. Differs from X only for a half-finished Draw.</summary>
        public float HandleX { get; internal set; }

        internal Spot(string id, float x, float radius, IVerb verb, string label)
        {
            Id = id;
            X = HandleX = x;
            Radius = radius;
            Verb = verb;
            Label = label;
        }

        internal float DistanceTo(float playerX) => Math.Min(Math.Abs(X - playerX), Math.Abs(HandleX - playerX));
        internal bool Near(float playerX) => DistanceTo(playerX) <= Radius;
        internal bool Usable(float playerX) => Verb != null && Near(playerX);
    }

    /// <summary>
    /// Walking and handling things in one scene with left, right and one button.
    /// Unity feeds input to Tick and draws the public state; it makes no decisions of its own.
    /// </summary>
    public abstract class ScenePlay
    {
        public const float WalkSpeed = 1.3f;
        private const float Acceleration = 6.5f;

        private readonly float _maxX;
        private float _velocity;
        private bool _toggledOn;
        private Spot _lineSpot;

        protected readonly GameSession Session;
        private readonly List<Spot> _spots = new List<Spot>();

        public IReadOnlyList<Spot> Spots => _spots;
        public float PlayerX { get; private set; }
        /// <summary>What the button would act on now, or null.</summary>
        public Spot Target { get; private set; }
        /// <summary>Text on screen, or empty. It stays until the player walks off or presses the button.</summary>
        public string Line { get; private set; } = "";
        /// <summary>The session has moved to another phase and this object is done.</summary>
        public bool Finished { get; protected set; }
        /// <summary>Accessibility: press to start holding, press again to stop.</summary>
        public bool HoldIsToggle { get; set; }

        protected ScenePlay(GameSession session, float startX, float maxX)
        {
            Session = session;
            PlayerX = startX;
            _maxX = maxX;
        }

        public void Tick(float axis, bool pressed, bool held, float seconds)
        {
            if (Finished) return;
            if (HoldIsToggle)
            {
                if (pressed) _toggledOn = !_toggledOn;
                pressed = pressed && _toggledOn;
                held = _toggledOn;
            }

            axis = Math.Max(-1f, Math.Min(1f, axis));
            Walk(axis, seconds);
            Retarget();
            if (pressed || _lineSpot == null || !_lineSpot.Near(PlayerX)) ClearLine();

            var spot = Target;
            if (spot != null)
            {
                var still = axis == 0f && Math.Abs(_velocity) < 0.05f;
                var done = spot.Verb.Tick(new VerbInput(pressed, held, PlayerX, still, seconds));
                if (spot.Verb.MovesWithPlayer && spot.Verb.Engaged) spot.HandleX = PlayerX;
                if (done)
                {
                    spot.HandleX = spot.X;
                    OnCompleted(spot);
                }
            }
            if (Target == null || Target.Verb == null || !Target.Verb.Engaged) _toggledOn = false;
            AfterTick();
        }

        protected Spot AddSpot(string id, float x, float radius, IVerb verb, string label)
        {
            var spot = new Spot(id, x, radius, verb, label);
            _spots.Add(spot);
            return spot;
        }

        protected void ShowLine(Spot spot, string text)
        {
            _lineSpot = spot;
            Line = text;
        }

        private void ClearLine()
        {
            _lineSpot = null;
            Line = "";
        }

        protected abstract void OnCompleted(Spot spot);

        protected virtual void AfterTick() { }

        private void Walk(float axis, float seconds)
        {
            var drawing = Target?.Verb != null && Target.Verb.MovesWithPlayer && Target.Verb.Engaged;
            var wanted = axis * WalkSpeed * (drawing ? 0.5f : 1f);
            var step = Acceleration * seconds;
            _velocity += Math.Max(-step, Math.Min(step, wanted - _velocity));
            var x = PlayerX + _velocity * seconds;
            PlayerX = Math.Max(0f, Math.Min(_maxX, x));
            if (PlayerX != x) _velocity = 0f;
        }

        private void Retarget()
        {
            // Something in hand stays the target; a drawn object may leave its radius.
            if (Target?.Verb != null && Target.Verb.Engaged
                && (Target.Verb.MovesWithPlayer || Target.Usable(PlayerX))) return;
            var nearest = _spots.Where(s => s.Usable(PlayerX)).OrderBy(s => s.DistanceTo(PlayerX)).FirstOrDefault();
            if (nearest == Target) return;
            Target?.Verb?.Leave();
            Target = nearest;
        }
    }

    /// <summary>One moment of a chapter. Walking to the exit leaves it.</summary>
    public sealed class MomentPlay : ScenePlay
    {
        private readonly MomentContent _moment;

        public MomentPlay(GameSession session)
            : base(session, session.Moment.PlayerStartX, session.Moment.ExitX)
        {
            _moment = session.Moment;
            foreach (var m in _moment.Memories) AddSpot(m.Id, m.X, m.Radius, Verbs.Create(m), m.Label);
        }

        /// <summary>
        /// How finished the object should look, 0 to 1. A found one stays finished, also after
        /// reloading, except while it is being handled again.
        /// </summary>
        public float ShownProgress(Spot spot) =>
            spot.Verb.Engaged || spot.Verb.Progress > 0f ? spot.Verb.Progress
            : Session.Found.Contains(spot.Id) ? 1f : 0f;

        protected override void OnCompleted(Spot spot)
        {
            Session.Find(spot.Id);
            ShowLine(spot, _moment.Memories.First(m => m.Id == spot.Id).Text);
        }

        protected override void AfterTick()
        {
            if (PlayerX < _moment.ExitX) return;
            Finished = true;
            Session.LeaveMoment();
        }
    }

    /// <summary>The packing room, where the choice is made with the same walk and hold.</summary>
    public sealed class PackingPlay : ScenePlay
    {
        public const string DoorId = "door";
        public const string FullLine = "Full. Put one back first.";
        private const float PackSeconds = 0.6f;
        private const float DoorSeconds = 1.5f;
        private const float DoorRadius = 1f;

        private readonly Spot _door;

        public PackingPlay(GameSession session)
            : base(session, session.Chapter.Packing.PlayerStartX, session.Chapter.Packing.DoorX)
        {
            // Half the shelf spacing, so each place owns the floor in front of it.
            foreach (var m in session.FoundHere)
                AddSpot(m.Id, m.PackX, ContentValidator.PackSpacing / 2f, PackVerb(m.Id), m.Label);
            _door = AddSpot(DoorId, session.Chapter.Packing.DoorX, DoorRadius,
                new HoldVerb(DoorSeconds, "Hold to leave"), "");
            UpdateDoor();
        }

        /// <summary>The choice instruction, until the first object is packed.</summary>
        public string Instruction =>
            Session.Phase == GamePhase.Packing && Session.Packed.Count == 0 && Session.LastPutBack.Count == 0
                ? Session.Chapter.Choice.Instruction : "";

        protected override void OnCompleted(Spot spot)
        {
            if (spot == _door)
            {
                Finished = true;
                Session.LeaveHouse();
                return;
            }
            if (Session.PlaceOf(spot.Id) == Place.Box) Session.PutBack(spot.Id);
            else if (!Session.Pack(spot.Id)) ShowLine(spot, FullLine);
            spot.Verb = PackVerb(spot.Id);
            UpdateDoor();
        }

        private IVerb PackVerb(string id) =>
            new HoldVerb(PackSeconds, Session.PlaceOf(id) == Place.Box ? "Hold to put back" : "Hold to pack");

        private void UpdateDoor()
        {
            var names = Session.FoundHere.Where(m => Session.Packed.Contains(m.Id)).Select(m => m.Label).ToList();
            _door.Label = names.Count == 0 ? "Leave with an empty box" : "Leave with: " + string.Join(", ", names);
        }
    }

    /// <summary>The epilogue room. Each station: unpack its objects, then one everyday action.</summary>
    public sealed class NewRoomPlay : ScenePlay
    {
        private const float StationRadius = 1.2f;
        private const float UnpackSeconds = 0.6f;
        private const float ActionSeconds = 1f;

        // Not in the content contract yet. Unknown stations fall back to "Rest".
        private static readonly Dictionary<string, string> Actions = new Dictionary<string, string>
        {
            { "counter", "Eat and wash up" }, { "ledge", "Sit at the window" }, { "bed", "Lie down" },
        };

        public NewRoomPlay(GameSession session)
            : base(session, session.Chapter.Epilogue.PlayerStartX, session.Chapter.Epilogue.LengthMetres)
        {
            foreach (var s in session.Chapter.Epilogue.Stations) Prepare(AddSpot(s.Id, s.X, StationRadius, null, ""));
        }

        protected override void OnCompleted(Spot spot)
        {
            var memory = Session.NextToUnpack(spot.Id);
            if (memory != null)
            {
                Session.Unpack(memory.Id);
                ShowLine(spot, memory.KeptEcho);
            }
            else
            {
                var released = Session.ReleasedAt(spot.Id);
                Session.FinishStation(spot.Id);
                if (released != null) ShowLine(spot, released.ReleasedEcho);
            }
            Prepare(spot);
        }

        protected override void AfterTick()
        {
            // The last line stays until the player lets it go. Also covers reloading at that point.
            if (!Session.RoomFinished || Line != "") return;
            Finished = true;
            Session.LeaveRoom();
        }

        private void Prepare(Spot spot)
        {
            var next = Session.NextToUnpack(spot.Id);
            if (next != null)
            {
                spot.Verb = new HoldVerb(UnpackSeconds, "Hold to unpack");
                spot.Label = next.Label;
            }
            else if (!Session.StationsDone.Contains(spot.Id))
            {
                spot.Verb = new HoldVerb(ActionSeconds, "Hold");
                spot.Label = Session.Packed.Count == 0 && spot.Id == "ledge" ? "Sit on the empty box"
                    : Actions.TryGetValue(spot.Id, out var action) ? action : "Rest";
            }
            else
            {
                spot.Verb = null;
                spot.Label = "";
            }
        }
    }
}
