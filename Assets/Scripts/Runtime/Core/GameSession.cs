using CursedCommerce.Config;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Passe le choix de la page d'accueil (emplacement, « Continuer » ou « Nouvelle partie » + difficulté)
    /// à la scène de jeu. Lancer directement la scène Game dans l'éditeur reprend l'emplacement courant s'il existe.
    /// </summary>
    public static class GameSession
    {
        /// <summary>true = reprendre la sauvegarde si possible ; false = nouvelle partie.</summary>
        public static bool ContinueRequested { get; set; } = true;

        /// <summary>Difficulté choisie pour la prochaine nouvelle partie (null = celle par défaut).</summary>
        public static DifficultyProfile PendingDifficulty { get; private set; }

        /// <summary>La prochaine nouvelle partie est-elle en mode infini ?</summary>
        public static bool PendingInfinite { get; private set; }

        /// <summary>État de départ de la scène de jeu, selon le choix du menu.</summary>
        public static RunState CreateStartState(GameConfig config)
        {
            if (ContinueRequested && SaveSystem.TryLoad(out RunState saved)) return saved;
            RunState state = RunState.CreateNew(config.economy, config.weapon);
            DifficultyProfile difficulty = PendingDifficulty != null ? PendingDifficulty : config.difficulty;
            state.difficultyId = difficulty != null ? difficulty.Id : null;
            if (difficulty != null) state.money = UnityEngine.Mathf.RoundToInt(state.money * difficulty.startingMoneyMultiplier);
            state.infinite = PendingInfinite;
            return state;
        }

        /// <summary>Nouvelle partie dans l'emplacement et la difficulté choisis : efface ce qu'il contenait.</summary>
        public static void RequestNewGame(DifficultyProfile difficulty, int slot, bool infinite = false)
        {
            SelectSlot(slot);
            SaveSystem.Delete();
            PendingDifficulty = difficulty;
            PendingInfinite = infinite;
            ContinueRequested = false;
        }

        /// <summary>Nouvelle partie dans l'emplacement courant.</summary>
        public static void RequestNewGame(DifficultyProfile difficulty) => RequestNewGame(difficulty, SaveSystem.CurrentSlot);

        /// <summary>Reprendre la partie d'un emplacement.</summary>
        public static void RequestContinue(int slot)
        {
            SelectSlot(slot);
            ContinueRequested = true;
        }

        /// <summary>Reprendre l'emplacement courant (ex. « Reprendre au début du jour N »).</summary>
        public static void RequestContinue()
        {
            ContinueRequested = true;
        }

        private static void SelectSlot(int slot)
        {
            SaveSystem.CurrentSlot = slot;
            SaveSystem.LastPlayedSlot = slot;
        }
    }
}
