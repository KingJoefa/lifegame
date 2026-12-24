using System;

namespace LifeGame.Core
{
    public enum SaveStatus
    {
        None,
        Ready,
        /// <summary>Not readable. It is copied aside before anything replaces it.</summary>
        Corrupt,
        /// <summary>Written by a newer version of the game. Never overwritten.</summary>
        Newer,
        /// <summary>The storage itself failed, so what is there is unknown. Never overwritten.</summary>
        Unavailable,
    }

    /// <summary>Named text slots. Read returns null when the slot is empty; Write must be atomic.</summary>
    public interface ISaveStorage
    {
        string Read(string name);
        void Write(string name, string text);
    }

    public sealed class SaveService
    {
        public const string Slot = "life";
        public const string CorruptSlot = "life.corrupt";

        private readonly ISaveStorage _storage;

        public SaveService(ISaveStorage storage) { _storage = storage; }

        public SaveStatus Load(out SaveData data)
        {
            data = null;
            try
            {
                var text = _storage.Read(Slot);
                return text == null ? SaveStatus.None : SaveData.TryParse(text, out data);
            }
            catch (Exception)
            {
                return SaveStatus.Unavailable;
            }
        }

        /// <summary>
        /// Returns false, leaving the file alone, if it is newer or cannot be checked.
        /// The file is re-read every time because another copy of the game may have written it.
        /// </summary>
        public bool Save(SaveData data)
        {
            var existing = Load(out _);
            if (existing == SaveStatus.Newer || existing == SaveStatus.Unavailable) return false;
            if (existing == SaveStatus.Corrupt && !SetAside()) return false;
            try
            {
                _storage.Write(Slot, data.ToJson());
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Copies the current file to the corrupt slot so nothing is silently lost.</summary>
        public bool SetAside()
        {
            try
            {
                _storage.Write(CorruptSlot, _storage.Read(Slot) ?? "");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
