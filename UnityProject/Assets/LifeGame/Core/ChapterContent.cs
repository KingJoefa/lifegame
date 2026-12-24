using System.Collections.Generic;
using System.Linq;

namespace LifeGame.Core
{
    /// <summary>One chapter of authored content. See docs/contracts/CONTENT.md.</summary>
    public sealed class ChapterContent
    {
        public int SchemaVersion;
        public string Id = "";
        public string DisplayName = "";
        public string Ages = "";
        public string Theme = "";
        public int MaxKept;
        public string NextChapterId = "";
        public List<MomentContent> Moments = new List<MomentContent>();
        public PackingContent Packing = new PackingContent();
        public EpilogueContent Epilogue = new EpilogueContent();
        public ChoiceContent Choice = new ChoiceContent();

        /// <summary>In JSON order, which is the order used for shelves, unpacking and echoes.</summary>
        public IEnumerable<MemoryContent> AllMemories => Moments.SelectMany(m => m.Memories);

        public MemoryContent FindMemory(string id) => AllMemories.FirstOrDefault(m => m.Id == id);

        public MomentContent MomentOf(string memoryId) =>
            Moments.FirstOrDefault(m => m.Memories.Any(x => x.Id == memoryId));
    }

    public sealed class MomentContent
    {
        public string Id = "";
        public string DisplayName = "";
        public string Function = "";
        public float LengthMetres;
        public float PlayerStartX;
        public float ExitX;
        public List<MemoryContent> Memories = new List<MemoryContent>();
    }

    public sealed class MemoryContent
    {
        public string Id = "";
        public string Verb = "";
        /// <summary>How far a draw memory is pulled. Null for every other verb.</summary>
        public float? DrawMetres;
        public float PackX;
        public string Label = "";
        public string Kind = "";
        public float X;
        public float Radius;
        public string Text = "";
        public string KeptEcho = "";
        public string ReleasedEcho = "";
        public Dictionary<string, int> Effects = new Dictionary<string, int>();
    }

    public sealed class PackingContent
    {
        public string Id = "";
        public float LengthMetres;
        public float PlayerStartX;
        public float DoorX;
    }

    public sealed class EpilogueContent
    {
        public string Id = "";
        public string DisplayName = "";
        public float LengthMetres;
        public float PlayerStartX;
        /// <summary>The last station ends the chapter.</summary>
        public List<StationContent> Stations = new List<StationContent>();
    }

    public sealed class StationContent
    {
        public string Id = "";
        public float X;
        public List<string> MemoryIds = new List<string>();
    }

    public sealed class ChoiceContent
    {
        public string Id = "";
        public string DisplayName = "";
        public string Instruction = "";
    }
}
