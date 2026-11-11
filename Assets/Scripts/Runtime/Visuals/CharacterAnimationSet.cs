using System.Collections.Generic;
using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Animations d'un personnage 32×64 en vue boutique : attente (respiration), marche, mort.
    /// Créer un jeu d'animations = Create > Cursed Commerce > Animations de personnage, y glisser les images
    /// dans l'ordre, puis le glisser dans un type de client (ou sur le vendeur).
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Animations de personnage", fileName = "Anim_")]
    public class CharacterAnimationSet : ScriptableObject
    {
        [Header("Attente")]
        [Tooltip("Images de l'attente / respiration, jouées en boucle quand le personnage ne bouge pas.")]
        public List<Sprite> idleFrames = new List<Sprite>();

        [Tooltip("Vitesse de l'attente, en images par seconde.")]
        [Range(0.5f, 24f)] public float idleFps = 2f;

        [Header("Marche")]
        [Tooltip("Images de la marche, jouées en boucle pendant les déplacements.")]
        public List<Sprite> walkFrames = new List<Sprite>();

        [Tooltip("Vitesse de la marche, en images par seconde.")]
        [Range(0.5f, 24f)] public float walkFps = 8f;

        [Header("Mort")]
        [Tooltip("Images de la mort, jouées une seule fois ; la dernière reste affichée.")]
        public List<Sprite> deathFrames = new List<Sprite>();

        [Tooltip("Vitesse de la mort, en images par seconde.")]
        [Range(0.5f, 24f)] public float deathFps = 6f;

        [Tooltip("Temps pendant lequel le corps reste au sol avant de disparaître, en secondes réelles.")]
        [Range(0f, 10f)] public float corpseSeconds = 1.5f;

        [Header("Réactions (jouées une fois)")]
        [Tooltip("Sursaut quand le personnage est blessé (vendeur).")]
        public List<Sprite> hurtFrames = new List<Sprite>();

        [Tooltip("Tir (vendeur qui lève son arme).")]
        public List<Sprite> shootFrames = new List<Sprite>();

        [Tooltip("Vitesse des réactions, en images par seconde.")]
        [Range(0.5f, 24f)] public float reactionFps = 6f;

        private void OnValidate()
        {
            if (idleFrames.Count == 0) Debug.LogWarning($"[{name}] Animations : aucune image d'attente.", this);
            if (walkFrames.Count == 0) Debug.LogWarning($"[{name}] Animations : aucune image de marche.", this);
        }
    }
}
