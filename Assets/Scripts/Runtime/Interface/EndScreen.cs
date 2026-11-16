using System;
using CursedCommerce.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>Écran de fin (défaite, journée perdue ou victoire) avec un ou deux boutons.</summary>
    public class EndScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button primaryButton;
        [SerializeField] private TMP_Text primaryLabel;
        [SerializeField] private Button secondaryButton;
        [SerializeField] private TMP_Text secondaryLabel;

        private Action onPrimary;
        private Action onSecondary;

        private void Awake()
        {
            primaryButton.onClick.AddListener(() => onPrimary?.Invoke());
            secondaryButton.onClick.AddListener(() => onSecondary?.Invoke());
        }

        /// <summary>Affiche l'écran. Sans <paramref name="secondaryText"/>, le second bouton est masqué.</summary>
        public void Show(EndingText ending, string primaryText, Action primaryAction, string secondaryText = null, Action secondaryAction = null)
        {
            titleText.text = ending.title;
            messageText.text = ending.message;
            primaryLabel.text = primaryText;
            onPrimary = primaryAction;
            onSecondary = secondaryAction;
            bool hasSecondary = !string.IsNullOrEmpty(secondaryText);
            secondaryButton.gameObject.SetActive(hasSecondary);
            if (hasSecondary) secondaryLabel.text = secondaryText;
            if (!gameObject.activeSelf) CursedCommerce.Core.AudioManager.Play(a => a.endSting);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
