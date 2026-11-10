using CursedCommerce.Config;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Passe le choix de la page d'accueil (« Continuer » ou « Nouvelle partie » + difficulté) à la scène de jeu.
    /// Lancer directement la scène Game dans l'éditeur reprend la sauvegarde si elle existe.
    /// </summary>
    public static class GameSession
    {
        /// <summary>true = reprendre la sauvegarde si possible ; false = nouvelle partie.</summary>
        public static bool ContinueRequested { get; set; } = true;

        /// <summary>Difficulté choisie pour la prochaine nouvelle partie (null = celle par défaut).</summary>
        public static DifficultyProfile PendingDifficulty { get; private set; }

        /// <summary>État de départ de la scène de jeu, selon le choix du menu.</summary>
        public static RunState CreateStartState(GameConfig config)
        {
            if (ContinueRequested && SaveSystem.TryLoad(out RunState saved)) return saved;
            RunState state = RunState.CreateNew(config.economy, config.weapon);
            DifficultyProfile difficulty = PendingDifficulty != null ? PendingDifficulty : config.difficulty;
            state.difficultyId = difficulty != null ? difficulty.Id : null;
            return state;
        }

        /// <summary>Nouvelle partie dans la difficulté choisie : efface la sauvegarde existante.</summary>
        public static void RequestNewGame(DifficultyProfile difficulty)
        {
            SaveSystem.Delete();
            PendingDifficulty = difficulty;
            ContinueRequested = false;
        }

        public static void RequestContinue()
        {
            ContinueRequested = true;
        }
    }
}
