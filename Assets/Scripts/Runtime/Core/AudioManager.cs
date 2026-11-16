using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Joue la musique (avec fondu) et les effets sonores, aux volumes des paramètres du joueur.
    /// Un AudioManager par scène ; les autres scripts l'appellent via <see cref="Instance"/> (sans erreur s'il manque).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Tooltip("Musiques et effets sonores.")]
        [SerializeField] private AudioConfig audioConfig;

        [Tooltip("Musique jouée au lancement de la scène (menu, journée…). Vide = aucune.")]
        [SerializeField] private AudioClip startMusic;

        public static AudioManager Instance { get; private set; }

        /// <summary>Joue un effet choisi dans la config (sans erreur s'il n'y a pas d'AudioManager ou de son).</summary>
        public static void Play(System.Func<AudioConfig, AudioClip> pick)
        {
            if (Instance == null || Instance.audioConfig == null) return;
            Instance.PlaySfx(pick(Instance.audioConfig));
        }

        /// <summary>Change de musique, choisie dans la config.</summary>
        public static void Music(System.Func<AudioConfig, AudioClip> pick)
        {
            if (Instance == null || Instance.audioConfig == null) return;
            Instance.PlayMusic(pick(Instance.audioConfig));
        }

        /// <summary>
        /// Démarre ou arrête une ambiance en boucle choisie dans la config (une source par son).
        /// À appeler chaque image avec l'état voulu : ne fait rien si l'état ne change pas.
        /// </summary>
        public static void Loop(System.Func<AudioConfig, AudioClip> pick, bool playing, float volume = 1f)
        {
            if (Instance == null || Instance.audioConfig == null) return;
            Instance.SetLoop(pick(Instance.audioConfig), playing, volume);
        }

        public AudioConfig Config => audioConfig;

        private readonly System.Collections.Generic.Dictionary<AudioClip, AudioSource> loops =
            new System.Collections.Generic.Dictionary<AudioClip, AudioSource>();

        private AudioSource musicSource;
        private AudioSource sfxSource;
        private AudioClip targetMusic;
        private float fade = 1f; // 1 = volume plein, 0 = coupé

        private void Awake()
        {
            Instance = this;
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            GameSettings.Changed += ApplyVolumes;
        }

        private void Start()
        {
            PlayMusic(startMusic);
            ApplyVolumes();
        }

        private void OnDestroy()
        {
            GameSettings.Changed -= ApplyVolumes;
            if (Instance == this) Instance = null;
        }

        /// <summary>Change de musique avec un fondu (même morceau = rien ne change).</summary>
        public void PlayMusic(AudioClip clip)
        {
            if (clip == targetMusic && (clip == null || musicSource.isPlaying)) return;
            targetMusic = clip;
            if (musicSource.clip == null)
            {
                StartTarget();
                fade = 0f;
            }
        }

        public void PlaySfx(AudioClip clip, float pitch = 1f)
        {
            if (clip == null) return;
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, GameSettings.SfxVolume);
        }

        /// <summary>Petit son de voix du dialogue, hauteur légèrement variable.</summary>
        public void PlayBlip()
        {
            if (audioConfig == null || audioConfig.dialogueBlip == null) return;
            float variation = audioConfig.blipPitchVariation;
            PlaySfx(audioConfig.dialogueBlip, 1f + Random.Range(-variation, variation));
        }

        private void SetLoop(AudioClip clip, bool playing, float volume)
        {
            if (clip == null) return;
            if (!loops.TryGetValue(clip, out AudioSource source))
            {
                if (!playing) return;
                source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.clip = clip;
                loops[clip] = source;
            }
            source.volume = GameSettings.SfxVolume * volume;
            if (playing && !source.isPlaying) source.Play();
            else if (!playing && source.isPlaying) source.Stop();
        }

        /// <summary>Clic sur un bouton ou une case de l'interface (tous les écrans, même construits en code).</summary>
        private void PlayUiClickIfNeeded()
        {
            if (audioConfig == null || audioConfig.uiClick == null) return;
            UnityEngine.InputSystem.Mouse mouse = UnityEngine.InputSystem.Mouse.current;
            UnityEngine.EventSystems.EventSystem events = UnityEngine.EventSystems.EventSystem.current;
            if (mouse == null || events == null || !mouse.leftButton.wasPressedThisFrame) return;

            var pointer = new UnityEngine.EventSystems.PointerEventData(events) { position = mouse.position.ReadValue() };
            uiHits.Clear();
            events.RaycastAll(pointer, uiHits);
            if (uiHits.Count == 0) return;
            var selectable = uiHits[0].gameObject.GetComponentInParent<UnityEngine.UI.Selectable>();
            if (selectable != null && selectable.IsInteractable() &&
                (selectable is UnityEngine.UI.Button || selectable is UnityEngine.UI.Toggle))
                PlaySfx(audioConfig.uiClick, 1f + Random.Range(-0.05f, 0.05f));
        }

        private readonly System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> uiHits =
            new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();

        private void Update()
        {
            PlayUiClickIfNeeded();

            float speed = audioConfig != null && audioConfig.musicFadeSeconds > 0f ? Time.unscaledDeltaTime / audioConfig.musicFadeSeconds : 1f;
            if (musicSource.clip != targetMusic)
            {
                // Fondu sortant, puis on lance le morceau suivant.
                fade = Mathf.Max(0f, fade - speed);
                if (fade <= 0f) StartTarget();
            }
            else
            {
                fade = Mathf.Min(1f, fade + speed);
            }
            musicSource.volume = GameSettings.MusicVolume * fade;
        }

        private void StartTarget()
        {
            musicSource.Stop();
            musicSource.clip = targetMusic;
            if (targetMusic != null) musicSource.Play();
        }

        private void ApplyVolumes()
        {
            musicSource.volume = GameSettings.MusicVolume * fade;
        }
    }
}
