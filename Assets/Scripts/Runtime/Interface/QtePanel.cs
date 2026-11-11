using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Affichage d'un combat en QTE : titre, consigne, cible à cliquer (placée au hasard dans une zone),
    /// barre de temps, progression, résultat.
    /// </summary>
    public class QtePanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Consigne (ex. « Clique sur la cible ! »).")]
        [SerializeField] private TMP_Text keyText;

        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text resultText;

        [Tooltip("Barre de temps : sa largeur rétrécit (pivot à gauche).")]
        [SerializeField] private RectTransform timerBar;

        [Header("Cible")]
        [Tooltip("Zone de l'écran où la cible peut apparaître.")]
        [SerializeField] private RectTransform targetArea;

        [Tooltip("Bouton de la cible (son image est remplaçable : Assets/Art/UI/qte_target.png).")]
        [SerializeField] private Button target;

        /// <summary>Déclenché quand le joueur clique sur la cible.</summary>
        public event Action TargetClicked;

        private void Awake()
        {
            target.onClick.AddListener(() => TargetClicked?.Invoke());
        }

        public void Show(string title)
        {
            titleText.text = title;
            resultText.text = string.Empty;
            HideTarget();
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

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

        /// <summary>Place la cible (position 0..1 dans la zone, taille en pixels de référence) et l'affiche.</summary>
        public void ShowTarget(Vector2 position01, float size)
        {
            var rect = (RectTransform)target.transform;
            rect.sizeDelta = new Vector2(size, size);
            Rect area = targetArea.rect;
            float x = Mathf.Lerp(area.xMin + size / 2f, area.xMax - size / 2f, position01.x);
            float y = Mathf.Lerp(area.yMin + size / 2f, area.yMax - size / 2f, position01.y);
            rect.anchoredPosition = new Vector2(x, y);
            target.gameObject.SetActive(true);
        }

        public void HideTarget() => target.gameObject.SetActive(false);
    }
}
