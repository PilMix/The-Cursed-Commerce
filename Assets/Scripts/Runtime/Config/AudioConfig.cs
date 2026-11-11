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

        [Header("Voix du dialogue")]
        [Tooltip("Un son de voix toutes les N lettres écrites.")]
        [Min(1)] public int blipEveryCharacters = 3;

        [Tooltip("Variation aléatoire de la hauteur de la voix (0 = toujours pareil).")]
        [Range(0f, 0.5f)] public float blipPitchVariation = 0.15f;
    }
}
