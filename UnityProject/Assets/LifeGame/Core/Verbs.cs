using System;
using System.Collections.Generic;

namespace LifeGame.Core
{
    /// <summary>One frame of input as a verb sees it.</summary>
    public readonly struct VerbInput
    {
        /// <summary>The button went down this frame. Verbs start on this, never on Held alone.</summary>
        public readonly bool Pressed;
        public readonly bool Held;
        public readonly float PlayerX;
        /// <summary>The player is not walking.</summary>
        public readonly bool Still;
        public readonly float Seconds;

        public VerbInput(bool pressed, bool held, float playerX, bool still, float seconds)
        {
            Pressed = pressed;
            Held = held;
            PlayerX = playerX;
            Still = still;
            Seconds = seconds;
        }
    }

    /// <summary>
    /// How one thing is handled. Progress lives in the verb and nothing outside resets it,
    /// so letting go or walking away can only ever pause.
    /// </summary>
    public interface IVerb
    {
        /// <summary>Instruction shown beside the object. Empty means the game says nothing.</summary>
        string Prompt { get; }
        /// <summary>0 to 1.</summary>
        float Progress { get; }
        /// <summary>The player has hold of it now.</summary>
        bool Engaged { get; }
        /// <summary>While engaged the object follows the player, who walks at half speed.</summary>
        bool MovesWithPlayer { get; }
        /// <summary>Call every frame while targeted. Returns true once, on the frame it completes.</summary>
        bool Tick(VerbInput input);
        /// <summary>Call when it stops being the target. Pauses; never loses progress.</summary>
        void Leave();
    }

    /// <summary>
    /// The only place that maps content verbs to behaviour. To add one, write an IVerb and add a
    /// row here; validator, session and saves need no change.
    /// </summary>
    public static class Verbs
    {
        // Durations are not in the content contract yet, so every memory shares these.
        public const float HoldSeconds = 1.5f;
        public const float StaySeconds = 6f;

        private static readonly Dictionary<string, (string Kind, Func<MemoryContent, IVerb> Create)> Known =
            new Dictionary<string, (string, Func<MemoryContent, IVerb>)>
            {
                { "hold", ("examine", m => new HoldVerb(HoldSeconds)) },
                { "draw", ("examine", m => new DrawVerb(m.DrawMetres.Value)) },
                { "stay", ("approach", m => new StayVerb(StaySeconds)) },
            };

        public static bool IsKnown(string verb) => Known.ContainsKey(verb);

        /// <summary>"examine" starts with a press, "approach" by being near.</summary>
        public static string KindOf(string verb) => Known[verb].Kind;

        public static IVerb Create(MemoryContent memory) => Known[memory.Verb].Create(memory);
    }

    /// <summary>Progress runs while the button is held and pauses on release.</summary>
    public sealed class HoldVerb : IVerb
    {
        private readonly float _seconds;
        private float _elapsed;

        public string Prompt { get; }
        public float Progress => Math.Min(1f, _elapsed / _seconds);
        public bool Engaged { get; private set; }
        public bool MovesWithPlayer => false;

        public HoldVerb(float seconds, string prompt = "Hold")
        {
            _seconds = seconds;
            Prompt = prompt;
        }

        public bool Tick(VerbInput input)
        {
            if (input.Pressed)
            {
                Engaged = true;
                if (Progress >= 1f) _elapsed = 0f; // done before, so this is a replay
            }
            if (!input.Held) Engaged = false;
            if (!Engaged) return false;
            _elapsed += input.Seconds;
            if (_elapsed < _seconds - 0.0001f) return false;
            _elapsed = _seconds;
            Engaged = false;
            return true;
        }

        public void Leave() => Engaged = false;
    }

    /// <summary>Hold and walk right: the object moves with the player and stays where it is let go.</summary>
    public sealed class DrawVerb : IVerb
    {
        private readonly float _metres;
        private float _drawn;
        private float _lastX;

        public string Prompt => "Hold and walk";
        public float Progress => Math.Min(1f, _drawn / _metres);
        public bool Engaged { get; private set; }
        public bool MovesWithPlayer => true;

        public DrawVerb(float metres) { _metres = metres; }

        public bool Tick(VerbInput input)
        {
            if (input.Pressed)
            {
                Engaged = true;
                _lastX = input.PlayerX;
                if (Progress >= 1f) _drawn = 0f;
            }
            if (!input.Held) Engaged = false;
            if (!Engaged) return false;
            _drawn = Math.Max(0f, _drawn + input.PlayerX - _lastX);
            _lastX = input.PlayerX;
            if (_drawn < _metres - 0.0001f) return false;
            _drawn = _metres;
            Engaged = false;
            return true;
        }

        public void Leave() => Engaged = false;
    }

    /// <summary>Stand still and the world comes to you. Moving pauses it. No prompt, by design.</summary>
    public sealed class StayVerb : IVerb
    {
        private readonly float _seconds;
        private float _elapsed;
        private bool _doneThisVisit;

        public string Prompt => "";
        public float Progress => Math.Min(1f, _elapsed / _seconds);
        public bool Engaged { get; private set; }
        public bool MovesWithPlayer => false;

        public StayVerb(float seconds) { _seconds = seconds; }

        public bool Tick(VerbInput input)
        {
            Engaged = input.Still && !_doneThisVisit;
            if (!Engaged) return false;
            _elapsed += input.Seconds;
            if (_elapsed < _seconds - 0.0001f) return false;
            _elapsed = _seconds;
            Engaged = false;
            _doneThisVisit = true;
            return true;
        }

        public void Leave()
        {
            Engaged = false;
            if (_doneThisVisit) _elapsed = 0f; // a later visit may play it again
            _doneThisVisit = false;
        }
    }
}
