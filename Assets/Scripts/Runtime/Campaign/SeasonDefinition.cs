using CursedCommerce.Config;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace CursedCommerce.Campaign
{
    /// <summary>
    /// Un mois de la campagne (une saison) : décor de la boutique et règles spéciales.
    /// Créer un mois = Create > Cursed Commerce > Mois (saison), puis le glisser dans la campagne.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Mois (saison)", fileName = "Season_")]
    public class SeasonDefinition : ScriptableObject
    {
        [Header("Identité")]
        [Tooltip("Nom affiché (ex. « Automne »).")]
        public string displayName = "Automne";

        [Tooltip("Texte affiché au premier jour du mois (ambiance, histoire…).")]
        [TextArea(2, 4)] public string introText = "";

        [Tooltip("Pages d'histoire affichées au matin du premier jour de ce mois (une seule fois, pas en mode infini).")]
        public System.Collections.Generic.List<StoryPage> storyPages = new System.Collections.Generic.List<StoryPage>();

        [Header("Décor")]
        [Tooltip("Tuile de sol de la boutique pendant ce mois (vide = tuile d'origine).")]
        public TileBase floorTile;

        [Tooltip("Tuile de mur pendant ce mois (vide = tuile d'origine).")]
        public TileBase wallTile;

        [Tooltip("Couleur de la lumière ambiante (blanc = normale).")]
        public Color ambientLight = Color.white;

        [Header("Musiques du mois (vide = musique par défaut de Audio.asset)")]
        [Tooltip("Musique de la boutique ouverte pendant ce mois. Vide = « Day Music » de Audio.asset.")]
        public AudioClip dayMusic;

        [Tooltip("Musique de la pause de midi et de la nuit pendant ce mois. Vide = « Night Music » de Audio.asset.")]
        public AudioClip nightMusic;

        [Header("Boss")]
        [Tooltip("Boss du mois : il vient chaque semaine (de plus en plus fort), en forme finale la dernière. Vide = pas de boss.")]
        public Combat.BossDefinition boss;

        [Tooltip("Température habituelle au comptoir pendant ce mois (thermomètre), en °C.")]
        [Range(-10f, 35f)] public float temperature = 19f;

        [Header("Règles spéciales")]
        [Tooltip("Multiplicateur du nombre de clients (1 = normal, 1,2 = +20 %).")]
        [Min(0f)] public float customerMultiplier = 1f;

        [Tooltip("Points de % d'entités (zombies + mimics) en plus pendant ce mois.")]
        [Range(0, 50)] public int entityPercentBonus;

        [Tooltip("Humeur perdue en plus par seconde au comptoir (clients pressés, ex. en hiver).")]
        [Min(0f)] public float extraMoodLossPerSecond;
    }
}
