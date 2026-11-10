using CursedCommerce.Config;
using CursedCommerce.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>Menu principal minimal : Continuer (si une sauvegarde existe), Recommencer, Quitter.</summary>
    public class MainMenuController : MonoBehaviour
    {
        [Tooltip("Configuration du jeu (textes, nom des scènes).")]
        [SerializeField] private GameConfig config;

        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private Button restartButton;
        [SerializeField] private TMP_Text restartLabel;
        [SerializeField] private Button quitButton;
        [SerializeField] private TMP_Text quitLabel;

        private void Start()
        {
            GameTexts texts = config.texts;
            titleText.text = texts.gameTitle;
            restartLabel.text = texts.restart;
            quitLabel.text = texts.quit;

            bool hasSave = SaveSystem.TryLoad(out RunState saved);
            continueButton.gameObject.SetActive(hasSave);
            if (hasSave) continueLabel.text = string.Format(texts.continueFormat, saved.day);

            continueButton.onClick.AddListener(() =>
            {
                GameSession.RequestContinue();
                SceneManager.LoadScene(config.gameScene);
            });
            restartButton.onClick.AddListener(() =>
            {
                GameSession.RequestNewGame();
                SceneManager.LoadScene(config.gameScene);
            });
            quitButton.onClick.AddListener(Quit);
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
