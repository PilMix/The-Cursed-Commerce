using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Items
{
    /// <summary>
    /// État d'un exemplaire d'objet (Authentique, Abîmé, Faux, Maudit…) et ses conséquences.
    /// Tout le comportement d'un état est décrit ici : aucun état n'est codé en dur.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "État d'objet", fileName = "Condition_")]
    public class ItemConditionDefinition : ContentDefinition
    {
        [Header("Identité")]
        [Tooltip("Nom de l'état (affiché dans le stock).")]
        public string displayName = "Authentique";

        [Header("Valeur")]
        [Tooltip("Valeur réelle de l'exemplaire, en % de la cote de l'objet (100 = pleine valeur, 10 = faux).")]
        [Range(0, 200)] public int valuePercent = 100;

        [Tooltip("Si coché, les clients acheteurs voient cet état et ajustent leur prix maximum selon la valeur. " +
                 "Si décoché (faux, maudit), ils paient comme pour un objet authentique… et les conséquences tombent après.")]
        public bool visibleToBuyers = true;

        [Header("Conséquences quand on le revend")]
        [Tooltip("Confiance perdue quand on vend cet exemplaire à un client (ex. un faux découvert).")]
        [Min(0)] public int trustPenaltyOnSale;

        [Tooltip("Réputation perdue quand on vend cet exemplaire à un client.")]
        [Min(0)] public int reputationPenaltyOnSale;

        [Header("Malédiction")]
        [Tooltip("Objet maudit : il pèse sur la boutique tant qu'il est en stock.")]
        public bool isCursed;

        [Tooltip("PV perdus par le vendeur chaque nuit, par exemplaire maudit en stock (0 = règle désactivée).")]
        [Min(0)] public int nightDamageWhileInStock;

        [Tooltip("Points de % ajoutés à la part d'entités (zombies + mimics) parmi les arrivées du LENDEMAIN, " +
                 "par exemplaire gardé en stock la nuit. Ex. 5 → 2 objets maudits = +10 % d'entités demain.")]
        [Range(0, 50)] public int entityPercentBonusPerUnit;

        [Tooltip("Ordre de priorité quand on vend : l'exemplaire à la plus petite valeur d'ordre part en premier " +
                 "(ex. 0 = authentique, 1 = abîmé, 2 = faux, 3 = maudit).")]
        public int saleOrder;

        [Header("Réparation (la nuit)")]
        [Tooltip("État obtenu après réparation (ex. Abîmé → Authentique). Vide = non réparable.")]
        public ItemConditionDefinition repairedCondition;

        [Tooltip("Prix d'une réparation, en % de la cote de l'objet.")]
        [Range(0, 200)] public int repairCostPercent = 30;

        [Header("Objet mimic")]
        [Tooltip("L'objet est une créature : si on l'achète, il attaque (combat en QTE) au lieu d'entrer en stock.")]
        public bool isLivingMimic;

        [Tooltip("Objet mimic : dégâts de son attaque si tous les QTE sont ratés (PV).")]
        [Min(0)] public int mimicAttackDamage = 25;

        [Tooltip("Objet mimic : argent gagné si on le terrasse (€).")]
        [Min(0)] public int mimicBounty = 40;

        /// <summary>Multiplicateur de valeur (0..2).</summary>
        public float ValueFactor => valuePercent / 100f;
    }
}
