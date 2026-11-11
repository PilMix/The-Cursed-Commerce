using System.Collections.Generic;
using System.Text;
using CursedCommerce.Campaign;
using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Carnet du vendeur (touche J) : lettres d'Armand trouvées, bestiaire des créatures identifiées, notes sur les
    /// clients réguliers. Le jeu continue pendant qu'il est ouvert.
    /// </summary>
    public class JournalPanel : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text body;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private Button lettersTab;
        [SerializeField] private TMP_Text lettersLabel;
        [SerializeField] private Button bestiaryTab;
        [SerializeField] private TMP_Text bestiaryLabel;
        [SerializeField] private Button regularsTab;
        [SerializeField] private TMP_Text regularsLabel;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text closeLabel;

        private enum Tab { Letters, Bestiary, Regulars }

        private Tab tab = Tab.Letters;

        private void Start()
        {
            var texts = game.Config.texts;
            titleText.text = texts.journalTitle;
            lettersLabel.text = texts.journalLettersTab;
            bestiaryLabel.text = texts.journalBestiaryTab;
            regularsLabel.text = texts.journalRegularsTab;
            closeLabel.text = texts.journalClose;
            lettersTab.onClick.AddListener(() => Show(Tab.Letters));
            bestiaryTab.onClick.AddListener(() => Show(Tab.Bestiary));
            regularsTab.onClick.AddListener(() => Show(Tab.Regulars));
            closeButton.onClick.AddListener(() => root.SetActive(false));
            root.SetActive(false);
        }

        private void Update()
        {
            if (input == null || !input.JournalPressedThisFrame || Time.timeScale <= 0f || game.IsRunEnded) return;
            if (root.activeSelf) root.SetActive(false);
            else Show(tab);
        }

        private void Show(Tab newTab)
        {
            tab = newTab;
            root.SetActive(true);
            body.text = tab == Tab.Letters ? Letters() : tab == Tab.Bestiary ? Bestiary() : Regulars();
            if (scroll != null) scroll.verticalNormalizedPosition = 1f;
        }

        private string Letters()
        {
            var texts = game.Config.texts;
            CampaignDefinition campaign = game.Config.campaign;
            var found = new List<LetterDefinition>();
            if (campaign != null)
            {
                foreach (LetterDefinition letter in campaign.letters)
                {
                    if (letter != null && game.State.foundLetterIds.Contains(letter.Id)) found.Add(letter);
                }
            }
            if (found.Count == 0) return texts.journalEmptyLetters;
            found.Sort((a, b) => a.order.CompareTo(b.order));
            var sb = new StringBuilder();
            foreach (LetterDefinition letter in found)
            {
                sb.Append("<b>").Append(letter.title).Append("</b>\n").Append(letter.text).Append("\n\n");
            }
            return sb.ToString();
        }

        private string Bestiary()
        {
            var texts = game.Config.texts;
            var sb = new StringBuilder();
            foreach (CustomerTypeDefinition type in AllTypes())
            {
                if (type == null || string.IsNullOrEmpty(type.bestiaryName) || !game.State.knownCreatureIds.Contains(type.name)) continue;
                sb.Append("<b>").Append(type.bestiaryName).Append("</b>\n").Append(type.bestiaryText).Append("\n\n");
            }
            return sb.Length > 0 ? sb.ToString() : texts.journalEmptyBestiary;
        }

        private IEnumerable<CustomerTypeDefinition> AllTypes()
        {
            var traffic = game.Config.traffic;
            yield return traffic.zombieCustomer;
            yield return traffic.mimicCustomer;
            foreach (var extra in traffic.extraEntities) yield return extra?.type;
            yield return traffic.doubleCustomer;
            if (game.Config.campaign != null) yield return game.Config.campaign.peddler;
        }

        private string Regulars()
        {
            var notes = game.State.regularNotes;
            return notes.Count > 0 ? string.Join("\n\n", notes) : game.Config.texts.journalEmptyRegulars;
        }
    }
}
