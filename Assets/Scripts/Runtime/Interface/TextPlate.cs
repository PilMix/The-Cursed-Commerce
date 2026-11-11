using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Fond sombre derrière un texte (messages, objectif…), ajusté à la taille du texte : le texte reste lisible
    /// quel que soit le décor. À placer sur un objet avec une Image, parent du texte.
    /// </summary>
    [RequireComponent(typeof(Image))]
    [ExecuteAlways]
    public class TextPlate : MonoBehaviour
    {
        [Tooltip("Texte suivi (enfant de cet objet).")]
        [SerializeField] private TMP_Text text;

        [Tooltip("Largeur maximale du fond (pixels de référence) ; le texte passe à la ligne au-delà.")]
        [SerializeField] private float maxWidth = 460f;

        [Tooltip("Marge autour du texte (pixels de référence) : horizontale, verticale.")]
        [SerializeField] private Vector2 padding = new Vector2(8f, 3f);

        private Image image;
        private string lastText;
        private bool lastShown;

        private void OnEnable()
        {
            image = GetComponent<Image>();
            lastText = null;
        }

        private void LateUpdate()
        {
            if (text == null) return;
            bool shown = text.gameObject.activeSelf && !string.IsNullOrEmpty(text.text);
            if (image.enabled != shown) image.enabled = shown;
            if (!shown || (text.text == lastText && shown == lastShown)) return;
            lastText = text.text;
            lastShown = shown;

            Vector2 size = text.GetPreferredValues(text.text, maxWidth - padding.x * 2f, 0f);
            var rect = (RectTransform)transform;
            rect.sizeDelta = new Vector2(Mathf.Min(maxWidth, size.x + padding.x * 2f), size.y + padding.y * 2f);
            var textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(padding.x, padding.y);
            textRect.offsetMax = new Vector2(-padding.x, -padding.y);
        }
    }
}
