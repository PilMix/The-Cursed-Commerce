using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Items
{
    /// <summary>Outil du mode EXAMINER (œil nu, loupe, lampe UV…). Chaque indice déclare l'outil qui le révèle.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Outil d'examen", fileName = "Tool_")]
    public class ExaminationToolDefinition : ScriptableObject
    {
        [Tooltip("Nom affiché sur le bouton de l'outil.")]
        public string displayName = "Loupe";

        [Tooltip("Icône de l'outil (facultative pour le prototype).")]
        public Sprite icon;

        [Tooltip("Teinte appliquée à l'objet examiné avec cet outil (blanc = aucune ; violet pour la lampe UV).")]
        public Color objectTint = Color.white;

        [Tooltip("Ordre d'affichage des boutons (du plus petit au plus grand).")]
        public int order;

        [Header("Fouille (mini-jeu)")]
        [Tooltip("Coché : choisir l'outil lance une fouille chronométrée — on balaie l'objet avec la souris, " +
                 "et chaque indice n'apparaît que s'il reste un moment sous l'outil. Décoché : indices visibles tout de suite.")]
        public bool searchGame;

        [Tooltip("Durée d'une fouille, en secondes réelles (l'horloge de la boutique continue pendant ce temps).")]
        [Range(2f, 30f)] public float searchSeconds = 8f;

        [Tooltip("Temps à rester sur un indice pour le trouver, en secondes réelles.")]
        [Range(0.1f, 3f)] public float findHoldSeconds = 0.5f;

        [Tooltip("Rayon de l'outil autour du curseur, en unités (1 = 16 pixels).")]
        [Range(0.3f, 4f)] public float lensRadius = 1.4f;

        [Tooltip("Image de l'outil qui suit la souris (cercle de la loupe, halo de la lampe).")]
        public Sprite lensSprite;

        [Tooltip("Couleur de l'image de l'outil.")]
        public Color lensColor = Color.white;
    }
}
