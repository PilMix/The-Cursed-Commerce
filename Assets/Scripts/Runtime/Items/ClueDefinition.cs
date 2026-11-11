using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Items
{
    /// <summary>
    /// Indice visible en mode EXAMINER avec un outil donné (ex. « Logo mal imprimé » à la loupe).
    /// Réutilisable : on le glisse dans les états des objets concernés.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Indice", fileName = "Clue_")]
    public class ClueDefinition : ScriptableObject
    {
        [Tooltip("Outil qui révèle cet indice (œil nu, loupe, lampe UV…).")]
        public ExaminationToolDefinition revealedBy;

        [Tooltip("Calque superposé à l'objet examiné. Même taille que l'image d'examen de l'objet " +
                 "(icône 32×32 par défaut), aligné dessus. Facultatif.")]
        public Sprite overlay;

        [Tooltip("Phrase affichée quand l'indice est révélé.")]
        [TextArea(1, 3)] public string description = "Quelque chose cloche.";

        [Header("Fouille")]
        [Tooltip("Où se trouve l'indice sur l'objet (0–1 : gauche→droite, bas→haut). Calculé depuis le calque " +
                 "par le menu Cursed Commerce > Calculer les zones des indices.")]
        public Vector2 hotspot = new Vector2(0.5f, 0.5f);

        [Tooltip("Taille de la zone de l'indice (fraction de la largeur de l'objet).")]
        [Range(0.02f, 0.8f)] public float hotspotRadius = 0.15f;

        private void OnValidate()
        {
            if (revealedBy == null) Debug.LogWarning($"[{name}] Indice sans outil : il ne sera jamais révélé.", this);
        }
    }
}
