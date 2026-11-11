using System;
using System.Collections.Generic;
using CursedCommerce.Campaign;
using CursedCommerce.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Écran plein de l'histoire : une suite de pages (texte lettre par lettre + illustration facultative).
    /// « Continuer » termine d'abord la page en cours, puis passe à la suivante ; « Passer » saute tout.
    /// </summary>
    public class StoryScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Image illustration;
        [SerializeField] private TMP_Text pageText;
        [SerializeField] private TypewriterText typewriter;
        [SerializeField] private TMP_Text pageCounter;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private Button skipButton;
        [SerializeField] private TMP_Text skipLabel;

        private readonly List<StoryPage> pages = new List<StoryPage>();
        private int index;
        private Action onFinished;

        /// <summary>L'écran d'histoire est-il ouvert ?</summary>
        public bool IsOpen => root != null && root.activeSelf;

        private void Awake()
        {
            continueButton.onClick.AddListener(Next);
            skipButton.onClick.AddListener(Finish);
            if (root != null) root.SetActive(false);
        }

        /// <summary>Affiche les pages, puis appelle <paramref name="finished"/>. Sans page : appel immédiat.</summary>
        public void Show(IEnumerable<StoryPage> storyPages, GameTexts texts, Action finished)
        {
            pages.Clear();
            if (storyPages != null)
            {
                foreach (StoryPage page in storyPages)
                {
                    if (page != null && !string.IsNullOrWhiteSpace(page.text)) pages.Add(page);
                }
            }
            if (pages.Count == 0)
            {
                finished?.Invoke();
                return;
            }
            onFinished = finished;
            continueLabel.text = texts.storyContinue;
            skipLabel.text = texts.storySkip;
            root.SetActive(true);
            index = 0;
            ShowPage();
        }

        private void ShowPage()
        {
            StoryPage page = pages[index];
            illustration.sprite = page.image;
            illustration.enabled = page.image != null;
            typewriter.Play(page.text);
            pageCounter.text = pages.Count > 1 ? (index + 1) + " / " + pages.Count : string.Empty;
        }

        private void Next()
        {
            if (typewriter.IsTyping)
            {
                typewriter.Complete();
                return;
            }
            index++;
            if (index >= pages.Count) Finish();
            else ShowPage();
        }

        private void Finish()
        {
            root.SetActive(false);
            Action callback = onFinished;
            onFinished = null;
            callback?.Invoke();
        }
    }
}
