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

        private void OnValidate()
        {
            if (revealedBy == null) Debug.LogWarning($"[{name}] Indice sans outil : il ne sera jamais révélé.", this);
        }
    }
}
