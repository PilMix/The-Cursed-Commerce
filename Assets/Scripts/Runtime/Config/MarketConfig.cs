using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Marché : tendances de la semaine (objets en vogue / boudés) et commandes de clients.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Marché", fileName = "Market")]
    public class MarketConfig : ScriptableObject
    {
        [Header("Arrivée progressive")]
        [Tooltip("Premier jour des tendances du marché (avant : prix stables, pour garder les débuts simples).")]
        [Min(1)] public int trendsFromDay = 15;

        [Tooltip("Premier jour où les clients peuvent passer commande.")]
        [Min(1)] public int ordersFromDay = 6;

        [Tooltip("Annonce du matin quand les commandes deviennent possibles.")]
        [TextArea(1, 3)] public string ordersIntroMessage = "";

        [Header("Tendances")]
        [Tooltip("Les tendances changent tous les N jours (affichées le matin et la nuit).")]
        [Range(1, 30)] public int trendEveryDays = 7;

        [Tooltip("Nombre d'objets en vogue à la fois.")]
        [Range(0, 6)] public int hotCount = 2;

        [Tooltip("Nombre d'objets boudés à la fois.")]
        [Range(0, 6)] public int coldCount = 2;

        [Tooltip("Objet en vogue : prix accepté par les acheteurs et demandé par les vendeurs, en % en plus.")]
        [Range(0, 100)] public int hotPricePercent = 25;

        [Tooltip("Objet boudé : prix en % en moins.")]
        [Range(0, 90)] public int coldPricePercent = 20;

        [Tooltip("Objet en vogue : multiplicateur de la demande (clients qui le cherchent).")]
        [Range(1f, 5f)] public float hotDemandMultiplier = 2f;

        [Tooltip("Objet boudé : multiplicateur de la demande.")]
        [Range(0f, 1f)] public float coldDemandMultiplier = 0.4f;

        [Header("Commandes")]
        [Tooltip("Chance qu'un acheteur passe commande quand l'objet est en rupture (%).")]
        [Range(0, 100)] public int orderChancePercent = 40;

        [Tooltip("Délai avant que le client revienne chercher sa commande (jours, min – max).")]
        public Vector2Int orderDelayDays = new Vector2Int(2, 4);

        [Tooltip("Prix promis par le client, en % au-dessus de la cote (avec la tendance).")]
        [Range(0, 100)] public int orderPriceBonusPercent = 20;

        [Tooltip("Réputation gagnée quand la commande est honorée.")]
        [Range(0, 20)] public int orderFulfilledReputation = 2;

        [Tooltip("Réputation perdue quand le client revient et que l'objet manque.")]
        [Range(0, 20)] public int orderMissedReputation = 3;

        [Tooltip("Nombre maximum de commandes en attente en même temps.")]
        [Range(1, 10)] public int maxPendingOrders = 3;
    }
}
