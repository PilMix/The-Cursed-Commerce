using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Petit mouvement de vie pour une image d'interface (ex. la créature à la fenêtre de l'accueil) : elle se balance
    /// de quelques pixels, respire, et cligne des yeux de temps en temps (image « yeux fermés » facultative).
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class UiIdleWiggle : MonoBehaviour
    {
        [Tooltip("Balancement horizontal maximal (pixels de référence).")]
        [SerializeField] private float swayPixels = 2f;

        [Tooltip("Respiration verticale maximale (pixels de référence).")]
        [SerializeField] private float bobPixels = 1f;

        [Tooltip("Durée d'un balancement complet (secondes).")]
        [Min(0.1f)] [SerializeField] private float swaySeconds = 4f;

        [Tooltip("Image « yeux fermés » (vide = pas de clignement).")]
        [SerializeField] private Sprite blinkSprite;

        [Tooltip("Temps entre deux clignements (secondes, min–max).")]
        [SerializeField] private Vector2 blinkInterval = new Vector2(2.5f, 6f);

        [Tooltip("Durée d'un clignement (secondes).")]
        [SerializeField] private float blinkSeconds = 0.14f;

        private Image image;
        private Sprite openSprite;
        private Vector2 home;
        private float blinkTimer;
        private float blinkLeft;

        private void Awake()
        {
            image = GetComponent<Image>();
            openSprite = image.sprite;
            home = ((RectTransform)transform).anchoredPosition;
            blinkTimer = Random.Range(blinkInterval.x, blinkInterval.y);
        }

        private void Update()
        {
            float t = Time.unscaledTime;
            float phase = t * Mathf.PI * 2f / swaySeconds;
            // Valeurs arrondies au pixel : le mouvement reste « pixel art ».
            float x = Mathf.Round(Mathf.Sin(phase) * swayPixels);
            float y = Mathf.Round(Mathf.Sin(phase * 2.3f) * bobPixels);
            ((RectTransform)transform).anchoredPosition = home + new Vector2(x, y);

            if (blinkSprite == null) return;
            if (blinkLeft > 0f)
            {
                blinkLeft -= Time.unscaledDeltaTime;
                if (blinkLeft <= 0f) image.sprite = openSprite;
                return;
            }
            blinkTimer -= Time.unscaledDeltaTime;
            if (blinkTimer <= 0f)
            {
                image.sprite = blinkSprite;
                blinkLeft = blinkSeconds;
                blinkTimer = Random.Range(blinkInterval.x, blinkInterval.y);
            }
        }
    }
}
