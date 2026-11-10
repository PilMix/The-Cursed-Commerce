using TMPro;
using UnityEngine;

namespace CursedCommerce.Interface
{
    /// <summary>Affichage d'un combat en QTE : titre, touche à presser, barre de temps, progression, résultat.</summary>
    public class QtePanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text keyText;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text resultText;

        [Tooltip("Barre de temps : sa largeur rétrécit (pivot à gauche).")]
        [SerializeField] private RectTransform timerBar;

        public void Show(string title)
        {
            titleText.text = title;
            resultText.text = string.Empty;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        public void SetPrompt(string key, string progress)
        {
            keyText.text = key;
            progressText.text = progress;
        }

        public void SetTimer(float fraction)
        {
            timerBar.localScale = new Vector3(Mathf.Clamp01(fraction), 1f, 1f);
        }

        public void SetResult(string text) => resultText.text = text;
    }
}
