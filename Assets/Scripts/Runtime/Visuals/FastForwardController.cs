using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.DayCycle;
using CursedCommerce.Views;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Avance rapide (contre les temps morts) : en vue boutique, pendant l'ouverture, le joueur accélère le temps
    /// (bouton ou touche F). Elle se coupe toute seule dès qu'on passe au comptoir, qu'un combat commence,
    /// ou à la fermeture. La pause (Échap) reste prioritaire.
    /// </summary>
    public class FastForwardController : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;
        [SerializeField] private ViewManager viewManager;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;

        [Tooltip("Vitesse du temps en avance rapide (×).")]
        [Range(1.5f, 5f)] [SerializeField] private float speed = 2.5f;

        private bool active;

        private void Start()
        {
            button.onClick.AddListener(Toggle);
        }

        private bool Allowed()
        {
            if (game.State == null || game.IsRunEnded || game.InCombat || game.ClockPaused) return false;
            if (viewManager.CurrentView != ViewId.Shop) return false;
            DayPhase phase = game.Clock != null ? game.Clock.Phase : DayPhase.Night;
            return phase == DayPhase.Morning || phase == DayPhase.Afternoon
                   || phase == DayPhase.MorningClosing || phase == DayPhase.AfternoonClosing;
        }

        private void Toggle()
        {
            if (!active && !Allowed()) return;
            active = !active;
            if (!active && Time.timeScale > 0f) Time.timeScale = 1f;
        }

        private void Update()
        {
            bool paused = Time.timeScale <= 0f; // menu pause : on ne touche à rien
            bool allowed = Allowed();
            if (button.gameObject.activeSelf != allowed) button.gameObject.SetActive(allowed);
            if (!paused && input != null && input.FastForwardPressedThisFrame && allowed) Toggle();

            if (active && !allowed)
            {
                active = false;
                if (!paused) Time.timeScale = 1f;
            }
            if (active && !paused) Time.timeScale = speed;
            label.text = active ? game.Config.texts.fastForwardOn : game.Config.texts.fastForwardOff;
        }

        private void OnDisable()
        {
            if (active && Time.timeScale > 0f) Time.timeScale = 1f;
            active = false;
        }
    }
}
