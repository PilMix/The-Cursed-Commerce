using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Bulle d'infobulle unique de la scène (dans le canvas le plus haut) : elle suit la souris et affiche le texte
    /// de l'élément survolé (<see cref="HoverTooltip"/>).
    /// </summary>
    public class TooltipView : MonoBehaviour
    {
        [SerializeField] private RectTransform bubble;
        [SerializeField] private TMP_Text label;

        [Tooltip("Décalage de la bulle par rapport au curseur (pixels d'écran).")]
        [SerializeField] private Vector2 offset = new Vector2(14f, -14f);

        private static TooltipView instance;

        private void Awake()
        {
            instance = this;
            bubble.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public static void Show(string text)
        {
            if (instance == null) return;
            instance.label.text = text;
            instance.bubble.gameObject.SetActive(true);
            instance.Follow();
        }

        public static void Hide()
        {
            if (instance != null) instance.bubble.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (!bubble.gameObject.activeSelf) return;
            if (string.IsNullOrEmpty(label.text)) bubble.gameObject.SetActive(false); // jamais de bulle vide
            else Follow();
        }

        /// <summary>Place la bulle près du curseur, sans sortir de l'écran.</summary>
        private void Follow()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 position = mouse.position.ReadValue() + offset;
            Vector2 size = bubble.rect.size * bubble.lossyScale;
            if (position.x + size.x > Screen.width) position.x = Screen.width - size.x - 4f;
            if (position.y - size.y < 0f) position.y = size.y + 4f;
            bubble.position = position;
        }
    }
}
