using System;
using System.IO;
using UnityEngine;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Sauvegarde unique, écrite au début de chaque journée (fichier JSON dans le dossier de données du joueur).
    /// Reprendre une partie = recommencer au début de la dernière journée non terminée.
    /// </summary>
    public static class SaveSystem
    {
        private const int CurrentVersion = 1;
        private const string FileName = "save.json";

        [Serializable]
        private class SaveFile
        {
            public int version;
            public RunState state;
        }

        /// <summary>Dossier de sauvegarde (modifiable par les tests).</summary>
        public static string Directory
        {
            get => directory ??= Application.persistentDataPath;
            set => directory = value;
        }

        private static string directory;

        public static string FilePath => Path.Combine(Directory, FileName);

        public static bool HasSave => File.Exists(FilePath);

        public static void Save(RunState state)
        {
            var file = new SaveFile { version = CurrentVersion, state = state };
            System.IO.Directory.CreateDirectory(Directory);
            File.WriteAllText(FilePath, JsonUtility.ToJson(file, true));
        }

        /// <summary>Charge la sauvegarde. Renvoie false si elle est absente ou illisible.</summary>
        public static bool TryLoad(out RunState state)
        {
            state = null;
            if (!HasSave) return false;
            try
            {
                var file = JsonUtility.FromJson<SaveFile>(File.ReadAllText(FilePath));
                if (file == null || file.state == null) return false;
                state = file.state;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Sauvegarde illisible ({FilePath}) : {exception.Message}");
                return false;
            }
        }

        public static void Delete()
        {
            if (HasSave) File.Delete(FilePath);
        }
    }
}
