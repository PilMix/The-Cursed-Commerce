using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>
    /// Indice visible sur le visage d'un client en vue vendeur (sueur, tic, yeux jaunes…).
    /// C'est un calque 128×128 aligné sur les bustes, éventuellement clignotant.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Indice de visage", fileName = "Tell_")]
    public class TellDefinition : ScriptableObject
    {
        [Tooltip("Nom de l'indice (pour l'éditeur).")]
        public string displayName = "Sueur";

        [Tooltip("Comment le bestiaire décrit cet indice (vide = son nom). Ex. « sueur froide sur le front ».")]
        public string bestiaryNote = "";

        /// <summary>Texte de l'indice dans le bestiaire.</summary>
        public string BestiaryText => string.IsNullOrEmpty(bestiaryNote) ? displayName : bestiaryNote;

        [Tooltip("Calque 128×128 superposé au buste (même cadrage que les bustes).")]
        public Sprite overlay;

        [Header("Clignotement")]
        [Tooltip("Si coché, l'indice n'apparaît que par intermittence (ex. yeux jaunes très brefs).")]
        public bool blinks;

        [Tooltip("Durée d'apparition, en secondes réelles.")]
        [Min(0.05f)] public float visibleSeconds = 0.25f;

        [Tooltip("Durée de disparition entre deux apparitions, en secondes réelles (tirée entre min et max).")]
        public Vector2 hiddenSeconds = new Vector2(2f, 4f);

        private void OnValidate()
        {
            if (overlay == null) Debug.LogWarning($"[{name}] Indice de visage sans calque.", this);
            if (hiddenSeconds.x > hiddenSeconds.y) Debug.LogError($"[{name}] Disparition : min > max.", this);
        }
    }
}
