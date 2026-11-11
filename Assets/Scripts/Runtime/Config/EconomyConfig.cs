using System.Collections.Generic;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Argent, loyer, confiance, réputation, santé et soins.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Économie", fileName = "Economy")]
    public class EconomyConfig : ScriptableObject
    {
        [Header("Argent")]
        [Tooltip("Argent au début d'une nouvelle partie (€).")]
        [Min(0)] public int startingMoney = 300;

        [Header("Loyer")]
        [Tooltip("Montant du loyer (€), prélevé automatiquement au début de la nuit. " +
                 "Si tu ne peux pas le payer : fin « NO MONEY LEFT ».")]
        [Min(0)] public int rentAmount = 250;

        [Tooltip("Le loyer tombe tous les N jours (7 → nuits des jours 7, 14, 21, 28).")]
        [Min(1)] public int rentIntervalDays = 7;

        [Header("Confiance et réputation (de 0 à 100)")]
        [Tooltip("Confiance des clients au début de la partie. Élevée = tu peux vendre plus cher.")]
        [Range(0, 100)] public int startingTrust = 50;

        [Tooltip("Réputation au début de la partie. Elle fait varier le nombre de clients.")]
        [Range(0, 100)] public int startingReputation = 50;

        [Tooltip("Si coché, une réputation à la valeur ci-dessous (ou moins) fait perdre la journée (« boutique désertée »). " +
                 "Décoché (choix actuel) : pas de défaite, la boutique devient simplement presque vide " +
                 "(voir Fréquentation > multiplicateur à réputation 0).")]
        public bool lowReputationLosesDay;

        [Tooltip("Seuil de réputation de la défaite ci-dessus (si elle est activée).")]
        [Range(0, 100)] public int reputationDefeatThreshold = 0;

        [Header("Loyer qui augmente")]
        [Tooltip("Hausse du loyer chaque nouveau mois (€). Mois 1 = loyer de base, mois 2 = base + hausse, etc.")]
        [Min(0)] public int rentIncreasePerMonth = 100;

        [Tooltip("Nombre de jours dans un mois de jeu (pour la hausse du loyer).")]
        [Min(1)] public int daysPerMonth = 30;

        [Header("Santé du vendeur")]
        [Tooltip("Points de vie maximum (et au début de la partie).")]
        [Min(1)] public int maxHealth = 100;

        [Tooltip("Points de vie rendus par un soin.")]
        [Min(1)] public int healAmount = 25;

        [Tooltip("Prix d'un soin (€).")]
        [Min(0)] public int healPrice = 20;

        [Header("Stock")]
        [Tooltip("État des exemplaires du stock de départ et de ceux achetés au grossiste (normalement « Authentique »).")]
        public ItemConditionDefinition standardCondition;

        [Tooltip("Stock au début d'une nouvelle partie.")]
        public List<ItemStack> startingStock = new List<ItemStack>();

        private void OnValidate()
        {
            if (standardCondition == null) Debug.LogError($"[{name}] État standard du stock manquant (ex. « Authentique »).", this);
        }

        [Header("Charges quotidiennes")]
        [Tooltip("Charges payées chaque soir (électricité, chauffage, assurance…), en €.")]
        [Min(0)] public int dailyCharges = 15;

        [Tooltip("Charges en plus par mois écoulé (€ par jour).")]
        [Min(0)] public int dailyChargesIncreasePerMonth = 5;
    }
}
