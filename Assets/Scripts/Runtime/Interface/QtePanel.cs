using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Écran de combat façon Undertale : fond noir, la créature au centre, et une barre de timing en dessous
    /// (zone à viser + curseur qui va et vient). Barre de temps, progression et résultat.
    /// </summary>
    public class QtePanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Consigne (ex. « ESPACE ou CLIC quand le curseur est dans la zone ! »).")]
        [SerializeField] private TMP_Text keyText;

        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text resultText;

        [Tooltip("Barre de temps : sa largeur rétrécit (pivot à gauche).")]
        [SerializeField] private RectTransform timerBar;

        [Header("Créature")]
        [Tooltip("Buste de la créature affiché au centre de l'écran noir.")]
        [SerializeField] private Image monster;

        [Header("Barre de timing")]
        [Tooltip("Intérieur de la barre (la zone et le curseur sont placés dedans).")]
        [SerializeField] private RectTransform barArea;
        [SerializeField] private RectTransform zone;
        [SerializeField] private RectTransform cursor;

        [Tooltip("Amplitude de la secousse de la créature quand elle est touchée (pixels de référence).")]
        [SerializeField] private float hitShake = 6f;

        private Vector2 monsterHome;
        private float shakeTimer;
        private float flashTimer;
        private Color flashColor;

        private void Awake()
        {
            if (monster != null) monsterHome = monster.rectTransform.anchoredPosition;
        }

        public void Show(string title)
        {
            titleText.text = title;
            resultText.text = string.Empty;
            shakeTimer = flashTimer = 0f;
            if (monster != null)
            {
                monster.rectTransform.anchoredPosition = monsterHome;
                monster.color = Color.white;
            }
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        public void SetMonster(Sprite sprite)
        {
            if (monster == null) return;
            monster.sprite = sprite;
            monster.enabled = sprite != null;
        }

        public void SetPrompt(string prompt, string progress)
        {
            keyText.text = prompt;
            progressText.text = progress;
        }

        public void SetTimer(float fraction)
        {
            timerBar.localScale = new Vector3(Mathf.Clamp01(fraction), 1f, 1f);
        }

        public void SetResult(string text) => resultText.text = text;

        /// <summary>Place la zone à viser (centre et largeur de 0 à 1) et affiche la barre.</summary>
        public void SetZone(float center, float width)
        {
            zone.anchorMin = new Vector2(center - width / 2f, 0f);
            zone.anchorMax = new Vector2(center + width / 2f, 1f);
            zone.offsetMin = zone.offsetMax = Vector2.zero;
            barArea.gameObject.SetActive(true);
        }

        public void SetCursor(float position01)
        {
            cursor.anchorMin = new Vector2(position01, 0f);
            cursor.anchorMax = new Vector2(position01, 1f);
            cursor.anchoredPosition = Vector2.zero;
        }

        public void HideBar() => barArea.gameObject.SetActive(false);

        /// <summary>La créature est touchée : secousse et flash blanc.</summary>
        public void MonsterHit()
        {
            shakeTimer = 0.35f;
            Flash(new Color(1f, 1f, 1f, 0.4f));
        }

        /// <summary>Le vendeur est touché : la créature rougit un instant.</summary>
        public void PlayerHit() => Flash(new Color(1f, 0.25f, 0.25f, 1f));

        private void Flash(Color color)
        {
            flashTimer = 0.3f;
            flashColor = color;
        }

        private void Update()
        {
            if (monster == null) return;
            float dt = Time.unscaledDeltaTime;
            if (shakeTimer > 0f)
            {
                shakeTimer -= dt;
                monster.rectTransform.anchoredPosition = monsterHome +
                    (shakeTimer > 0f ? new Vector2(Random.Range(-hitShake, hitShake), Random.Range(-hitShake, hitShake) * 0.5f) : Vector2.zero);
            }
            if (flashTimer > 0f)
            {
                flashTimer -= dt;
                monster.color = flashTimer > 0f ? flashColor : Color.white;
            }
        }
    }
}
