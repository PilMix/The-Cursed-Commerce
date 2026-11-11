using System;
using System.IO;
using UnityEngine;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Sauvegardes de partie : <see cref="SlotCount"/> emplacements, un fichier JSON par emplacement
    /// (dossier de données du joueur). Chaque sauvegarde est écrite au début d'une journée :
    /// reprendre = recommencer au début de la dernière journée non terminée.
    /// Les méthodes sans numéro d'emplacement agissent sur <see cref="CurrentSlot"/>.
    /// </summary>
    public static class SaveSystem
    {
        /// <summary>Nombre d'emplacements de sauvegarde (choix de l'auteur : 5).</summary>
        public const int SlotCount = 5;

        private const int CurrentVersion = 1;
        private const string LegacyFileName = "save.json";
        private const string LastSlotKey = "save.lastSlot";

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
        private static int currentSlot = 1;

        /// <summary>Emplacement de la partie en cours (1 à SlotCount).</summary>
        public static int CurrentSlot
        {
            get => currentSlot;
            set => currentSlot = Mathf.Clamp(value, 1, SlotCount);
        }

        /// <summary>Dernier emplacement joué (pour « Continuer » sur la page d'accueil).</summary>
        public static int LastPlayedSlot
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(LastSlotKey, 1), 1, SlotCount);
            set
            {
                PlayerPrefs.SetInt(LastSlotKey, Mathf.Clamp(value, 1, SlotCount));
                PlayerPrefs.Save();
            }
        }

        public static string SlotPath(int slot) => Path.Combine(Directory, $"save_slot{slot}.json");

        public static string FilePath => SlotPath(CurrentSlot);

        public static bool HasSave => HasSaveIn(CurrentSlot);

        public static bool HasSaveIn(int slot)
        {
            MigrateLegacySave();
            return File.Exists(SlotPath(slot));
        }

        public static void Save(RunState state)
        {
            var file = new SaveFile { version = CurrentVersion, state = state };
            System.IO.Directory.CreateDirectory(Directory);
            File.WriteAllText(FilePath, JsonUtility.ToJson(file, true));
        }

        /// <summary>Charge la sauvegarde de l'emplacement courant. Renvoie false si elle est absente ou illisible.</summary>
        public static bool TryLoad(out RunState state) => TryLoadSlot(CurrentSlot, out state);

        /// <summary>Charge un emplacement donné (sans changer l'emplacement courant).</summary>
        public static bool TryLoadSlot(int slot, out RunState state)
        {
            state = null;
            if (!HasSaveIn(slot)) return false;
            string path = SlotPath(slot);
            try
            {
                var file = JsonUtility.FromJson<SaveFile>(File.ReadAllText(path));
                if (file == null || file.state == null) return false;
                state = file.state;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Sauvegarde illisible ({path}) : {exception.Message}");
                return false;
            }
        }

        public static void Delete() => DeleteSlot(CurrentSlot);

        public static void DeleteSlot(int slot)
        {
            string path = SlotPath(slot);
            if (File.Exists(path)) File.Delete(path);
        }

        /// <summary>Ancienne sauvegarde unique (save.json) : déplacée dans l'emplacement 1 s'il est libre.</summary>
        private static void MigrateLegacySave()
        {
            string legacy = Path.Combine(Directory, LegacyFileName);
            if (!File.Exists(legacy)) return;
            string slot1 = SlotPath(1);
            if (!File.Exists(slot1)) File.Move(legacy, slot1); // sinon on ne touche à rien
        }
    }
}
