using System.IO;
using LifeGame.Core;
using UnityEngine;

namespace LifeGame.Unity
{
    public static class SaveStorage
    {
        public static ISaveStorage ForThisPlatform()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new PlayerPrefsStorage();
#else
            return new FileStorage(Application.persistentDataPath);
#endif
        }
    }

    public sealed class FileStorage : ISaveStorage
    {
        private readonly string _folder;

        public FileStorage(string folder) { _folder = folder; }

        public string Read(string name)
        {
            var path = PathOf(name);
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }

        /// <summary>Writes beside the target, then swaps, so a crash never leaves half a save.</summary>
        public void Write(string name, string text)
        {
            var path = PathOf(name);
            var temp = path + ".tmp";
            File.WriteAllText(temp, text);
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }

        private string PathOf(string name) => Path.Combine(_folder, name + ".json");
    }

    /// <summary>For web builds, where PlayerPrefs.Save writes through to the browser's database.</summary>
    public sealed class PlayerPrefsStorage : ISaveStorage
    {
        private const string Prefix = "save.";

        public string Read(string name) =>
            PlayerPrefs.HasKey(Prefix + name) ? PlayerPrefs.GetString(Prefix + name) : null;

        public void Write(string name, string text)
        {
            PlayerPrefs.SetString(Prefix + name, text);
            PlayerPrefs.Save();
        }
    }
}
