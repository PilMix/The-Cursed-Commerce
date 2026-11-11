using CursedCommerce.Combat;
using CursedCommerce.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Effets d'écran : secousse de la caméra quand le vendeur est blessé ou tire, flash blanc du coup de feu,
    /// fondu au noir au début de chaque journée. Tous les réglages sont dans l'Inspector.
    /// </summary>
    [DefaultExecutionOrder(-500)]
    public class ScreenEffects : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private Gun gun;
        [SerializeField] private Camera targetCamera;

        [Tooltip("Image plein écran blanche (alpha 0) pour le flash du tir.")]
        [SerializeField] private Image flashImage;

        [Tooltip("Image plein écran noire pour les fondus.")]
        [SerializeField] private Image fadeImage;

        [Header("Secousse")]
        [Tooltip("Amplitude de la secousse quand le vendeur est blessé (unités, 1 = une tuile).")]
        [Range(0f, 1f)] [SerializeField] private float hurtShake = 0.35f;

        [Tooltip("Amplitude de la secousse d'un coup de feu.")]
        [Range(0f, 1f)] [SerializeField] private float shotShake = 0.2f;

        [Tooltip("Durée d'une secousse (secondes réelles).")]
        [Range(0.05f, 1f)] [SerializeField] private float shakeSeconds = 0.25f;

        [Header("Flash et fondus")]
        [Tooltip("Opacité du flash blanc au coup de feu (0 = pas de flash).")]
        [Range(0f, 1f)] [SerializeField] private float shotFlashAlpha = 0.55f;

        [Tooltip("Durée du flash (secondes réelles).")]
        [Range(0.02f, 0.5f)] [SerializeField] private float flashSeconds = 0.12f;

        [Tooltip("Durée du fondu au noir en début de journée (secondes réelles).")]
        [Range(0f, 3f)] [SerializeField] private float fadeInSeconds = 0.8f;

        private Vector3 appliedOffset;
        private float shakeTimer;
        private float shakeAmplitude;
        private float flashTimer;
        private float fadeTimer;

        private void Start()
        {
            if (game != null)
            {
                game.Hurted += () => Shake(hurtShake);
                game.DayStarted += FadeIn;
                game.ShakeRequested += Shake;
            }
            if (gun != null) gun.Fired += OnFired;
            if (flashImage != null) flashImage.color = new Color(1f, 1f, 1f, 0f);
            FadeIn();
        }

        /// <summary>Secoue la caméra (garde la plus forte secousse en cours).</summary>
        public void Shake(float amplitude)
        {
            shakeAmplitude = Mathf.Max(amplitude, shakeTimer > 0f ? shakeAmplitude : 0f);
            shakeTimer = shakeSeconds;
        }

        private void OnFired()
        {
            Shake(shotShake);
            flashTimer = flashSeconds;
        }

        private void FadeIn()
        {
            fadeTimer = fadeInSeconds;
        }

        private void Update()
        {
            // On retire la secousse de l'image précédente avant que les autres scripts ne bougent la caméra.
            if (targetCamera != null && appliedOffset != Vector3.zero)
            {
                targetCamera.transform.position -= appliedOffset;
                appliedOffset = Vector3.zero;
            }
        }

        private void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            if (targetCamera != null && shakeTimer > 0f && Time.timeScale > 0f)
            {
                shakeTimer -= dt;
                float strength = shakeAmplitude * Mathf.Clamp01(shakeTimer / shakeSeconds);
                appliedOffset = (Vector3)(Random.insideUnitCircle * strength);
                targetCamera.transform.position += appliedOffset;
            }

            if (flashImage != null)
            {
                flashTimer = Mathf.Max(0f, flashTimer - dt);
                flashImage.color = new Color(1f, 1f, 1f, shotFlashAlpha * (flashSeconds > 0f ? flashTimer / flashSeconds : 0f));
            }

            if (fadeImage != null)
            {
                fadeTimer = Mathf.Max(0f, fadeTimer - dt);
                float alpha = fadeInSeconds > 0f ? fadeTimer / fadeInSeconds : 0f;
                fadeImage.color = new Color(0f, 0f, 0f, alpha);
                fadeImage.enabled = alpha > 0f;
            }
        }
    }
}
