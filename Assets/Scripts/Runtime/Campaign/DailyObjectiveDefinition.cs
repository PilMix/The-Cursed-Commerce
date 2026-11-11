using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Campaign
{
    /// <summary>Ce que compte un objectif du jour (mécanique codée ; textes et chiffres dans l'asset).</summary>
    public enum ObjectiveKind
    {
        /// <summary>Vendre N objets.</summary>
        SellItems,

        /// <summary>Racheter N objets à des clients.</summary>
        BuyItems,

        /// <summary>Abattre N créatures (QTE gagnés compris).</summary>
        KillEntities,

        /// <summary>Faire N fouilles (loupe ou lampe UV).</summary>
        SearchItems,

        /// <summary>Photographier N créatures.</summary>
        PhotographEntities,

        /// <summary>Contenter N clients (humeur finale suffisante).</summary>
        SatisfyCustomers,

        /// <summary>Gagner au moins N € dans la journée (vérifié le soir).</summary>
        EarnMoney,

        /// <summary>N'abattre aucun innocent de la journée (vérifié le soir).</summary>
        NoInnocentKilled
    }

    /// <summary>
    /// Un objectif du jour : tiré chaque matin parmi ceux disponibles, il varie les journées et pousse à réutiliser
    /// les outils. Créer = Create > Cursed Commerce > Objectif du jour, puis le glisser dans la campagne.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Objectif du jour", fileName = "Objective_")]
    public class DailyObjectiveDefinition : ContentDefinition
    {
        [Tooltip("Texte affiché. {0} = nombre à atteindre.")]
        public string description = "Vends {0} objets.";

        public ObjectiveKind kind;

        [Tooltip("Nombre à atteindre (objets, créatures, €…).")]
        [Min(1)] public int target = 3;

        [Tooltip("Récompense en argent (€).")]
        [Min(0)] public int rewardMoney = 50;

        [Tooltip("Récompense en réputation.")]
        [Range(0, 20)] public int rewardReputation = 2;

        [Tooltip("Premier jour où il peut être tiré.")]
        [Min(1)] public int minDay = 2;

        [Tooltip("Amélioration nécessaire (ex. Polaroid pour les photos) ; vide = aucune.")]
        public Upgrades.ShopUpgradeDefinition requiredUpgrade;

        [Tooltip("Poids du tirage (plus grand = plus fréquent).")]
        [Min(0f)] public float weight = 1f;

        /// <summary>Objectif vérifié seulement le soir (gain de la journée, aucun innocent abattu).</summary>
        public bool CheckedAtNight => kind == ObjectiveKind.EarnMoney || kind == ObjectiveKind.NoInnocentKilled;

        public string Text => string.Format(description, target);
    }
}
