using UnityEngine;
using UnityEngine.InputSystem;

namespace CursedCommerce.Controls
{
    /// <summary>
    /// Point d'accès unique aux commandes du joueur.
    /// Les touches se règlent dans l'asset d'actions (Assets/Input/GameControls), jamais dans le code :
    /// ce composant ne fait que relayer les actions qu'on lui glisse dans l'Inspector.
    /// </summary>
    public class GameInput : MonoBehaviour
    {
        [Header("Actions (glisser depuis Assets/Input/GameControls)")]
        [Tooltip("Position du curseur à l'écran, en pixels. Sert à viser.")]
        [SerializeField] private InputActionReference point;

        [Tooltip("Tirer sur la cible visée (clic gauche par défaut).")]
        [SerializeField] private InputActionReference fire;

        [Tooltip("Recharger l'arme (R par défaut).")]
        [SerializeField] private InputActionReference reload;

        [Tooltip("Basculer entre la vue boutique et la vue vendeur (Tab par défaut).")]
        [SerializeField] private InputActionReference switchView;

        [Tooltip("Ouvrir / fermer le stock en journée (I par défaut).")]
        [SerializeField] private InputActionReference inventory;

        [Tooltip("Ouvrir / fermer le menu pause (Échap par défaut).")]
        [SerializeField] private InputActionReference pause;

        [Tooltip("Avance rapide en vue boutique (F par défaut).")]
        [SerializeField] private InputActionReference fastForward;

        public bool FastForwardPressedThisFrame => WasPressed(fastForward);

        [Tooltip("Ouvrir / fermer le carnet (J par défaut).")]
        [SerializeField] private InputActionReference journal;

        public bool JournalPressedThisFrame => WasPressed(journal);

        [Tooltip("Déplacer le cœur pendant un combat de boss (flèches / ZQSD par défaut).")]
        [SerializeField] private InputActionReference move;

        [Tooltip("Valider / frapper pendant un combat de boss (Espace ou Entrée par défaut).")]
        [SerializeField] private InputActionReference confirm;

        /// <summary>Direction de déplacement (combat de boss), longueur ≤ 1.</summary>
        public Vector2 MoveVector => move != null && move.action != null ? move.action.ReadValue<Vector2>() : Vector2.zero;

        public bool ConfirmPressedThisFrame => WasPressed(confirm);

        /// <summary>Position du curseur à l'écran (pixels de la fenêtre).</summary>
        public Vector2 PointerScreenPosition => point != null ? point.action.ReadValue<Vector2>() : Vector2.zero;

        public bool FirePressedThisFrame => WasPressed(fire);
        public bool ReloadPressedThisFrame => WasPressed(reload);
        public bool SwitchViewPressedThisFrame => WasPressed(switchView);
        public bool InventoryPressedThisFrame => WasPressed(inventory);
        public bool PausePressedThisFrame => WasPressed(pause);

        private void OnEnable()
        {
            SetEnabled(point, true);
            SetEnabled(fire, true);
            SetEnabled(reload, true);
            SetEnabled(switchView, true);
            SetEnabled(inventory, true);
            SetEnabled(pause, true);
            SetEnabled(move, true);
            SetEnabled(journal, true);
            SetEnabled(fastForward, true);
            SetEnabled(confirm, true);
        }

        private void OnDisable()
        {
            SetEnabled(point, false);
            SetEnabled(fire, false);
            SetEnabled(reload, false);
            SetEnabled(switchView, false);
            SetEnabled(inventory, false);
            SetEnabled(pause, false);
            SetEnabled(move, false);
            SetEnabled(journal, false);
            SetEnabled(fastForward, false);
            SetEnabled(confirm, false);
        }

        private void OnValidate()
        {
            // Signale les références oubliées au lieu de laisser le jeu ignorer les touches en silence.
            if (point == null) Debug.LogWarning($"[{name}] GameInput : action « Point » non assignée.", this);
            if (fire == null) Debug.LogWarning($"[{name}] GameInput : action « Fire » non assignée.", this);
            if (reload == null) Debug.LogWarning($"[{name}] GameInput : action « Reload » non assignée.", this);
            if (switchView == null) Debug.LogWarning($"[{name}] GameInput : action « SwitchView » non assignée.", this);
        }

        private static bool WasPressed(InputActionReference reference)
        {
            return reference != null && reference.action != null && reference.action.WasPressedThisFrame();
        }

        private static void SetEnabled(InputActionReference reference, bool enabled)
        {
            if (reference == null || reference.action == null) return;
            if (enabled) reference.action.Enable();
            else reference.action.Disable();
        }
    }
}
