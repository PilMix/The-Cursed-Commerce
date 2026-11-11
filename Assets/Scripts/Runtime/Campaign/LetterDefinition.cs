using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Campaign
{
    /// <summary>
    /// Une lettre d'Armand, à trouver pendant la partie (dans un objet racheté, ou vendue par le Colporteur).
    /// Elles se lisent dans le carnet, dans l'ordre. Créer = Create > Cursed Commerce > Lettre d'Armand,
    /// puis la glisser dans la campagne.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Lettre d'Armand", fileName = "Letter_")]
    public class LetterDefinition : ContentDefinition
    {
        [Tooltip("Titre affiché dans le carnet.")]
        public string title = "Lettre";

        [Tooltip("Ordre de découverte (la plus petite d'abord).")]
        public int order;

        [Tooltip("Texte de la lettre.")]
        [TextArea(4, 12)] public string text = "";
    }
}
