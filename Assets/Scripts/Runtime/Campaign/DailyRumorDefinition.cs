using CursedCommerce.Config;
using CursedCommerce.Customers;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Campaign
{
    /// <summary>
    /// Rumeur du jour : une règle temporaire annoncée le matin (« les mimics ne suent pas par ce froid », « une fausse
    /// GameBoy circule »…). Ce ne sont que des variantes des règles existantes : chaque effet est facultatif et se
    /// règle ici. Créer = Create > Cursed Commerce > Rumeur du jour, puis l'ajouter à la liste de la campagne.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Rumeur du jour", fileName = "Rumor_")]
    public class DailyRumorDefinition : ContentDefinition
    {
        [Header("Texte")]
        [Tooltip("Titre court (registre). Ex. « Froid sec ».")]
        public string displayName = "Rumeur";

        [Tooltip("Ce que l'on raconte, annoncé le matin et noté dans le registre.")]
        [TextArea(2, 4)] public string text = "";

        [Header("Fréquence")]
        [Tooltip("Premier jour où cette rumeur peut courir.")]
        [Min(1)] public int minDay = 5;

        [Tooltip("Dernier jour (0 = sans limite).")]
        [Min(0)] public int maxDay;

        [Tooltip("Poids au tirage parmi les rumeurs disponibles (plus grand = plus fréquent).")]
        [Min(0f)] public float weight = 1f;

        [Tooltip("Seulement si cette créature est déjà apparue (son premier jour est passé). Vide = toujours.")]
        public CustomerTypeDefinition requiresCreature;

        [Header("Effet : indice absent")]
        [Tooltip("Indice de visage qui ne se montre pas aujourd'hui (ex. la sueur par grand froid). Vide = aucun.")]
        public TellDefinition hiddenTell;

        [Tooltip("Créature concernée (vide = tous les clients).")]
        public CustomerTypeDefinition hiddenTellOnlyFor;

        [Header("Effet : faux objet qui circule")]
        [Tooltip("Objet concerné (ex. la GameBoy). Vide = aucun.")]
        public ItemDefinition rumorItem;

        [Tooltip("État imposé à cet objet quand un client l'apporte (ex. Faux).")]
        public ItemConditionDefinition rumorItemCondition;

        [Tooltip("Probabilité (%) qu'un exemplaire apporté de cet objet soit dans cet état.")]
        [Range(0, 100)] public int rumorItemChancePercent = 70;

        [Header("Effet : contrôle des prix")]
        [Tooltip("Vendre au-dessus de ce % du prix conseillé du jour entraîne une amende (0 = pas de contrôle). Ex. 120.")]
        [Range(0, 300)] public int priceCapPercent;

        [Tooltip("Amende (€) par vente au-dessus du plafond.")]
        [Min(0)] public int overpriceFine = 40;

        [Header("Effet : affluence et créatures")]
        [Tooltip("Points de % d'entités en plus (négatif = moins). Ex. −5 : « les zombies évitent la lumière ».")]
        [Range(-30, 30)] public int entityPercentBonus;

        [Tooltip("Créature dont la part change (vide = toutes les entités, comme la nuit sanglante).")]
        public CustomerTypeDefinition entityBonusOnlyFor;

        [Tooltip("Multiplicateur du nombre de clients de la journée.")]
        [Range(0.3f, 2f)] public float customerMultiplier = 1f;

        [Tooltip("Humeur perdue en plus par seconde au comptoir (clients pressés).")]
        [Range(0f, 3f)] public float extraMoodLossPerSecond;

        [Tooltip("Multiplicateur des primes (argent gagné en abattant une entité).")]
        [Range(0.5f, 3f)] public float bountyMultiplier = 1f;

        /// <summary>La rumeur peut-elle courir ce jour-là ?</summary>
        public bool AvailableOn(int day) => weight > 0f && day >= minDay && (maxDay <= 0 || day <= maxDay);

        protected override void OnValidate()
        {
            base.OnValidate();
            if (string.IsNullOrWhiteSpace(text)) Debug.LogWarning($"[{name}] Rumeur sans texte.", this);
            if (maxDay > 0 && maxDay < minDay) Debug.LogError($"[{name}] Dernier jour avant le premier jour.", this);
            if (rumorItem != null && rumorItemCondition == null) Debug.LogError($"[{name}] Objet de rumeur sans état imposé.", this);
            if (hiddenTellOnlyFor != null && hiddenTell == null) Debug.LogWarning($"[{name}] Créature choisie mais aucun indice absent.", this);
        }
    }
}
