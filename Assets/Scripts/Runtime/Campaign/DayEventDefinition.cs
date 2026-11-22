using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Campaign
{
    /// <summary>Type d'effet d'un événement (chaque type est une mécanique codée ; ses valeurs sont dans l'asset).</summary>
    public enum DayEventKind
    {
        /// <summary>Visite de la police : le soir, amende par objet faux ou maudit en stock.</summary>
        PoliceInspection,

        /// <summary>Livraison mystère : un objet arrive en stock le matin, peut-être maudit.</summary>
        MysteryDelivery,

        /// <summary>Panne de courant : la boutique est plongée dans le noir.</summary>
        PowerOutage,

        /// <summary>Nuit sanglante : beaucoup plus d'entités, primes multipliées.</summary>
        BloodyNight
    }

    /// <summary>
    /// Événement possible d'une journée. Créer = Create > Cursed Commerce > Événement, puis l'ajouter à la campagne.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Événement", fileName = "Event_")]
    public class DayEventDefinition : ContentDefinition
    {
        [Header("Identité")]
        public string displayName = "Événement";

        [Tooltip("Annonce affichée au début de la journée.")]
        [TextArea(1, 3)] public string announcement = "";

        public DayEventKind kind;

        [Header("Fréquence")]
        [Tooltip("Probabilité (%) que cet événement tombe un jour donné (un seul événement par jour au maximum).")]
        [Range(0, 100)] public int chancePercent = 5;

        [Tooltip("Premier jour où il peut arriver.")]
        [Min(1)] public int minDay = 3;

        [Tooltip("Bulle de conseil la première fois qu'il arrive (vide = aucune). Deux lignes au plus.")]
        [TextArea(1, 3)] public string firstTimeHint = "";

        [Header("Visite de la police")]
        [Tooltip("Amende (€) par exemplaire faux ou maudit trouvé en stock le soir.")]
        [Min(0)] public int finePerSuspiciousItem = 60;

        [Header("Livraison mystère")]
        [Tooltip("Probabilité (%) que l'objet livré soit maudit (sinon authentique).")]
        [Range(0, 100)] public int deliveryCursedChancePercent = 40;

        [Tooltip("État d'un objet livré maudit.")]
        public ItemConditionDefinition cursedCondition;

        [Header("Panne de courant")]
        [Tooltip("Intensité de la lumière pendant la panne (1 = normale, 0 = noir complet).")]
        [Range(0f, 1f)] public float lightIntensity = 0.35f;

        [Header("Nuit sanglante")]
        [Tooltip("Points de % d'entités en plus ce jour-là.")]
        [Range(0, 80)] public int entityPercentBonus = 30;

        [Tooltip("Multiplicateur des primes (argent gagné en abattant une entité).")]
        [Min(1f)] public float bountyMultiplier = 2f;
    }
}
