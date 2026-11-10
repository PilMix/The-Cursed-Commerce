using CursedCommerce.Config;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Passe le choix du menu (« Continuer » ou « Recommencer ») à la scène de jeu.
    /// Lancer directement la scène Game dans l'éditeur reprend la sauvegarde si elle existe.
    /// </summary>
    public static class GameSession
    {
        /// <summary>true = reprendre la sauvegarde si possible ; false = nouvelle partie.</summary>
        public static bool ContinueRequested { get; set; } = true;

        /// <summary>État de départ de la scène de jeu, selon le choix du menu.</summary>
        public static RunState CreateStartState(GameConfig config)
        {
            if (ContinueRequested && SaveSystem.TryLoad(out RunState saved)) return saved;
            return RunState.CreateNew(config.economy, config.weapon);
        }

        /// <summary>Nouvelle partie : efface la sauvegarde existante.</summary>
        public static void RequestNewGame()
        {
            SaveSystem.Delete();
            ContinueRequested = false;
        }

        public static void RequestContinue()
        {
            ContinueRequested = true;
        }
    }
}
