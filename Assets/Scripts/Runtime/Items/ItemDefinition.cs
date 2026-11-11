using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Items
{
    /// <summary>Un état possible d'un objet, sa probabilité et les indices qui le trahissent sur CET objet.</summary>
    [Serializable]
    public class ItemConditionOption
    {
        [Tooltip("État (Authentique, Abîmé, Faux, Maudit…).")]
        public ItemConditionDefinition condition;

        [Tooltip("Probabilité (%) qu'un exemplaire apporté par un client vendeur soit dans cet état. " +
                 "La somme des états d'un objet doit faire 100.")]
        [Range(0, 100)] public int chancePercent;

        [Tooltip("Indices visibles en mode EXAMINER quand l'exemplaire est dans cet état.")]
        public List<ClueDefinition> clues = new List<ClueDefinition>();
    }

    /// <summary>
    /// Un objet du jeu. Créer un objet = clic droit > Create > Cursed Commerce > Item, puis remplir ses champs.
    /// Il apparaît automatiquement dans le catalogue : aucune liste à tenir à jour dans le code.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Item", fileName = "Item_")]
    public class ItemDefinition : ContentDefinition
    {
        [Tooltip("Lettre d'histoire (vendue par le Colporteur) : l'acheter ajoute la prochaine lettre d'Armand au carnet " +
                 "au lieu d'entrer en stock.")]
        public bool isStoryLetter;

        [Header("Identité")]
        [Tooltip("Nom affiché (ex. « Montre »).")]
        public string displayName = "Objet";

        [Tooltip("Nom avec article, utilisé dans les dialogues (ex. « une montre »).")]
        public string nameWithArticle = "un objet";

        [Tooltip("Description courte (stock, grossiste).")]
        [TextArea(1, 3)] public string description;

        [Tooltip("Icône 32×32 (boutique, stock, comptoir).")]
        public Sprite icon;

        [Tooltip("Image du mode EXAMINER. Vide = l'icône agrandie ×4.")]
        public Sprite examineSprite;

        [Header("Prix (€)")]
        [Tooltip("Prix de l'objet neuf en magasin (information affichée au comptoir, sert de repère).")]
        [Min(1)] public int newPrice = 80;

        [Tooltip("Cote de l'objet : son prix de revente « juste » d'occasion quand il est authentique.")]
        [Min(1)] public int basePrice = 50;

        [Tooltip("Prix d'achat d'un exemplaire authentique chez le grossiste, la nuit.")]
        [Min(0)] public int wholesalePrice = 28;

        [Tooltip("Prix maximum qu'un client acheteur accepte, en % de la cote (tiré au hasard entre min et max), " +
                 "avant le bonus de confiance.")]
        public Vector2Int buyerMaxPricePercent = new Vector2Int(90, 110);

        [Tooltip("Prix demandé par un client vendeur, en % de la cote (tiré au hasard entre min et max).")]
        public Vector2Int sellerAskPercent = new Vector2Int(45, 70);

        [Header("Apparition")]
        [Tooltip("Fréquence à laquelle les clients acheteurs demandent cet objet (relative aux autres ; 0 = jamais).")]
        [Min(0)] public float demandWeight = 1f;

        [Tooltip("Fréquence à laquelle les clients vendeurs apportent cet objet (relative ; 0 = jamais).")]
        [Min(0)] public float supplyWeight = 1f;

        [Tooltip("Premier jour où l'objet apparaît (demandes, apports, grossiste).")]
        [Min(1)] public int unlockDay = 1;

        [Tooltip("Le grossiste en vend-il la nuit ?")]
        public bool soldByWholesaler = true;

        [Header("États possibles (exemplaires apportés par les clients vendeurs)")]
        public List<ItemConditionOption> conditions = new List<ItemConditionOption>();

        /// <summary>Image à afficher en mode EXAMINER.</summary>
        public Sprite ExamineSprite => examineSprite != null ? examineSprite : icon;

        public bool IsUnlocked(int day) => day >= unlockDay;

        /// <summary>Option d'état correspondant à un état donné (ou null).</summary>
        public ItemConditionOption FindOption(ItemConditionDefinition condition)
        {
            foreach (ItemConditionOption option in conditions)
            {
                if (option.condition == condition) return option;
            }
            return null;
        }

        /// <summary>Tire un état au hasard selon les probabilités (valeur aléatoire entre 0 et 1).</summary>
        public ItemConditionDefinition RollCondition(float random01)
        {
            int total = 0;
            foreach (ItemConditionOption option in conditions) total += option.chancePercent;
            if (total <= 0) return conditions.Count > 0 ? conditions[0].condition : null;

            float roll = random01 * total;
            foreach (ItemConditionOption option in conditions)
            {
                roll -= option.chancePercent;
                if (roll < 0f) return option.condition;
            }
            return conditions[conditions.Count - 1].condition;
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            if (icon == null) Debug.LogWarning($"[{name}] Objet sans icône.", this);
            if (buyerMaxPricePercent.x > buyerMaxPricePercent.y) Debug.LogError($"[{name}] Prix max acheteur : min > max.", this);
            if (sellerAskPercent.x > sellerAskPercent.y) Debug.LogError($"[{name}] Prix demandé vendeur : min > max.", this);
            if (conditions.Count == 0)
            {
                Debug.LogError($"[{name}] Aucun état possible : ajoute au moins « Authentique ».", this);
                return;
            }
            int total = 0;
            foreach (ItemConditionOption option in conditions)
            {
                total += option.chancePercent;
                if (option.condition == null) Debug.LogError($"[{name}] Un état de la liste est vide.", this);
            }
            if (total != 100) Debug.LogError($"[{name}] La somme des probabilités d'état fait {total} % au lieu de 100 %.", this);
        }
    }
}
