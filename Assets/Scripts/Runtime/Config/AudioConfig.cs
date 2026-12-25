using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>
    /// Musiques et effets sonores. Les musiques sont vides pour l'instant : glisse tes morceaux dans les champs.
    /// Les effets sont des sons temporaires (Assets/Audio/Sfx) : écrase les fichiers par tes sons, même nom.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Audio", fileName = "Audio")]
    public class AudioConfig : ScriptableObject
    {
        [Header("Musiques (en boucle ; vide = silence)")]
        [Tooltip("Page d'accueil.")] public AudioClip menuMusic;
        [Tooltip("Boutique ouverte (matin et après-midi).")] public AudioClip dayMusic;
        [Tooltip("Pause de midi et nuit.")] public AudioClip nightMusic;
        [Tooltip("Combat en QTE.")] public AudioClip combatMusic;
        [Tooltip("Combat de boss (vide = musique de combat).")] public AudioClip bossMusic;

        [Tooltip("Durée du fondu entre deux musiques (secondes réelles).")]
        [Min(0f)] public float musicFadeSeconds = 1f;

        [Header("Effets sonores")]
        [Tooltip("Un client entre (cloche de la porte).")] public AudioClip doorBell;
        [Tooltip("Coup de feu.")] public AudioClip gunshot;
        [Tooltip("Le vendeur est blessé.")] public AudioClip hurt;
        [Tooltip("Transaction conclue (pièces).")] public AudioClip coins;
        [Tooltip("Petit son de voix pendant que le dialogue s'écrit.")] public AudioClip dialogueBlip;
        [Tooltip("QTE réussi.")] public AudioClip qteSuccess;
        [Tooltip("QTE raté.")] public AudioClip qteFail;
        [Tooltip("Bip du détecteur de porte (entité entrée).")] public AudioClip detectorBeep;
        [Tooltip("Rechargement du revolver.")] public AudioClip reload;
        [Tooltip("Gâchette sur un barillet vide.")] public AudioClip emptyClick;
        [Tooltip("Hurlement du Hurleur.")] public AudioClip scream;
        [Tooltip("Photo du Polaroid (déclic et éjection).")] public AudioClip cameraShutter;
        [Tooltip("Interrupteur (lumières éteintes / rallumées).")] public AudioClip lightSwitch;
        [Tooltip("Page tournée ou onglet changé dans le registre.")] public AudioClip pageTurn;
        [Tooltip("Clic sur un bouton de l'interface.")] public AudioClip uiClick;
        [Tooltip("Objectif du jour atteint.")] public AudioClip objectiveDone;
        [Tooltip("Écran de fin de partie (défaite ou victoire).")] public AudioClip endSting;

        [Header("Ambiances (en boucle)")]
        [Tooltip("Fond sonore de la boutique ouverte (tic-tac de l'horloge comtoise). Vide = rien.")]
        public AudioClip shopAmbience;
        [Tooltip("Volume de l'ambiance de boutique (× volume des effets).")]
        [Range(0f, 1f)] public float shopAmbienceVolume = 0.15f;

        [Tooltip("Battement de cœur quand le vendeur a peu de PV.")] public AudioClip heartbeat;
        [Tooltip("Le battement de cœur commence sous ce pourcentage de PV.")]
        [Range(0, 100)] public int heartbeatBelowHealthPercent = 30;
        [Tooltip("Volume du battement de cœur (× volume des effets).")]
        [Range(0f, 1f)] public float heartbeatVolume = 0.8f;

        [Tooltip("Ronronnement électrique pendant une panne de courant.")] public AudioClip powerHum;
        [Tooltip("Volume du ronronnement (× volume des effets).")]
        [Range(0f, 1f)] public float powerHumVolume = 0.1f;

        [Header("Voix du dialogue")]
        [Tooltip("Un son de voix toutes les N lettres écrites.")]
        [Min(1)] public int blipEveryCharacters = 3;

        [Tooltip("Variation aléatoire de la hauteur de la voix (0 = toujours pareil).")]
        [Range(0f, 0.5f)] public float blipPitchVariation = 0.15f;
    }
}
