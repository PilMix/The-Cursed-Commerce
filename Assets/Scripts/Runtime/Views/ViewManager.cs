using System;
using CursedCommerce.Controls;
using UnityEngine;

namespace CursedCommerce.Views
{
    /// <summary>Les deux vues de la scène de jeu (mécanique, pas du contenu).</summary>
    public enum ViewId
    {
        Shop,
        Counter
    }

    /// <summary>
    /// Gère la bascule entre la vue boutique et la vue vendeur.
    /// Les deux vues existent en même temps dans la scène (le temps continue pendant la vente) :
    /// basculer revient simplement à déplacer la caméra d'un ancrage à l'autre.
    /// </summary>
    public class ViewManager : MonoBehaviour
    {
        [Header("Références")]
        [Tooltip("Caméra principale (avec la Pixel Perfect Camera). Elle se déplace d'une vue à l'autre.")]
        [SerializeField] private Camera targetCamera;

        [Tooltip("Commandes du joueur (touche de bascule).")]
        [SerializeField] private GameInput input;

        [Header("Ancrages des vues")]
        [Tooltip("Centre de l'écran en vue boutique. Placer sur une position entière (pixel-perfect).")]
        [SerializeField] private Transform shopAnchor;

        [Tooltip("Centre de l'écran en vue vendeur. Placer sur une position entière (pixel-perfect).")]
        [SerializeField] private Transform counterAnchor;

        [Header("Réglages")]
        [Tooltip("Vue affichée au lancement de la scène.")]
        [SerializeField] private ViewId startView = ViewId.Shop;

        [Tooltip("Si décoché, la touche de bascule est ignorée (le jeu peut toujours changer de vue lui-même).")]
        [SerializeField] private bool allowManualSwitch = true;

        /// <summary>Vue actuellement affichée.</summary>
        public ViewId CurrentView { get; private set; }

        /// <summary>Déclenché à chaque changement de vue.</summary>
        public event Action<ViewId> ViewChanged;

        /// <summary>Autorise ou non la bascule par le joueur (ex. désactivée pendant la pause).</summary>
        public bool AllowManualSwitch
        {
            get => allowManualSwitch;
            set => allowManualSwitch = value;
        }

        public Camera TargetCamera => targetCamera;

        /// <summary>
        /// La vue vendeur est-elle accessible avec la touche de bascule ? (Branché par CounterService :
        /// seulement quand un client attend au comptoir.) Revenir à la boutique est toujours possible.
        /// </summary>
        public Func<bool> CounterViewAvailable { get; set; } = () => true;

        private void Start()
        {
            SwitchTo(startView, true);
        }

        private void Update()
        {
            if (allowManualSwitch && Time.timeScale > 0f && input != null && input.SwitchViewPressedThisFrame)
            {
                if (CurrentView == ViewId.Counter || CounterViewAvailable()) Toggle();
            }
        }

        /// <summary>Passe à l'autre vue.</summary>
        public void Toggle()
        {
            SwitchTo(CurrentView == ViewId.Shop ? ViewId.Counter : ViewId.Shop);
        }

        /// <summary>Affiche la vue demandée.</summary>
        public void SwitchTo(ViewId view, bool force = false)
        {
            if (!force && view == CurrentView) return;

            Transform anchor = view == ViewId.Shop ? shopAnchor : counterAnchor;
            if (targetCamera == null || anchor == null)
            {
                Debug.LogError($"[{name}] ViewManager : caméra ou ancrage manquant pour la vue {view}.", this);
                return;
            }

            CurrentView = view;
            Vector3 anchorPosition = anchor.position;
            Transform cameraTransform = targetCamera.transform;
            cameraTransform.position = new Vector3(anchorPosition.x, anchorPosition.y, cameraTransform.position.z);
            ViewChanged?.Invoke(view);
        }

        private void OnValidate()
        {
            if (targetCamera == null) Debug.LogWarning($"[{name}] ViewManager : caméra non assignée.", this);
            if (shopAnchor == null) Debug.LogWarning($"[{name}] ViewManager : ancrage de la vue boutique non assigné.", this);
            if (counterAnchor == null) Debug.LogWarning($"[{name}] ViewManager : ancrage de la vue vendeur non assigné.", this);
        }
    }
}
