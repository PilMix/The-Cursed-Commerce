using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Upgrades
{
    /// <summary>Effet d'une amélioration de boutique (mécanique codée ; les valeurs sont dans l'asset).</summary>
    public enum ShopUpgradeKind
    {
        /// <summary>Caméra : en boutique, un œil s'affiche parfois au-dessus d'une entité.</summary>
        Camera,

        /// <summary>Détecteur de porte : bip quand une entité entre (sans dire laquelle).</summary>
        DoorDetector,

        /// <summary>Outils d'expert : à l'examen, l'état réel de l'objet est parfois révélé.</summary>
        ExpertTools,

        /// <summary>Comptoir blindé : moins de dégâts reçus.</summary>
        ArmoredCounter,

        /// <summary>Débloque un outil d'examen (loupe, lampe UV…).</summary>
        UnlockTool,

        /// <summary>Interrupteur : une fois par jour, le noir pendant quelques secondes ; les entités ont les yeux rouges.</summary>
        LightSwitch,

        /// <summary>Polaroid : photographier le client au comptoir révèle sa vraie forme (pellicules à acheter).</summary>
        Polaroid,

        /// <summary>Thermomètre du comptoir : la température baisse près de certaines entités.</summary>
        Thermometer
    }

    /// <summary>
    /// Une amélioration de boutique, achetée la nuit (une seule fois, gardée dans la sauvegarde).
    /// Créer = Create > Cursed Commerce > Amélioration de boutique, puis la glisser dans GameConfig.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Amélioration de boutique", fileName = "Upgrade_")]
    public class ShopUpgradeDefinition : ContentDefinition
    {
        [Tooltip("Nom affiché la nuit.")]
        public string displayName = "Caméra";

        [Tooltip("Ce que fait l'amélioration (affiché sous le nom).")]
        [TextArea(1, 3)] public string description = "";

        [Tooltip("Icône 32×32 de la carte dans l'atelier (écran de nuit).")]
        public Sprite icon;

        [Tooltip("Effet de l'amélioration.")]
        public ShopUpgradeKind kind;

        [Tooltip("Prix (€).")]
        [Min(0)] public int price = 200;

        [Tooltip("Premier jour où elle est proposée.")]
        [Min(1)] public int minDay = 1;

        [Tooltip("Bulle de conseil le premier matin où on la possède (vide = aucune). Deux lignes au plus.")]
        [TextArea(1, 3)] public string firstUseHint = "";

        [Header("Valeurs selon l'effet")]
        [Tooltip("Caméra : chance qu'une entité soit repérée par la caméra (%).")]
        [Range(0, 100)] public int cameraRevealChancePercent = 40;

        [Tooltip("Caméra : petit symbole affiché au-dessus de l'entité repérée.")]
        public Sprite cameraMarkSprite;

        [Tooltip("Outils d'expert : chance que l'examen révèle l'état réel de l'objet (%).")]
        [Range(0, 100)] public int verdictChancePercent = 60;

        [Tooltip("Déblocage d'outil : l'outil d'examen débloqué par cet achat.")]
        public ExaminationToolDefinition unlockedTool;

        [Tooltip("Interrupteur : durée du noir, en secondes réelles.")]
        [Range(2f, 30f)] public float lightsOutSeconds = 10f;

        [Tooltip("Interrupteur : intensité de la lumière pendant le noir (0 = noir complet).")]
        [Range(0f, 0.5f)] public float lightsOutIntensity = 0.04f;

        [Tooltip("Interrupteur : yeux rouges affichés sur les entités.")]
        public Sprite redEyesSprite;

        [Tooltip("Polaroid : temps de développement de la photo, en secondes réelles.")]
        [Range(1f, 15f)] public float developSeconds = 5f;

        [Tooltip("Polaroid : chance que la photo soit floue (« ? »), qu'on ne puisse rien conclure (%).")]
        [Range(0, 100)] public int uncertainChancePercent = 12;

        [Tooltip("Polaroid : pellicules offertes à l'achat.")]
        [Min(0)] public int filmsIncluded = 3;

        [Tooltip("Polaroid : nombre de pellicules par paquet, et prix du paquet (€), à l'atelier.")]
        [Min(1)] public int filmPackSize = 3;
        [Min(0)] public int filmPackPrice = 30;

        [Tooltip("Comptoir blindé : dégâts reçus en moins (%).")]
        [Range(0, 90)] public int damageReductionPercent = 25;
    }
}
