using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Apparence d'un personnage : son buste (vue vendeur) et le personnage assorti en vue boutique (attente, marche,
    /// mort, regard fixe). Quand un client reçoit ce buste, il prend aussi ce corps en boutique : on le reconnaît
    /// au comptoir. Créer = Create > Cursed Commerce > Apparence de personnage, puis l'ajouter à GameConfig.characterLooks.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Apparence de personnage", fileName = "Look_")]
    public class CharacterLook : ScriptableObject
    {
        [Tooltip("Buste (256×256) auquel ce corps correspond.")]
        public Sprite portrait;

        [Tooltip("Animations du corps 32×64 en boutique (attente, marche, mort).")]
        public CharacterAnimationSet animations;

        [Tooltip("Image du personnage qui fixe le vendeur (indice discret). Vide = celle du type de client.")]
        public Sprite stareSprite;

        [Tooltip("Calque « yeux fermés » (256×256, aligné sur le buste) pour le clignement en vue vendeur. Vide = pas de clignement.")]
        public Sprite blinkSprite;

        private void OnValidate()
        {
            if (portrait == null) Debug.LogWarning($"[{name}] Apparence sans buste.", this);
            if (animations == null) Debug.LogWarning($"[{name}] Apparence sans animations.", this);
        }
    }
}
