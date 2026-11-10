using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CursedCommerce.Config
{
    /// <summary>Réglages communs des combats en QTE (touches, pause entre deux QTE, affichage du résultat).</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Combat (QTE)", fileName = "Qte")]
    public class QteConfig : ScriptableObject
    {
        [Tooltip("Touches possibles pour un QTE (position physique du clavier ; le jeu affiche le nom selon " +
                 "la disposition du joueur, AZERTY ou QWERTY).")]
        public List<Key> keys = new List<Key> { Key.Space, Key.E, Key.F, Key.G };

        [Tooltip("Appuyer sur une mauvaise touche fait-il rater le QTE ?")]
        public bool wrongKeyFails = true;

        [Tooltip("Pause entre deux QTE (secondes réelles).")]
        [Min(0f)] public float pauseBetweenSeconds = 0.4f;

        [Tooltip("Durée d'affichage du résultat du combat avant de reprendre (secondes réelles).")]
        [Min(0f)] public float resultSeconds = 1.5f;

        private void OnValidate()
        {
            if (keys.Count == 0) Debug.LogError($"[{name}] Aucune touche de QTE.", this);
        }
    }
}
