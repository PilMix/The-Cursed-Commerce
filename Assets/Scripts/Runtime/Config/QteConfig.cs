using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CursedCommerce.Config
{
    /// <summary>Réglages communs des combats en QTE (touches, pause entre deux QTE, affichage du résultat).</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Combat (QTE)", fileName = "Qte")]
    public class QteConfig : ScriptableObject
    {
        [Header("Barre de timing (combat façon Undertale)")]
        [Tooltip("Durée d'un aller du curseur sur la barre au premier coup (secondes réelles). Plus court = plus dur.")]
        [Min(0.2f)] public float barSweepSeconds = 1.3f;

        [Tooltip("Chaque coup suivant, le curseur va ce facteur × plus lentement (0,8 → 20 % plus rapide).")]
        [Range(0.3f, 1f)] public float barSpeedupPerStep = 0.82f;

        [Tooltip("Largeur de la zone à viser au premier coup (en % de la barre).")]
        [Range(5f, 80f)] public float zoneWidthPercent = 26f;

        [Tooltip("Chaque coup suivant, la zone fait ce facteur × la précédente.")]
        [Range(0.3f, 1f)] public float zoneShrinkPerStep = 0.8f;

        [Tooltip("Largeur minimale de la zone (en % de la barre).")]
        [Range(2f, 50f)] public float minZoneWidthPercent = 8f;

        [Header("Ancien mode : cibles à cliquer (plus utilisé)")]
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
            if (minZoneWidthPercent > zoneWidthPercent) Debug.LogWarning($"[{name}] Zone minimale plus large que la zone de départ.", this);
            if (targetSize < 12f) Debug.LogWarning($"[{name}] Cible de QTE très petite : difficile à cliquer.", this);
        }
    }
}
