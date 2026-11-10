using TMPro;
using UnityEngine;

namespace CursedCommerce.Interface
{
    /// <summary>Affiche un texte lettre par lettre, comme si le personnage parlait.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class TypewriterText : MonoBehaviour
    {
        [Tooltip("Vitesse d'apparition, en lettres par seconde réelle.")]
        [Min(1f)] [SerializeField] private float charactersPerSecond = 35f;

        [Tooltip("Pause supplémentaire après un signe de ponctuation (. , ! ? …), en secondes réelles.")]
        [Min(0f)] [SerializeField] private float punctuationPause = 0.12f;

        private TMP_Text label;
        private float timer;
        private int visible;
        private int total;
        private string current = string.Empty;

        /// <summary>Le texte est-il encore en train de s'écrire ?</summary>
        public bool IsTyping => visible < total;

        private void Awake()
        {
            label = GetComponent<TMP_Text>();
        }

        /// <summary>Lance l'écriture progressive d'un nouveau texte.</summary>
        public void Play(string text)
        {
            if (label == null) label = GetComponent<TMP_Text>();
            // Textes sans balises : le nombre de lettres affichées = la longueur de la chaîne
            // (fonctionne même si le panneau est masqué au moment de l'appel).
            label.text = text;
            current = text ?? string.Empty;
            total = current.Length;
            visible = 0;
            timer = 0f;
            label.maxVisibleCharacters = 0;
        }

        /// <summary>Petit son de voix toutes les N lettres (pas sur les espaces).</summary>
        private void PlayVoice(char letter)
        {
            Core.AudioManager audio = Core.AudioManager.Instance;
            if (audio == null || audio.Config == null || char.IsWhiteSpace(letter)) return;
            if (visible % Mathf.Max(1, audio.Config.blipEveryCharacters) == 0) audio.PlayBlip();
        }

        /// <summary>Affiche tout le texte immédiatement.</summary>
        public void Complete()
        {
            visible = total;
            if (label != null) label.maxVisibleCharacters = int.MaxValue;
        }

        private void Update()
        {
            if (!IsTyping) return;
            timer -= Time.deltaTime;
            while (timer <= 0f && visible < total)
            {
                visible++;
                label.maxVisibleCharacters = visible;
                timer += 1f / (charactersPerSecond * Core.GameSettings.TextSpeed);
                char last = current[visible - 1];
                PlayVoice(last);
                if (last == '.' || last == ',' || last == '!' || last == '?' || last == '…') timer += punctuationPause;
            }
            if (!IsTyping) label.maxVisibleCharacters = int.MaxValue;
        }
    }
}
