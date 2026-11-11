using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CursedCommerce.Config
{
    /// <summary>Réglages communs des combats en QTE (touches, pause entre deux QTE, affichage du résultat).</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Combat (QTE)", fileName = "Qte")]
    public class QteConfig : ScriptableObject
    {
        [Header("Cibles à cliquer")]
        [Tooltip("Taille de la première cible (pixels de référence, écran 640×360).")]
        [Min(8f)] public float targetSize = 40f;

        [Tooltip("Chaque cible suivante fait ce facteur × la précédente (0,85 → de plus en plus petite).")]
        [Range(0.3f, 1f)] public float targetShrinkPerStep = 0.85f;

        [Tooltip("Cliquer à côté de la cible fait-il rater le QTE ?")]
        public bool wrongClickFails = true;

        [Header("Ancien mode clavier (plus utilisé)")]
        [Tooltip("Touches de l'ancien mode QTE au clavier, conservées au cas où.")]
        public List<Key> keys = new List<Key> { Key.Space, Key.E, Key.F, Key.G };

        [Header("Rythme")]
        [Tooltip("Pause entre deux QTE (secondes réelles).")]
        [Min(0f)] public float pauseBetweenSeconds = 0.4f;

        [Tooltip("Durée d'affichage du résultat du combat avant de reprendre (secondes réelles).")]
        [Min(0f)] public float resultSeconds = 1.5f;

        private void OnValidate()
        {
            if (targetSize < 12f) Debug.LogWarning($"[{name}] Cible de QTE très petite : difficile à cliquer.", this);
        }
    }
}
