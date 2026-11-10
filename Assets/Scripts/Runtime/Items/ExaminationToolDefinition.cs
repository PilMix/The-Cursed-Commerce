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
    }
}
